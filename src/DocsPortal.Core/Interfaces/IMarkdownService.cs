namespace DocsPortal.Core.Interfaces;

public class MarkdownRenderResult
{
    public string Html { get; set; } = string.Empty;
    public List<TocEntry> TableOfContents { get; set; } = new();
}

public class TocEntry
{
    public string Id { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public int Level { get; set; }
}

public interface IMarkdownService
{
    MarkdownRenderResult Render(string markdown);
}
