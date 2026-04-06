using System.Diagnostics;
using DocsPortal.Core.Interfaces;
using DocsPortal.Web.Models;
using DocsPortal.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace DocsPortal.Web.Controllers;

public class HomeController : Controller
{
    private readonly IProductRepository _products;

    public HomeController(IProductRepository products) => _products = products;

    public async Task<IActionResult> Index()
    {
        var products = await _products.GetAllActiveAsync();
        return View(new HomeViewModel { Products = products });
    }

    [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
    public IActionResult Error()
    {
        return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
    }
}
