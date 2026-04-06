using DocsPortal.Core.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;

namespace DocsPortal.Web.Controllers;

public class AccountController : Controller
{
    private readonly SignInManager<ApplicationUser> _signIn;
    private readonly UserManager<ApplicationUser> _userManager;

    public AccountController(SignInManager<ApplicationUser> signIn, UserManager<ApplicationUser> userManager)
    {
        _signIn = signIn;
        _userManager = userManager;
    }

    [HttpGet]
    public IActionResult Login(string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(string email, string password, string? returnUrl = null)
    {
        ViewData["ReturnUrl"] = returnUrl;

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            ViewData["Error"] = "Email and password are required.";
            return View();
        }

        // Try signing in with the input as a username first
        var result = await _signIn.PasswordSignInAsync(email, password, isPersistent: true, lockoutOnFailure: false);

        // If that failed and input looks like an email, find the user by email and retry with username
        if (!result.Succeeded && email.Contains('@'))
        {
            var user = await _userManager.FindByEmailAsync(email);
            if (user != null)
                result = await _signIn.PasswordSignInAsync(user.UserName!, password, isPersistent: true, lockoutOnFailure: false);
        }

        if (result.Succeeded)
            return LocalRedirect(returnUrl ?? "/");

        ViewData["Error"] = "Invalid email or password.";
        return View();
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await _signIn.SignOutAsync();
        return RedirectToAction("Index", "Home");
    }

    public IActionResult AccessDenied() => View();
}
