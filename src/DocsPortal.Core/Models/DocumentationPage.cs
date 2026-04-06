namespace DocsPortal.Core.Models;

public class DocumentationPage
{
    public int Id { get; set; }
    public int VersionId { get; set; }
    public int? ParentPageId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public string? MarkdownContent { get; set; }
    public string? HtmlContent { get; set; }
    public int SortOrder { get; set; }
    public bool IsPublished { get; set; } = true;
    public string Language { get; set; } = "en";
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }

    public DocumentVersion Version { get; set; } = null!;
    public DocumentationPage? ParentPage { get; set; }
    public ICollection<DocumentationPage> ChildPages { get; set; } = new List<DocumentationPage>();
}
