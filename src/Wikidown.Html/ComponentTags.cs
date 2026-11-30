using System.Net;

namespace Wikidown.Html;

// The <link> and <script type="module"> tags that load a site's web
// components, added to every exported page whatever its layout, so a
// custom layout can't forget them. Page markup never names an
// implementation: swapping one is a config change.
public sealed class ComponentTags
{
    private readonly IReadOnlyList<string> _styles;
    private readonly IReadOnlyList<string> _modules;

    private ComponentTags(IReadOnlyList<string> styles, IReadOnlyList<string> modules)
    {
        _styles = styles;
        _modules = modules;
    }

    public static ComponentTags Resolve(WebComponents config, string wikiRoot, ThemeFiles theme, string baseUrl) =>
        new(
            config.Styles.Select(u => Url(u, "styles", wikiRoot, theme, baseUrl)).ToList(),
            config.Modules.Select(u => Url(u, "modules", wikiRoot, theme, baseUrl)).ToList());

    // https:// and protocol-relative URLs load from a CDN as written. Every
    // other path is site-local, from the wiki root, and must ship with the
    // export: a typo should fail the build, not 404 on the live site.
    private static string Url(string url, string key, string wikiRoot, ThemeFiles theme, string baseUrl)
    {
        if (url.StartsWith("https://", StringComparison.OrdinalIgnoreCase) || url.StartsWith("//", StringComparison.Ordinal))
            return url;
        if (url.Contains("://", StringComparison.Ordinal))
            throw new InvalidOperationException($"_config.yml: wikidown.web_components.{key}: {url} must be https:// or a path in the wiki");

        var path = url.Split('?', '#')[0].Trim('/');
        var segments = path.Split('/');
        if (path.Length == 0 || segments.Any(s => s is ".." or "."))
            throw new InvalidOperationException($"_config.yml: wikidown.web_components.{key}: {url} is not a file in the wiki");
        if (segments.Any(s => s.StartsWith('_') || s.StartsWith('.')))
            throw new InvalidOperationException(
                $"_config.yml: wikidown.web_components.{key}: {url} is in a folder the export doesn't copy (_ or . prefix); put it under /assets/components/");
        if (!theme.Has(path) && !File.Exists(Path.Combine(wikiRoot, path.Replace('/', Path.DirectorySeparatorChar))))
            throw new InvalidOperationException($"_config.yml: wikidown.web_components.{key}: {url} not found in the wiki");
        return baseUrl + "/" + url.TrimStart('/');
    }

    public string Inject(string html)
    {
        if (_styles.Count == 0 && _modules.Count == 0) return html;
        var newline = html.Contains("\r\n", StringComparison.Ordinal) ? "\r\n" : "\n";

        var links = string.Concat(_styles
            .Where(u => !html.Contains($"href=\"{u}\"", StringComparison.Ordinal))
            .Select(u => $"  <link rel=\"stylesheet\" href=\"{WebUtility.HtmlEncode(u)}\">{newline}"));
        var scripts = string.Concat(_modules
            .Where(u => !html.Contains($"src=\"{u}\"", StringComparison.Ordinal))
            .Select(u => $"  <script type=\"module\" src=\"{WebUtility.HtmlEncode(u)}\"></script>{newline}"));

        var head = html.IndexOf("</head>", StringComparison.OrdinalIgnoreCase);
        html = head < 0 ? links + html : html.Insert(head, links);
        var body = html.LastIndexOf("</body>", StringComparison.OrdinalIgnoreCase);
        return body < 0 ? html + scripts : html.Insert(body, scripts);
    }
}
