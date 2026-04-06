using DocsPortal.Core.Interfaces;
using DocsPortal.Core.Models;
using DocsPortal.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace DocsPortal.Web.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly IProductRepository _products;
    private readonly IVersionRepository _versions;
    private readonly IPageRepository _pages;
    private readonly IMarkdownService _markdown;

    public AdminController(
        IProductRepository products,
        IVersionRepository versions,
        IPageRepository pages,
        IMarkdownService markdown)
    {
        _products = products;
        _versions = versions;
        _pages = pages;
        _markdown = markdown;
    }

    // Dashboard
    public async Task<IActionResult> Index()
    {
        var products = await _products.GetAllAsync();
        var totalPages = await _pages.GetPageCountAsync();
        var recentPages = await _pages.GetRecentPagesAsync(10);

        return View(new AdminDashboardViewModel
        {
            ProductCount = products.Count,
            TotalPages = totalPages,
            RecentPages = recentPages,
            Products = products
        });
    }

    // Products
    public async Task<IActionResult> Products()
    {
        var products = await _products.GetAllAsync();
        return View(products);
    }

    public IActionResult CreateProduct() => View(new Product());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateProduct(Product product)
    {
        if (string.IsNullOrWhiteSpace(product.Name))
        {
            ViewData["Error"] = "Product name is required.";
            return View(product);
        }

        if (string.IsNullOrWhiteSpace(product.Slug))
            product.Slug = GenerateSlug(product.Name);

        await _products.CreateAsync(product);
        return RedirectToAction(nameof(Products));
    }

    public async Task<IActionResult> EditProduct(int id)
    {
        var product = await _products.GetByIdAsync(id);
        if (product == null) return NotFound();
        return View(product);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditProduct(Product product)
    {
        if (string.IsNullOrWhiteSpace(product.Name))
        {
            ViewData["Error"] = "Product name is required.";
            return View(product);
        }

        await _products.UpdateAsync(product);
        return RedirectToAction(nameof(Products));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteProduct(int id)
    {
        await _products.DeleteAsync(id);
        return RedirectToAction(nameof(Products));
    }

    // Versions
    public async Task<IActionResult> Versions(int productId)
    {
        var product = await _products.GetByIdAsync(productId);
        if (product == null) return NotFound();

        var versions = await _versions.GetByProductIdAsync(productId);
        ViewData["Product"] = product;
        return View(versions);
    }

    public async Task<IActionResult> CreateVersion(int productId)
    {
        var product = await _products.GetByIdAsync(productId);
        if (product == null) return NotFound();

        return View(new AdminVersionEditViewModel
        {
            ProductId = productId,
            ProductName = product.Name
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> CreateVersion(AdminVersionEditViewModel vm)
    {
        if (string.IsNullOrWhiteSpace(vm.VersionNumber))
        {
            ViewData["Error"] = "Version number is required.";
            return View(vm);
        }

        if (string.IsNullOrWhiteSpace(vm.Slug))
            vm.Slug = GenerateSlug(vm.VersionNumber);

        var version = new DocumentVersion
        {
            ProductId = vm.ProductId,
            VersionNumber = vm.VersionNumber,
            Slug = vm.Slug,
            IsLatest = vm.IsLatest,
            IsDeprecated = vm.IsDeprecated,
            ReleaseDate = DateTime.UtcNow
        };

        await _versions.CreateAsync(version);
        return RedirectToAction(nameof(Versions), new { productId = vm.ProductId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteVersion(int id, int productId)
    {
        await _versions.DeleteAsync(id);
        return RedirectToAction(nameof(Versions), new { productId });
    }

    // Pages
    public async Task<IActionResult> Pages(int versionId)
    {
        var version = await _versions.GetByIdAsync(versionId);
        if (version == null) return NotFound();

        var pages = await _pages.GetByVersionIdAsync(versionId);
        ViewData["Version"] = version;
        return View(pages);
    }

    public async Task<IActionResult> CreatePage(int versionId)
    {
        var version = await _versions.GetByIdAsync(versionId);
        if (version == null) return NotFound();

        var existingPages = await _pages.GetByVersionIdAsync(versionId);

        return View("EditPage", new AdminPageEditViewModel
        {
            VersionId = versionId,
            IsPublished = true,
            Language = "en",
            AvailableParentPages = existingPages,
            ProductSlug = version.Product.Slug,
            VersionSlug = version.Slug
        });
    }

    public async Task<IActionResult> EditPage(int id)
    {
        var page = await _pages.GetByIdAsync(id);
        if (page == null) return NotFound();

        var existingPages = await _pages.GetByVersionIdAsync(page.VersionId);

        return View(new AdminPageEditViewModel
        {
            Id = page.Id,
            VersionId = page.VersionId,
            ParentPageId = page.ParentPageId,
            Title = page.Title,
            Slug = page.Slug,
            MarkdownContent = page.MarkdownContent,
            SortOrder = page.SortOrder,
            IsPublished = page.IsPublished,
            Language = page.Language,
            AvailableParentPages = existingPages.Where(p => p.Id != page.Id).ToList(),
            ProductSlug = page.Version.Product.Slug,
            VersionSlug = page.Version.Slug
        });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> SavePage(AdminPageEditViewModel vm)
    {
        if (string.IsNullOrWhiteSpace(vm.Title))
        {
            ViewData["Error"] = "Title is required.";
            return View("EditPage", vm);
        }

        if (string.IsNullOrWhiteSpace(vm.Slug))
            vm.Slug = GenerateSlug(vm.Title);

        // Render and cache HTML
        var rendered = _markdown.Render(vm.MarkdownContent ?? string.Empty);

        if (vm.Id == 0)
        {
            // Create
            var page = new DocumentationPage
            {
                VersionId = vm.VersionId,
                ParentPageId = vm.ParentPageId,
                Title = vm.Title,
                Slug = vm.Slug,
                MarkdownContent = vm.MarkdownContent,
                HtmlContent = rendered.Html,
                SortOrder = vm.SortOrder,
                IsPublished = vm.IsPublished,
                Language = vm.Language
            };
            await _pages.CreateAsync(page);
        }
        else
        {
            // Update
            var page = await _pages.GetByIdAsync(vm.Id);
            if (page == null) return NotFound();

            page.ParentPageId = vm.ParentPageId;
            page.Title = vm.Title;
            page.Slug = vm.Slug;
            page.MarkdownContent = vm.MarkdownContent;
            page.HtmlContent = rendered.Html;
            page.SortOrder = vm.SortOrder;
            page.IsPublished = vm.IsPublished;
            page.Language = vm.Language;

            await _pages.UpdateAsync(page);
        }

        return RedirectToAction(nameof(Pages), new { versionId = vm.VersionId });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeletePage(int id, int versionId)
    {
        await _pages.DeleteAsync(id);
        return RedirectToAction(nameof(Pages), new { versionId });
    }

    // Preview markdown via AJAX
    [HttpPost("admin/preview")]
    public IActionResult Preview([FromBody] string markdown)
    {
        var result = _markdown.Render(markdown ?? string.Empty);
        return Content(result.Html, "text/html");
    }

    private static string GenerateSlug(string text) =>
        System.Text.RegularExpressions.Regex
            .Replace(text.ToLowerInvariant(), @"[^a-z0-9\s-]", "")
            .Trim()
            .Replace(' ', '-')
            .Replace("--", "-");
}
