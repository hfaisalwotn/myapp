using DocsPortal.Core.Interfaces;
using DocsPortal.Core.Models;

namespace DocsPortal.Web.ViewModels;

public class HomeViewModel
{
    public List<Product> Products { get; set; } = new();
}

public class ProductLandingViewModel
{
    public Product Product { get; set; } = null!;
    public DocumentVersion? Version { get; set; }
    public List<DocumentVersion> AllVersions { get; set; } = new();
    public List<DocumentationPage> RootPages { get; set; } = new();
}

public class DocumentPageViewModel
{
    public Product Product { get; set; } = null!;
    public DocumentVersion Version { get; set; } = null!;
    public List<DocumentVersion> AllVersions { get; set; } = new();
    public DocumentationPage Page { get; set; } = null!;
    public string RenderedHtml { get; set; } = string.Empty;
    public List<TocEntry> TableOfContents { get; set; } = new();
    public List<DocumentationPage> SidebarPages { get; set; } = new();
    public DocumentationPage? PreviousPage { get; set; }
    public DocumentationPage? NextPage { get; set; }
    public List<BreadcrumbItem> Breadcrumbs { get; set; } = new();
}

public class BreadcrumbItem
{
    public string Title { get; set; } = string.Empty;
    public string? Url { get; set; }
}

public class SearchResultsViewModel
{
    public string Query { get; set; } = string.Empty;
    public List<SearchResultItem> Results { get; set; } = new();
}

public class SearchResultItem
{
    public DocumentationPage Page { get; set; } = null!;
    public string Snippet { get; set; } = string.Empty;
    public string Url { get; set; } = string.Empty;
}

// Admin ViewModels
public class AdminDashboardViewModel
{
    public int ProductCount { get; set; }
    public int TotalPages { get; set; }
    public int DraftPages { get; set; }
    public List<DocumentationPage> RecentPages { get; set; } = new();
    public List<Product> Products { get; set; } = new();
}

public class AdminPageEditViewModel
{
    public int Id { get; set; }
    public int VersionId { get; set; }
    public int? ParentPageId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? MarkdownContent { get; set; }
    public int SortOrder { get; set; }
    public bool IsPublished { get; set; } = true;
    public string Language { get; set; } = "en";

    // For dropdowns
    public List<DocumentVersion> AvailableVersions { get; set; } = new();
    public List<DocumentationPage> AvailableParentPages { get; set; } = new();
    public string? ProductSlug { get; set; }
    public string? VersionSlug { get; set; }
}

public class AdminVersionEditViewModel
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string VersionNumber { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public bool IsLatest { get; set; }
    public bool IsDeprecated { get; set; }
    public string? ProductName { get; set; }
}
