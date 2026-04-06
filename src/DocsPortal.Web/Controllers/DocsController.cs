using DocsPortal.Core.Interfaces;
using DocsPortal.Core.Models;
using DocsPortal.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace DocsPortal.Web.Controllers;

public class DocsController : Controller
{
    private readonly IProductRepository _products;
    private readonly IVersionRepository _versions;
    private readonly IPageRepository _pages;
    private readonly IMarkdownService _markdown;

    public DocsController(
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

    public async Task<IActionResult> Product(string productSlug, string? versionSlug)
    {
        var product = await _products.GetBySlugAsync(productSlug);
        if (product == null) return NotFound();

        var allVersions = await _versions.GetByProductIdAsync(product.Id);

        DocumentVersion? version = null;
        List<DocumentationPage> rootPages = [];

        if (allVersions.Any())
        {
            if (!string.IsNullOrEmpty(versionSlug))
                version = await _versions.GetBySlugAsync(product.Id, versionSlug);
            else
                version = await _versions.GetLatestAsync(product.Id);

            if (version == null) return NotFound();
            rootPages = await _pages.GetRootPagesAsync(version.Id);
        }

        return View(new ProductLandingViewModel
        {
            Product = product,
            Version = version,
            AllVersions = allVersions,
            RootPages = rootPages
        });
    }

    public async Task<IActionResult> Page(string productSlug, string versionSlug, string pageSlug)
    {
        var product = await _products.GetBySlugAsync(productSlug);
        if (product == null) return NotFound();

        DocumentVersion? version;
        if (versionSlug == "latest")
            version = await _versions.GetLatestAsync(product.Id);
        else
            version = await _versions.GetBySlugAsync(product.Id, versionSlug);

        if (version == null) return NotFound();

        var page = await _pages.GetBySlugAsync(version.Id, pageSlug);
        if (page == null) return NotFound();

        var allVersions = await _versions.GetByProductIdAsync(product.Id);
        var sidebarPages = await _pages.GetRootPagesAsync(version.Id);

        // Render markdown
        var rendered = _markdown.Render(page.MarkdownContent ?? string.Empty);

        // Get prev/next
        var prevPage = await _pages.GetPreviousPageAsync(version.Id, page.SortOrder, page.ParentPageId);
        var nextPage = await _pages.GetNextPageAsync(version.Id, page.SortOrder, page.ParentPageId);

        // Build breadcrumbs
        var breadcrumbs = new List<BreadcrumbItem>
        {
            new() { Title = "Home", Url = "/" },
            new() { Title = product.Name, Url = $"/docs/{product.Slug}" },
            new() { Title = version.VersionNumber, Url = $"/docs/{product.Slug}/{version.Slug}" }
        };

        if (page.ParentPage != null)
        {
            breadcrumbs.Add(new BreadcrumbItem
            {
                Title = page.ParentPage.Title,
                Url = $"/docs/{product.Slug}/{version.Slug}/{page.ParentPage.Slug}"
            });
        }

        breadcrumbs.Add(new BreadcrumbItem { Title = page.Title });

        return View(new DocumentPageViewModel
        {
            Product = product,
            Version = version,
            AllVersions = allVersions,
            Page = page,
            RenderedHtml = rendered.Html,
            TableOfContents = rendered.TableOfContents,
            SidebarPages = sidebarPages,
            PreviousPage = prevPage,
            NextPage = nextPage,
            Breadcrumbs = breadcrumbs
        });
    }
}
