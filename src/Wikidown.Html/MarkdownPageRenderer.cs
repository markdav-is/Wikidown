using System.Text.RegularExpressions;
using Markdig;
using Markdig.Extensions.AutoIdentifiers;
using Markdig.Renderers;
using Markdig.Syntax;
using Markdig.Syntax.Inlines;
using Wikidown.Core;

namespace Wikidown.Html;

public sealed record RenderedPage(string Title, string Html);

// Markdown -> HTML for one wiki page: relative `.md` links become `.html`,
// and the title comes from the first `# Heading`, which stays in the body.
public static partial class MarkdownPageRenderer
{
    private static readonly MarkdownPipeline Pipeline = new MarkdownPipelineBuilder()
        .UseAdvancedExtensions()
        .UseAutoIdentifiers(AutoIdentifierOptions.GitHub)
        .Build();

    public static RenderedPage Render(string markdown, string fallbackTitle, IReadOnlyCollection<string>? heldTags = null)
    {
        var html = RenderWithLinks(Parse(markdown, heldTags),RewriteMarkdownLink, images: false);
        var title = PageTitle.FromMarkdown(markdown) ?? fallbackTitle;
        return new RenderedPage(title, html);
    }

    /// <summary>
    /// A page's body for showing inside another page (the wiki_body
    /// filter): no breadcrumb, optionally no first H1, and every relative
    /// link and image made site-absolute, since the host page usually sits
    /// in a different folder than the page the links were written for.
    /// </summary>
    public static string RenderBody(
        string markdown, string pageLinkPath, string baseUrl, bool stripTitle, IReadOnlyCollection<string>? heldTags = null)
    {
        var document = Parse(Breadcrumb.Strip(markdown), heldTags);
        if (stripTitle && document.FirstOrDefault(b => b is HeadingBlock { Level: 1 }) is { } h1)
            document.Remove(h1);
        var folder = pageLinkPath[..(pageLinkPath.LastIndexOf('/') + 1)];
        return RenderWithLinks(document, url => SiteAbsolute(RewriteMarkdownLink(url), folder, baseUrl), images: true);
    }

    private static string RenderWithLinks(MarkdownDocument document, Func<string, string> rewrite, bool images)
    {
        foreach (var link in document.Descendants<LinkInline>())
        {
            if (link.Url is null || link.IsImage && !images) continue;
            link.Url = rewrite(link.Url);
        }

        // Raw HTML (an inline SVG map's <a> regions) isn't in the link tree.
        // Code is HTML-escaped by now, so only real tags match.
        return LinkChecker.HtmlHref().Replace(ToHtml(document), match =>
        {
            var href = match.Groups["href"];
            var offset = href.Index - match.Index;
            return match.Value[..offset] + rewrite(href.Value) + match.Value[(offset + href.Length)..];
        });
    }

    // "Pinebox.md" written in /Venues/ -> "/base/Venues/Pinebox.html".
    private static string SiteAbsolute(string url, string folder, string baseUrl)
    {
        if (url.Length == 0 || url[0] is '#' or '/' || UrlScheme().IsMatch(url)) return url;
        var resolved = new Uri(new Uri("http://wiki.invalid" + folder), url);
        return baseUrl + resolved.PathAndQuery + resolved.Fragment;
    }

    [GeneratedRegex(@"^[A-Za-z][A-Za-z0-9+.-]*:")]
    private static partial Regex UrlScheme();

    /// <summary>
    /// The page body exactly as the site renders it, but with links left as
    /// written, for hosts (the web editor) that map links themselves.
    /// </summary>
    public static string ToHtml(string markdown, IReadOnlyCollection<string>? heldTags = null) =>
        ToHtml(Parse(markdown, heldTags));

    private static MarkdownDocument Parse(string markdown, IReadOnlyCollection<string>? heldTags = null) =>
        Markdown.Parse(KeepBlocksWhole(markdown, heldTags ?? []), Pipeline);

    // CommonMark ends a raw HTML block at the first blank line, so an inline
    // SVG, or a configured custom element such as a gallery, falls apart
    // into paragraphs if it has one. Blank lines mean nothing inside that
    // markup; drop them between a line-opening tag and its matching close.
    private static string KeepBlocksWhole(string markdown, IReadOnlyCollection<string> heldTags)
    {
        var tags = heldTags.Prepend("svg")
            .Where(t => markdown.Contains("<" + t, StringComparison.OrdinalIgnoreCase))
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
        if (tags.Count == 0) return markdown;

        var lines = markdown.Split('\n');
        var drop = new HashSet<int>();
        var prose = LinkChecker.ProseLines(lines).ToHashSet();
        for (var i = 0; i < lines.Length; i++)
        {
            if (!prose.Contains(i)) continue;
            var tag = tags.FirstOrDefault(t => OpenTag(t, anchored: true).IsMatch(lines[i]));
            if (tag is null) continue;
            var close = MatchingClose(lines, i, tag);
            if (close < 0) break;
            for (var j = i + 1; j < close; j++)
                if (string.IsNullOrWhiteSpace(lines[j])) drop.Add(j);
            i = close;
        }
        return drop.Count == 0 ? markdown : string.Join('\n', lines.Where((_, i) => !drop.Contains(i)));
    }

    // Counts nested opens of the same tag, so a gallery inside a gallery
    // (or an <svg> inside an <svg>) closes at the right line.
    private static int MatchingClose(string[] lines, int start, string tag)
    {
        var open = OpenTag(tag, anchored: false);
        var close = new Regex($@"</{Regex.Escape(tag)}\s*>", RegexOptions.IgnoreCase);
        var depth = 0;
        for (var i = start; i < lines.Length; i++)
        {
            depth += open.Matches(lines[i]).Count - close.Matches(lines[i]).Count;
            if (depth <= 0) return i;
        }
        return -1;
    }

    private static Regex OpenTag(string tag, bool anchored) =>
        new((anchored ? "^ {0,3}" : "") + $@"<{Regex.Escape(tag)}(?=[\s/>]|$)", RegexOptions.IgnoreCase);

    private static string ToHtml(MarkdownDocument document)
    {
        using var writer = new StringWriter();
        var renderer = new HtmlRenderer(writer);
        Pipeline.Setup(renderer);
        renderer.Render(document);
        return writer.ToString();
    }

    // Only relative links to markdown files are touched, same as
    // jekyll-relative-links: absolute URLs, anchors, and site-absolute
    // paths pass through unchanged.
    public static string RewriteMarkdownLink(string url)
    {
        if (url.Length == 0 || url[0] is '#' or '/' || url.Contains("://", StringComparison.Ordinal)
            || url.StartsWith("mailto:", StringComparison.OrdinalIgnoreCase))
            return url;

        var hash = url.IndexOf('#');
        var path = hash < 0 ? url : url[..hash];
        var fragment = hash < 0 ? "" : url[hash..];
        if (!path.EndsWith(".md", StringComparison.OrdinalIgnoreCase)) return url;
        return path[..^3] + ".html" + fragment;
    }
}
