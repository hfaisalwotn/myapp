using DocsPortal.Core.Interfaces;
using DocsPortal.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace DocsPortal.Web.Controllers;

public class SearchController : Controller
{
    private readonly IPageRepository _pages;
    private readonly IProductRepository _products;

    public SearchController(IPageRepository pages, IProductRepository products)
    {
        _pages = pages;
        _products = products;
    }

    public async Task<IActionResult> Index(string? q, int? productId)
    {
        var vm = new SearchResultsViewModel { Query = q ?? string.Empty };

        if (!string.IsNullOrWhiteSpace(q))
        {
            var results = await _pages.SearchAsync(q, productId);
            vm.Results = results.Select(p => new SearchResultItem
            {
                Page = p,
                Snippet = GetSnippet(p.MarkdownContent ?? p.Title, q),
                Url = $"/docs/{p.Version.Product.Slug}/{p.Version.Slug}/{p.Slug}"
            }).ToList();
        }

        return View(vm);
    }

    [HttpGet("api/search/autocomplete")]
    public async Task<IActionResult> Autocomplete(string q)
    {
        if (string.IsNullOrWhiteSpace(q) || q.Length < 2)
            return Json(Array.Empty<object>());

        var results = await _pages.SearchAsync(q);
        var items = results.Take(8).Select(p => new
        {
            title = p.Title,
            product = p.Version.Product.Name,
            url = $"/docs/{p.Version.Product.Slug}/{p.Version.Slug}/{p.Slug}"
        });

        return Json(items);
    }

    private static string GetSnippet(string content, string query)
    {
        if (string.IsNullOrEmpty(content)) return string.Empty;

        var index = content.IndexOf(query, StringComparison.OrdinalIgnoreCase);
        if (index < 0) index = 0;

        var start = Math.Max(0, index - 80);
        var length = Math.Min(200, content.Length - start);
        var snippet = content.Substring(start, length);

        if (start > 0) snippet = "..." + snippet;
        if (start + length < content.Length) snippet += "...";

        return snippet;
    }
}
