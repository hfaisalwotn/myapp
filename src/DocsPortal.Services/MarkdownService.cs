using System.Text.RegularExpressions;
using DocsPortal.Core.Interfaces;
using Markdig;

namespace DocsPortal.Services;

public partial class MarkdownService : IMarkdownService
{
    private readonly MarkdownPipeline _pipeline;

    public MarkdownService()
    {
        _pipeline = new MarkdownPipelineBuilder()
            .UseAdvancedExtensions()
            .UseAutoIdentifiers()
            .Build();
    }

    public MarkdownRenderResult Render(string markdown)
    {
        if (string.IsNullOrWhiteSpace(markdown))
            return new MarkdownRenderResult();

        var html = Markdown.ToHtml(markdown, _pipeline);
        var toc = ExtractTableOfContents(html);

        return new MarkdownRenderResult
        {
            Html = html,
            TableOfContents = toc
        };
    }

    private static List<TocEntry> ExtractTableOfContents(string html)
    {
        var toc = new List<TocEntry>();
        var matches = HeadingRegex().Matches(html);

        foreach (Match match in matches)
        {
            var level = int.Parse(match.Groups[1].Value);
            if (level is >= 2 and <= 3)
            {
                toc.Add(new TocEntry
                {
                    Id = match.Groups[2].Value,
                    Text = StripHtmlTags(match.Groups[3].Value),
                    Level = level
                });
            }
        }

        return toc;
    }

    private static string StripHtmlTags(string input) =>
        HtmlTagRegex().Replace(input, string.Empty);

    [GeneratedRegex(@"<h([1-6])\s+id=""([^""]+)""[^>]*>(.*?)</h\1>", RegexOptions.IgnoreCase | RegexOptions.Singleline)]
    private static partial Regex HeadingRegex();

    [GeneratedRegex(@"<[^>]+>")]
    private static partial Regex HtmlTagRegex();
}
