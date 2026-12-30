[Home](Home.md) / Release Notes <!-- wikidown:breadcrumb -->

# Release Notes

What changed in each Wikidown release, and where to get it. Newest first.
For how to update an existing install, see
[Updating](Getting-Started/Updating.md).

## Unreleased

Not in a release yet. The web editor changes go live when the editor at
`https://wikidown.app/` is next deployed.

### What changed

- **Web editor: sign in, then pick a repository.** The home page is the
  sign-in page: Sign in with GitHub, or a personal access token. After
  that, "Open a wiki" lists your repositories with a search box and the
  wikis you opened recently. A repository opens on its default branch with
  the `docs` folder; change either from the wiki's ⋮ menu. GitLab and
  Azure DevOps still connect with a token on `/connect`. See
  [Editor](Editor.md#sign-in-and-open-a-wiki).
- **Web editor: create, rename, move, reorder and delete pages and
  folders.** The tree header has New page and New kanban, and every page in
  the tree has a ⋮ menu. Each change is one commit and uses the same code
  as the CLI, so `.order`, breadcrumbs and links from other pages stay
  correct. See [Pages and folders](Editor.md#pages-and-folders).
- **Web editor: a better editor.** The Monaco editor gains three
  views (editor only, side by side, preview only), more toolbar buttons,
  keyboard shortcuts, lists that continue on Enter, and a "Link to page…"
  picker. Paste, drop or pick an image and it is committed to
  `.attachments/` with a relative link inserted. See
  [Browse and edit](Editor.md#browse-and-edit).
- **Web editor: kanban board.** A kanban dashboard page opens as a board.
  Drag cards between columns, and add cards and columns; each action is one
  commit. See [Kanban](Getting-Started/Kanban.md#in-the-web-editor).
- **Web editor: sample wiki.** "Try the sample wiki" on the home page opens
  a wiki stored only in your browser, so you can try the editor without
  signing in or committing anything.

## 0.15.1 — 30 December 2026

A maintenance release: security updates for bundled packages, and clearer
errors for bad YAML. Updating is recommended.

### What changed

- **Security updates for bundled packages.** YamlDotNet is now 18.1.2
  ([GHSA-r5w3-c3gf-w53h](https://github.com/advisories/GHSA-r5w3-c3gf-w53h))
  and System.Security.Cryptography.Pkcs is 8.0.2
  ([GHSA-846f-f764-76mx](https://github.com/advisories/GHSA-846f-f764-76mx),
  [GHSA-2fmv-rv2c-59x7](https://github.com/advisories/GHSA-2fmv-rv2c-59x7)).
- **Fix: YAML that refers to itself no longer crashes `export-html`.** A
  `_data` file with an alias to a value that contains it now stops the
  export with an error naming the file and line. So does a list or map
  used as a key.
- **Example: a contact form.** `<contact-form>` is a component to copy
  into your wiki. It sends an ordinary HTML form through Formspree without
  leaving the page. See [Contact Form](Site-Templates/Contact-Form.md).

### Where to get it

| Component | Link |
|---|---|
| `wikidown` CLI (NuGet global tool) | [Wikidown.Cli 0.15.1](https://www.nuget.org/packages/Wikidown.Cli/0.15.1) — `dotnet tool update -g Wikidown.Cli` |
| `Wikidown.Core` library | [Wikidown.Core 0.15.1](https://www.nuget.org/packages/Wikidown.Core/0.15.1) |
| Self-contained CLI binaries (no .NET needed) | [GitHub Release cli-v0.15.1](https://github.com/markdav-is/Wikidown/releases/tag/cli-v0.15.1) — win/linux/osx, x64 and arm64; or re-run the [install script](CLI.md) |

The agent skill files that `wikidown init` installs now point to the
contact form example; run `wikidown init --force` after updating to pick
it up.

## 0.15.0 — 1 December 2026

Published sites can use web components: custom HTML elements such as a
photo gallery, loaded from a CDN or from the wiki.

### What changed

- **Web components in published sites.** A `web_components` section
  under `wikidown:` in `_config.yml` lists component modules and styles,
  and `export-html` adds them to every page, whatever its layout. CDN
  URLs (`https://`, with a pinned version) are the easy way to use a
  public library such as Web Awesome. A local path that isn't in the wiki,
  or wouldn't be copied to the site, stops the export instead of
  publishing a broken link. See
  [Web Components](Site-Templates/Web-Components.md).
- **Built-in photo gallery.** `<wikidown-gallery>` comes with the starter
  theme: a grid of thumbnails that opens a full-screen viewer with
  previous and next buttons, arrow keys and Escape. With JavaScript off,
  it is still a grid of links to the full images.
- **Component blocks stay whole.** Custom elements listed under `tags:`
  keep their HTML block together across blank lines, as inline `<svg>`
  already did, and their contents are published exactly as written.
- **Fix: inline SVG with a self-closing `<svg/>` inside.** A nested
  self-closing `<svg .../>` no longer stops the outer `<svg>` block from
  being held together.
- **`check-links` checks `src` on custom elements,** such as
  `<wa-lightbox-item src="…">`.
- **`wikidown move` moves a folder that has no page of its own.** Its
  subpages go with it.
- **`wikidown move` keeps a renamed page in place.** Renaming a page within
  the same folder keeps its position in `.order`; before, it went to the
  end.

### Where to get it

| Component | Link |
|---|---|
| `wikidown` CLI (NuGet global tool) | [Wikidown.Cli 0.15.0](https://www.nuget.org/packages/Wikidown.Cli/0.15.0) — `dotnet tool update -g Wikidown.Cli` |
| `Wikidown.Core` library | [Wikidown.Core 0.15.0](https://www.nuget.org/packages/Wikidown.Core/0.15.0) |
| Self-contained CLI binaries (no .NET needed) | [GitHub Release cli-v0.15.0](https://github.com/markdav-is/Wikidown/releases/tag/cli-v0.15.0) — win/linux/osx, x64 and arm64; or re-run the [install script](CLI.md) |

The agent skill files that `wikidown init` installs gain a Web components
section; run `wikidown init --force` after updating to pick it up.

## 0.14.1 — 14 November 2026


The agent files that `wikidown init` installs now cover everything
Wikidown does, not just page editing. The `wikidown` skill adds
publishing (`wikidown pages`, `export-html`), site templates and `_data/`
files for docs and marketing sites, landing pages, PDF export, and
clickable image maps, and its description triggers on those tasks. The
Claude subagent and Copilot agent point to it for site work. To pick up
the new files in an existing repo, update the CLI and run
`wikidown init --force`.

### Where to get it

| Component | Link |
|---|---|
| `wikidown` CLI (NuGet global tool) | [Wikidown.Cli 0.14.1](https://www.nuget.org/packages/Wikidown.Cli/0.14.1) — `dotnet tool update -g Wikidown.Cli` |
| `Wikidown.Core` library | [Wikidown.Core 0.14.1](https://www.nuget.org/packages/Wikidown.Core/0.14.1) |
| Self-contained CLI binaries (no .NET needed) | [GitHub Release cli-v0.14.1](https://github.com/markdav-is/Wikidown/releases/tag/cli-v0.14.1) — win/linux/osx, x64 and arm64; or re-run the [install script](CLI.md) |

No other changes from 0.14.0.

## 0.14.0 — 14 November 2026

**Breaking:** wikis publish only through a pipeline that runs
`wikidown export-html`. GitHub's built-in Jekyll builder ("Deploy from a
branch") is no longer supported, and `wikidown pages` now writes a GitHub
Actions workflow instead of a Jekyll site. A wiki that publishes with
"Deploy from a branch" needs a few minutes of changes: see [Migrating from
Jekyll Publishing](Getting-Started/Migrating-from-Jekyll-Publishing.md).
Sites already deployed by `export-html` (the `wiki-pages.yml` workflow,
GitLab Pages) only need to delete `_data/navigation.yml`.

One renderer means the site you preview locally is the site that deploys,
and [Site Templates](Site-Templates.md) features work on every site.

### Where to get it

| Component | Link |
|---|---|
| `wikidown` CLI (NuGet global tool) | [Wikidown.Cli 0.14.0](https://www.nuget.org/packages/Wikidown.Cli/0.14.0) — `dotnet tool update -g Wikidown.Cli` |
| `Wikidown.Core` library | [Wikidown.Core 0.14.0](https://www.nuget.org/packages/Wikidown.Core/0.14.0) |
| Self-contained CLI binaries (no .NET needed) | [GitHub Release cli-v0.14.0](https://github.com/markdav-is/Wikidown/releases/tag/cli-v0.14.0) — win/linux/osx, x64 and arm64; or re-run the [install script](CLI.md) |
| GitHub Actions workflow | `markdav-is/Wikidown/.github/workflows/wiki-pages.yml@main` — see [The workflow](Getting-Started/Publishing-to-GitHub-Pages.md#the-workflow) |

The web editor and the Visual Studio extension (1.6.0) are unchanged.

### What changed

- **`wikidown pages` sets up a pipeline.** It writes
  `.github/workflows/pages.yml` at the root of the git checkout, which calls
  the reusable `wiki-pages.yml` workflow, plus a `_config.yml` with no
  Jekyll settings. The theme stays built in unless you pass the new
  `--theme` flag to copy it into the wiki for editing. It also lists Jekyll
  leftovers you can delete.
- **No more `_data/navigation.yml`.** The CLI no longer writes or refreshes
  it; `export-html` builds the nav from `.order` files on every export and
  warns if the old file is still there. The stock layout's flat-list
  fallback for a missing nav file is gone.
- **Project sites need no `base-url`.** The `wiki-pages.yml` workflow now
  takes the site's path from GitHub when neither the `base-url` input nor
  `baseurl` in `_config.yml` is set, as GitHub's Jekyll builder did.
- **`wikidown move` leaves code alone.** Links inside fenced code blocks
  and inline code are examples, and are no longer rewritten when a page
  moves, matching what `check-links` already ignored.
- **Docs.** A new [Site Templates](Site-Templates.md) section covers
  marketing-style sites: a step-by-step [Building a Marketing
  Site](Site-Templates/Building-a-Marketing-Site.md) how-to, data-driven
  template examples, and a [Template
  Reference](Site-Templates/Template-Reference.md).

## 0.13.0 — 14 November 2026


`export-html` can now build data-driven sites: templates read `_data/`
files and other pages' bodies, and `_config.yml` picks a layout per page
and which page is the site root. See [Data-Driven Sites](Site-Templates/Data-Driven-Templates.md).

### Where to get it

| Component | Link |
|---|---|
| `wikidown` CLI (NuGet global tool) | [Wikidown.Cli 0.13.0](https://www.nuget.org/packages/Wikidown.Cli/0.13.0) — `dotnet tool update -g Wikidown.Cli` |
| `Wikidown.Core` library | [Wikidown.Core 0.13.0](https://www.nuget.org/packages/Wikidown.Core/0.13.0) |
| Self-contained CLI binaries (no .NET needed) | [GitHub Release cli-v0.13.0](https://github.com/markdav-is/Wikidown/releases/tag/cli-v0.13.0) — win/linux/osx, x64 and arm64; or re-run the [install script](CLI.md) |
| GitHub Actions workflow | `markdav-is/Wikidown/.github/workflows/wiki-pages.yml@main` — see [Deploying with GitHub Actions](Getting-Started/Publishing-to-GitHub-Pages.md#the-workflow) |

The web editor and the Visual Studio extension (1.6.0) are unchanged.

### What changed

- **`_data/` files.** Every JSON and YAML file under `_data/` loads into
  `site.data`, with subfolders as nested keys
  (`_data/hops/2026-11.json` is `site.data.hops["2026-11"]`). All
  `_config.yml` keys are also available as `site.*`.
- **Other pages in templates.** `site.pages` entries carry their rendered
  `content`. The new `wiki_body` filter shows another page's body without
  its breadcrumb (`wiki_body: "strip_title"` also drops its first heading),
  with links that work from any page; `wiki_title` gives its title.
- **More Jekyll filters.** `absolute_url`, `markdownify`, `jsonify`,
  `slugify`, `normalize_whitespace`, `xml_escape`, `cgi_escape`, and
  `number_of_words`. `sort` now orders numbers numerically.
- **Per-page layouts and site root.** `wikidown.layouts` in `_config.yml`
  maps pages or `/Folder/*` subtrees to `_layouts/<name>.html`, and
  `wikidown.root_page` serves a page as `index.html`. Without it, the root
  `index.html` now gets a `page` object like other pages.
- **Deploy with GitHub Actions.** A reusable workflow installs the CLI,
  runs `export-html`, and deploys to GitHub Pages.

## 0.12.0 — 21 October 2026

Links inside raw HTML and inline SVG, such as the clickable regions of a
map, now publish, get checked, and follow page moves like markdown links.

### Where to get it

| Component | Link |
|---|---|
| `wikidown` CLI (NuGet global tool) | [Wikidown.Cli 0.12.0](https://www.nuget.org/packages/Wikidown.Cli/0.12.0) — `dotnet tool update -g Wikidown.Cli` |
| `Wikidown.Core` library | [Wikidown.Core 0.12.0](https://www.nuget.org/packages/Wikidown.Core/0.12.0) |
| Self-contained CLI binaries (no .NET needed) | [GitHub Release cli-v0.12.0](https://github.com/markdav-is/Wikidown/releases/tag/cli-v0.12.0) — win/linux/osx, x64 and arm64; or re-run the [install script](CLI.md) |
| Web editor | Updated in place; Monaco editor pane with a Markdown toolbar, and a preview that matches the published site |

The Visual Studio extension is unchanged at 1.6.0.

### What changed

- **Links in raw HTML and inline SVG.** `href` on HTML and SVG `<a>`, SVG
  1.1 `xlink:href`, and `href` on SVG `<image>` are now treated as links
  (see [Format § Raw HTML and inline SVG](Getting-Started/Format.md#raw-html-and-inline-svg)).
  `export-html` rewrites relative `.md` hrefs to `.html`, keeping any
  `#fragment`; `check-links` (and `--fix`) reports broken ones, including a
  missing `<image href>` file; and `wikidown move` rewrites them when the
  page they point at moves.
- **Inline SVG survives blank lines.** `export-html` keeps an
  `<svg>…</svg>` block whole even when it contains blank lines, instead of
  splitting the rest of the map into paragraphs.

## 0.11.0 — 30 September 2026


`check-links --fix` now pulls images and files from outside the wiki into it
and makes "/"-rooted links relative, and page titles come from each page's
`# Heading` instead of its file name.

### Where to get it

| Component | Link |
|---|---|
| `wikidown` CLI (NuGet global tool) | [Wikidown.Cli 0.11.0](https://www.nuget.org/packages/Wikidown.Cli/0.11.0) — `dotnet tool update -g Wikidown.Cli` |
| `Wikidown.Core` library | [Wikidown.Core 0.11.0](https://www.nuget.org/packages/Wikidown.Core/0.11.0) |
| Self-contained CLI binaries (no .NET needed) | [GitHub Release cli-v0.11.0](https://github.com/markdav-is/Wikidown/releases/tag/cli-v0.11.0) — win/linux/osx, x64 and arm64; or re-run the [install script](CLI.md) |
| Web editor | Updated in place; its **Export PDF** table of contents uses page headings |

The Visual Studio extension is unchanged at 1.6.0.

### What changed

- **Images and files outside the wiki.** `wikidown check-links` now reports
  links and images that point at files outside the wiki folder (such as
  `/assets/cards/duck.png` or `../../assets/x.png`), which no publishing
  route ships. `wikidown check-links --fix` copies them into
  `.attachments/from-repo/`, mirroring their path from the repo root, and
  relinks them; re-running it refreshes copies whose source changed and
  removes copies no page uses. `--fix --dry-run` previews the changes. Raw
  `<img src>` tags and click-through links around images
  (`[![alt](img)](full)`) are now checked too.
- **"/"-rooted links become relative.** Links like `/Cards/Movement` or
  `/.attachments/map.png` 404 on github.com and on GitHub Pages project
  sites; `check-links` flags them and `--fix` rewrites them relative to the
  page (`../Cards/Movement.md`).
- **Titles come from the page's `# Heading`.** The site nav (Jekyll and
  `export-html`), the PDF table of contents and bookmarks, and
  `wikidown list`/`walk` now show each page's first `# Heading`, so titles
  can contain `&`, hyphens and other characters a file name can't show. The
  file name is the fallback when a page has no heading. Jekyll sites:
  `_data/navigation.yml` picks up the new titles when you re-run
  `wikidown pages` (theme files you've edited are left alone); commit it.
- **Export warnings.** `export-html` and `export-pdf` warn about references
  to files outside the wiki and exit 1. `export-pdf` no longer resolves
  `/assets/x.png` to the root of the drive.

## 0.10.0 — 29 September 2026


PDF exports are set in Atkinson Hyperlegible, a typeface designed by the
Braille Institute for readers with low vision.

### Where to get it

| Component | Link |
|---|---|
| `wikidown` CLI (NuGet global tool) | [Wikidown.Cli 0.10.0](https://www.nuget.org/packages/Wikidown.Cli/0.10.0) — `dotnet tool update -g Wikidown.Cli` |
| `Wikidown.Core` library | [Wikidown.Core 0.10.0](https://www.nuget.org/packages/Wikidown.Core/0.10.0) |
| Self-contained CLI binaries (no .NET needed) | [GitHub Release cli-v0.10.0](https://github.com/markdav-is/Wikidown/releases/tag/cli-v0.10.0) — win/linux/osx, x64 and arm64; or re-run the [install script](CLI.md) |
| Web editor | Updated in place; its **Export PDF** uses the same fonts |

The Visual Studio extension is unchanged at 1.6.0.

### What changed

- **New PDF fonts.** `wikidown export-pdf` and the web editor's PDF export
  set body text in Atkinson Hyperlegible Next and code in Atkinson
  Hyperlegible Mono (SIL Open Font License 1.1), both built into the tool
  as before.
- **Characters those fonts lack still print.** Arrows, box-drawing lines,
  Greek and Cyrillic fall back to the DejaVu fonts the export used before,
  character by character, instead of coming out blank.

## 0.9.0 and Visual Studio extension 1.6.0 — 27 September 2026

Kanban boards made of ordinary wiki pages, a `check-links` that passes on
real wikis, and PDF exports that no longer drop content from lists. This CLI
release also carries the Windows fixes that shipped in extension 1.5.4.

### Where to get it

| Component | Link |
|---|---|
| `wikidown` CLI (NuGet global tool) | [Wikidown.Cli 0.9.0](https://www.nuget.org/packages/Wikidown.Cli/0.9.0) — `dotnet tool update -g Wikidown.Cli` |
| `Wikidown.Core` library | [Wikidown.Core 0.9.0](https://www.nuget.org/packages/Wikidown.Core/0.9.0) |
| Self-contained CLI binaries (no .NET needed) | [GitHub Release cli-v0.9.0](https://github.com/markdav-is/Wikidown/releases/tag/cli-v0.9.0) — win/linux/osx, x64 and arm64; or re-run the [install script](CLI.md) |
| Visual Studio extension | [Wikidown Wiki Project on the Marketplace](https://marketplace.visualstudio.com/items?itemName=MarkDavis.wikidown) — or let Visual Studio auto-update |
| VSIX download | [GitHub Release vsix-v1.6.0](https://github.com/markdav-is/Wikidown/releases/tag/vsix-v1.6.0) |

### What changed

- **Kanban.** `wikidown kanban init` creates a dashboard page with To Do,
  Doing and Done sub-pages; each item is a sub-page of one of them, and
  moving an item is an ordinary `wikidown move`. See
  [Kanban](Getting-Started/Kanban.md).
- **Headings written as links can be addressed by their text.**
  `--section "To Do"` and `--after "To Do"` find `## [To Do](...)`.
- **`check-links` ignores links inside code blocks and inline code.**
  Example links in documentation no longer count as broken, and no longer
  count as a parent page linking its children.
- **PDF export keeps everything in a list item.** A second paragraph, a
  code block, a quote or a table inside a list item used to be left out of
  the PDF without a word; it now appears under its bullet.
- **Windows fixes from extension 1.5.4** (line endings left alone, UTF-8
  console, portable page names, case-only renames, `edit --delete`) now
  reach the NuGet tool and the standalone binaries.

## Visual Studio extension 1.5.4 — 20 September 2026


A Windows-first pass. Most Wikidown users are on Windows, and a sweep of the
code turned up several places that quietly assumed Unix. They are fixed in
the extension and its bundled CLI now; the same fixes reach the NuGet tool
and the standalone binaries with the next CLI release.

### Where to get it

| Component | Link |
|---|---|
| Visual Studio extension | [Wikidown Wiki Project on the Marketplace](https://marketplace.visualstudio.com/items?itemName=MarkDavis.wikidown) — or let Visual Studio auto-update |
| VSIX download | [GitHub Release vsix-v1.5.4](https://github.com/markdav-is/Wikidown/releases/tag/vsix-v1.5.4) |

### What changed

- **Line endings are left alone.** The CLI and the extension used to write
  LF into every file they touched — `.order`, new pages, whole-page
  rewrites, `init` and `pages` output — leaving a Windows checkout with
  mixed endings and a stream of git "LF will be replaced by CRLF" warnings.
  Now a rewritten file keeps the endings (and UTF-8 BOM) it already had, a
  new file matches the rest of the wiki, and a brand-new wiki uses the
  platform default. CRLF `.order` files were always read correctly; agents
  are now told so, and told never to "fix" them.
- **UTF-8 in and out.** The CLI sets the console to UTF-8, so
  `wikidown read > page.md` and piped `--stdin` no longer mangle accents,
  dashes, and arrows on a Windows console, and edit summaries stop showing
  `?` where an en dash should be.
- **Page names that Windows can't store are refused** with a clear message —
  `Report: Q1` used to vanish into an NTFS alternate data stream, and `CON`
  echoed the page to the terminal while reporting success.
- **Case-only renames work**: `wikidown move --from guide --to Guide` no
  longer fails with "Destination exists" on Windows.
- **`check-links` is case-exact on every platform**, so a link that only
  resolves because Windows ignores case is caught before it 404s on GitHub
  Pages.
- **`edit --delete`** removes the matched text. The old spelling,
  `--new ""`, never reached the CLI from Windows PowerShell 5.1.
- **`export-html --clean`** empties the output folder instead of deleting
  it, which failed whenever Explorer or a terminal had it open.
- **Export to PDF from Visual Studio** quotes its arguments by Windows
  rules, fixing wiki roots that end in a backslash (a drive root).
- **Help, README, and agent instructions** show shell-neutral commands
  (`--file`, slash-less page paths, `.` for the root) and PowerShell
  alongside bash. CI now runs the test suite on Windows as well as Linux.
## 0.8.0 — 15 September 2026

The MCP server is gone: the `wikidown` CLI is now the only surface AI
agents use. `Wikidown.Mcp` is no longer published, the `wikidown-mcp`
executable is retired, and the `wiki_*` tools go with it.

### Where to get it

| Component | Link |
|---|---|
| `wikidown` CLI (NuGet global tool) | [Wikidown.Cli 0.8.0](https://www.nuget.org/packages/Wikidown.Cli/0.8.0) — `dotnet tool update -g Wikidown.Cli` |
| `Wikidown.Core` library | [Wikidown.Core 0.8.0](https://www.nuget.org/packages/Wikidown.Core/0.8.0) |
| Self-contained CLI binaries (no .NET needed) | [GitHub Release cli-v0.8.0](https://github.com/markdav-is/Wikidown/releases/tag/cli-v0.8.0) — win/linux/osx, x64 and arm64; or re-run the [install script](CLI.md) |
| Source | [markdav-is/Wikidown](https://github.com/markdav-is/Wikidown) |

The Visual Studio extension and the browser editor are unchanged in this
release.

### Why

Every `wiki_*` MCP tool was a thin wrapper over the same `wikidown` verb,
so the CLI has had full parity since 0.7.0. Shipping two surfaces meant two
things to keep correct, two things to document, and two version numbers that
had to move together. One surface is easier to keep correct, and an agent
that can run a shell loses nothing.

### What to do

1. Uninstall the old server: `dotnet tool uninstall -g Wikidown.Mcp`.
2. Delete `.mcp.json` and `.vscode/mcp.json` from downstream repos — they
   only wired up `wikidown-mcp`.
3. Re-run `wikidown init --agents all --force` to refresh the agent
   configs. The skill, the Claude Code subagent, and the Copilot agent and
   chat mode now instruct agents to run the CLI — see [Agents](Agents.md).

The tool names map one-to-one onto CLI verbs, so prompts, notes, or
scripts that mention them translate directly:

| MCP tool | CLI verb |
|---|---|
| `wiki_list` | `wikidown list` |
| `wiki_read` (with `section`) | `wikidown read` (with `--section`) |
| `wiki_write` | `wikidown write` |
| `wiki_edit` | `wikidown edit` |
| `wiki_write_section` | `wikidown write-section` |
| `wiki_append` | `wikidown append` |
| `wiki_new` | `wikidown new` |
| `wiki_move` | `wikidown move` |
| `wiki_delete` | `wikidown delete` |
| `wiki_reorder` | `wikidown reorder` |
| `wiki_search` | `wikidown search` |
| `wiki_walk` | `wikidown walk` |

Chat-only hosts that can't run a shell (Claude Desktop, a VS Code chat mode
without a terminal) can no longer edit a wiki directly. The skill gives them
the command list, so they can suggest the exact `wikidown` commands for you
to run instead.

## 0.7.0 — 12 September 2026

The small-change toolkit for agents. Until now the only way to change a
page through the MCP server or CLI was to rewrite all of it; most of a long
editing session on a large wiki was whole-page round-trips for one-line
changes. This release adds four patching tools so an agent pays only for
the text it changes.

### Where to get it

| Component | Link |
|---|---|
| `wikidown` CLI (NuGet global tool) | [Wikidown.Cli 0.7.0](https://www.nuget.org/packages/Wikidown.Cli/0.7.0) — `dotnet tool update -g Wikidown.Cli` |
| `wikidown-mcp` MCP server (NuGet global tool) | [Wikidown.Mcp 0.7.0](https://www.nuget.org/packages/Wikidown.Mcp/0.7.0) — `dotnet tool update -g Wikidown.Mcp` |
| `Wikidown.Core` library | [Wikidown.Core 0.7.0](https://www.nuget.org/packages/Wikidown.Core/0.7.0) |
| Self-contained CLI binaries (no .NET needed) | [GitHub Release cli-v0.7.0](https://github.com/markdav-is/Wikidown/releases/tag/cli-v0.7.0) — win/linux/osx, x64 and arm64; or re-run the [install script](CLI.md) |
| Source | [markdav-is/Wikidown](https://github.com/markdav-is/Wikidown) |

The Visual Studio extension and the browser editor are unchanged in this
release.

### New: patching tools

All four are in the MCP server and the CLI. They match the raw markdown
exactly, detect and preserve the file's line endings (CRLF or LF), never
touch the breadcrumb line or `.order`, never create a page, and fail with
a message that says what to do next — the page's headings on a section
miss, the match count on an ambiguous edit. See [CLI](CLI.md) § Commands
(the MCP Server page was retired with 0.8.0).

- **`wiki_edit` / `wikidown edit`** — replace an exact substring in place,
  with the same contract as Claude Code's `Edit` tool: `old`, `new`,
  optional `replaceAll`. Returns the changed line numbers with two lines
  of context so the agent needn't re-read the page.
- **`wiki_read` with `section` / `wikidown read --section`** — return one
  heading plus everything under it up to the next heading of the same or
  higher level, so a `##` section includes its `###` children. Heading
  match is case-insensitive and ignores `#`s and whitespace; a miss lists
  every heading on the page.
- **`wiki_write_section` / `wikidown write-section`** — replace the body
  under one heading, keeping the heading line and the rest of the page.
  `###` children inside the section are replaced too. Exactly one blank
  line is kept around the new body, so repeated writes are idempotent.
  `createIfMissing` appends a new `##` section instead of failing.
- **`wiki_append` / `wikidown append`** — add a block at the end of a page,
  or at the end of one section with `afterSection`, always separated by
  exactly one blank line. Repeated appends never stack blank lines.

### Agent guidance

The shared skill, the Claude Code subagent, the Copilot agent and chat
mode, and the CLAUDE.md snippet now say: prefer `wiki_edit` for small
changes, `wiki_write_section` for one section, `wiki_append` to add at
the end, and `wiki_write` only for new pages or full rewrites. Re-run
`wikidown init --agents all --force` in a downstream repo to pick these
up — see [Agents](Agents.md).

### Fixes

- **MCP errors now say what went wrong.** The MCP SDK reported every
  failure as a bare `An error occurred invoking 'wiki_x'`, which hid
  messages such as `page already exists` from `wiki_new`. Every tool now
  returns its real message.
- **Concurrent tool calls no longer collide.** Hosts such as Claude Code
  batch independent tool calls, and two edits to the same page in one
  batch raced on the file. Tool calls are now serialized.
- **`wikidown --help` / `-h`** no longer demands a value or valid command
  arguments.

### Upgrading

Follow [Updating](Getting-Started/Updating.md). One gotcha specific to the
MCP server: `dotnet tool update -g Wikidown.Mcp` fails with
`Access to the path ... is denied` while any Claude Code, Claude Desktop,
or VS Code session has `wikidown-mcp` running. Close those sessions (or
stop every `wikidown-mcp` process) first, update, then reopen them. To
confirm you are on the new version, `dotnet tool list -g` must show
`0.7.0` for both tools, `wikidown edit --help` must print a usage block,
and the MCP tool list must show 12 tools including `wiki_edit`.

### Pull requests

[#23](https://github.com/markdav-is/Wikidown/pull/23) `wiki_edit` ·
[#24](https://github.com/markdav-is/Wikidown/pull/24) `wiki_read(section)` ·
[#25](https://github.com/markdav-is/Wikidown/pull/25) `wiki_write_section` ·
[#26](https://github.com/markdav-is/Wikidown/pull/26) `wiki_append` ·
[#27](https://github.com/markdav-is/Wikidown/pull/27) landing + version bump.
Issues [#19](https://github.com/markdav-is/Wikidown/issues/19),
[#20](https://github.com/markdav-is/Wikidown/issues/20),
[#21](https://github.com/markdav-is/Wikidown/issues/21),
[#22](https://github.com/markdav-is/Wikidown/issues/22).

## 0.6.0 — 2 September 2026

- `wikidown export-html`: render the wiki to a static site with the
  starter theme in .NET (Markdig + Fluid), no Jekyll or Ruby — the path
  for GitLab Pages, Azure Static Web Apps, and local preview.
- wikidown.org merged into `/docs`: the product site is now this wiki,
  published with `export-html`.
- Editor: GitLab provider.
- Fixes: `pages` and `export-html` nav linked `/Home` to `Home.html`
  instead of the site root.

Binaries: [cli-v0.6.0](https://github.com/markdav-is/Wikidown/releases/tag/cli-v0.6.0).
