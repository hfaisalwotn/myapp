namespace DocsPortal.Core.Models;

public class DocumentVersion
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string VersionNumber { get; set; } = string.Empty;
    public string Slug { get; set; } = string.Empty;
    public bool IsLatest { get; set; }
    public bool IsDeprecated { get; set; }
    public DateTime? ReleaseDate { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public Product Product { get; set; } = null!;
    public ICollection<DocumentationPage> Pages { get; set; } = new List<DocumentationPage>();
}
