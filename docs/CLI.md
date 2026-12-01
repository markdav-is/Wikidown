[Home](Home.md) / CLI <!-- wikidown:breadcrumb -->

# CLI

The `wikidown` dotnet tool reads, writes, moves, reorders, searches, and
link-checks pages in a Wikidown wiki. It keeps `.order` files, breadcrumb
navigation, and (on `move`) links in sync automatically. It's also the
surface AI agents use to maintain a wiki — see [Agents](Agents.md).

## Install

```sh
dotnet tool install -g Wikidown.Cli
```

To update an existing install, see
[Updating](Getting-Started/Updating.md) — a plain push to `main` doesn't
always mean a new NuGet version is available.

### Quick install (no .NET required)

```sh
curl -fsSL https://wikidown.org/install.sh | sh
```

```powershell
irm https://wikidown.org/install.ps1 | iex
```

Both scripts auto-detect: if `dotnet` is on `PATH` they run
`dotnet tool install -g Wikidown.Cli` exactly as above; otherwise they
download a self-contained single-file binary for your platform
(win-x64/win-arm64/linux-x64/linux-arm64/osx-x64/osx-arm64) from this repo's
GitHub Releases (tagged `cli-v*`), extract it, and add it to `PATH`. Either
way nothing else needs installing — the binaries bundle their own .NET
runtime.

The binaries aren't code-signed or notarized yet, so the scripts work around
the resulting OS friction themselves: `install.ps1` runs `Unblock-File` on
the downloaded exe so Windows SmartScreen doesn't flag it, and `install.sh`
strips the `com.apple.quarantine` attribute on macOS so Gatekeeper doesn't
block it. This is a known gap, not a bug — signing/notarization is planned
but not done.

Either install path, the next step is the same: `wikidown init`.

## Wiki root

The CLI defaults to `./docs`. Override with `--root <path>`:

```sh
wikidown list --root ./my-wiki
```

Page paths may be written with or without the leading slash —
`--path Getting-Started/Format` and `--path /Getting-Started/Format` are the
same page, and `.` is the wiki root (`--folder .`). Prefer the slash-less
form under Git Bash on Windows, which rewrites arguments that start with `/`
into `C:/Program Files/Git/...` before the CLI sees them. PowerShell and cmd
pass them through untouched.

The CLI behaves the same on Windows, macOS, and Linux:

- **Text is UTF-8 everywhere**, including piped `--stdin` and redirected
  output (`wikidown read --path Home > home.md`). For multi-line text
  `--file` is identical in every shell. With `--stdin`, note that Windows
  PowerShell 5.1 re-encodes piped text as ASCII unless `$OutputEncoding` is
  set to UTF-8; PowerShell 7 already is.
- **Files keep their own line endings** — and their UTF-8 BOM, if they have
  one — when the CLI rewrites them. New files match the rest of the wiki,
  and a brand-new wiki uses the platform's default (CRLF on Windows). CRLF
  and LF both read fine, in pages and in `.order`; there is nothing to
  normalize.
- **New page names must be portable.** Characters Windows forbids
  (`\ : * ? " < > |`, plus `#`), names ending in a dot or a space, and
  reserved device names (`CON`, `NUL`, `COM1`, …) are refused on every
  platform, so a wiki authored on Linux still checks out on Windows.

## Commands

- `init [--root docs] [--agents claude|copilot|all|none] [--force]` — seed an
  empty wiki with a `/Home` page and install the AI agent configs (Claude Code
  + GitHub Copilot) into the folder containing the wiki root. See
  [Agents](Agents.md). Re-run with `--force` to pick up updated agent configs
  in an existing repo — see [Updating](Getting-Started/Updating.md).
- `list [--path /P]` — list children of a page (or root), one per line as
  `path<TAB>title`, where the title is the page's first `# Heading` (the
  file name, hyphens as spaces, when it has none). `wikidown list`
- `walk [--path /P]` — list every page in the wiki, depth-first in `.order`
  order, one per line as `path<TAB>title` (title from the page's first
  `# Heading`, file name as fallback); with `--path`, only that page's
  descendants. The one-call way for an agent to orient itself before
  editing. `wikidown walk` · `wikidown walk --path /Getting-Started`
- `read --path /P [--section "<heading>"]` — print page markdown to stdout,
  or just one section of it. `--section` matches a heading
  case-insensitively, ignoring leading `#`s and whitespace, and prints that
  heading plus everything below it up to the next heading of the same or
  higher level (a `##` section includes its `###` children; headings inside
  code fences don't count). A miss lists the page's headings; if several
  headings match, the first is printed with a trailing note. A heading
  written as a link matches by its visible text, so `--section "To Do"`
  finds a heading that links the To Do page; the same goes for `--after` on
  `append` and `--section` on `write-section`.
  `wikidown read --path /Getting-Started` ·
  `wikidown read --path /CLI --section "Wiki root"`
- `write --path /P [--file F | --stdin]` — overwrite a page. Auto-injects or
  refreshes the page's breadcrumb line — see
  [Format § Breadcrumb Navigation](Getting-Started/Format.md).
- `edit --path /P (--old T | --old-file F) (--new T | --new-file F | --stdin | --delete) [--all]` —
  replace an exact substring of a page in place, leaving the rest of the
  page untouched; the small-change alternative to `write`.
  The old text must match the page's raw markdown exactly (line endings
  are normalized to the file's, so CRLF vs LF never matters) and, without
  `--all`, exactly once — a miss or an ambiguous match is an error that
  says how many times the text matched. Use `--old-file`/`--new-file` (or
  `--stdin` for the replacement) for multi-line text. Never touches the
  breadcrumb line or `.order`, and never creates a page. Prints the
  changed line numbers with two lines of context. To remove text, pass
  `--delete` instead of a replacement — Windows PowerShell 5.1 drops an
  empty `--new ""` before the CLI ever sees it.
  `wikidown edit --path /Home --old "coming soon" --new "shipped"` ·
  `wikidown edit --path /Home --old " (beta)" --delete`
- `write-section --path /P --section "<heading>" (--file F | --stdin) [--create]` —
  replace the body under one heading, keeping the rest of the page. The
  heading line is preserved verbatim
  and the body from a file or stdin replaces everything after it up to
  the next heading of the same or higher level — `###` children inside a
  `##` section included. Exactly one blank line is kept around the new
  body, so repeated writes don't stack blank lines. A miss lists the
  page's headings (`--create` appends a new `## <heading>` instead), an
  ambiguous match is an error, and breadcrumb/`.order`/line endings are
  untouched.
  `wikidown write-section --path /CLI --section "Wiki root" --file root.md`
- `append --path /P [--after "<heading>"] (--file F | --stdin)` — add a block
  at the end of a page, or with `--after` at the end of that section's
  body, just before the next heading of the same or higher level.
  Exactly one blank line separates the
  block from existing content and the file ends with a single newline, so
  repeated appends never stack blank lines. A miss lists the page's
  headings, an ambiguous match is an error, and breadcrumb/`.order`/line
  endings are untouched.
  `wikidown append --path /Home --after "Open concerns" --file concern.md`
- `new --path /P [--title T] [--file F | --stdin]` — create a new page.
- `move --from /A --to /B [--dry-run]` — rename or move a page (subpages
  travel with it). Rewrites inbound links from every other page that pointed
  at the old path, rewrites the moved page's own relative links and images
  if the move changed its folder depth (e.g. moving `/Encounters/Foo` to
  `/Adventures/Bar/Foo` turns `../.attachments/x.png` into
  `../../.attachments/x.png`), rewrites `href`s in raw HTML and inline SVG
  (`<a href>`, `xlink:href`, `<image href>`) the same way, and regenerates the breadcrumb for the moved
  page and every moved descendant. Reports a count and a per-link list of
  what changed. `--dry-run` previews the rewrite without touching any files.
  `--from` can also be a folder that has no page of its own; its subpages
  move with it. Renaming a page within the same folder keeps its position
  in `.order`.
- `kanban init [--path /Kanban]` — create a simple to-do board: a
  dashboard page (default `/Kanban`) with To Do, Doing and Done sub-pages
  and one `##` section per sub-page, each heading linking its sub-page.
  Items are ordinary sub-pages added with `new` and moved with `move`.
  See [Kanban](Getting-Started/Kanban.md).
  `wikidown kanban init` · `wikidown kanban init --path /Home-Projects`
- `delete --path /P [--recursive]` — delete a page (and optionally its subpages).
- `reorder --folder /P --names a,b,c` — rewrite `.order` for a folder.
- `search --query <text>` — full-text search across page bodies.
- `check-links [--no-absolute-check] [--no-index-check] [--fix [--dry-run]]` — walk every page
  and validate that relative markdown links (`[x](../Foo/Bar.md)`), image
  references (`![x](../.attachments/pic.png)`, raw `<img src="...">`, and
  both targets of a click-through `[![alt](img.png)](full.png)`), and `href`s in
  raw HTML and inline SVG (`<a href>`, `xlink:href`, `<image href>`), and `src` on
  custom elements (`<wa-lightbox-item src>`) resolve to real files
  relative to the linking page's folder (links inside code blocks and inline
  code are examples and are skipped). The match is case-exact on every
  platform, so a link that only resolves because Windows or macOS ignores
  case is reported before it 404s on a case-sensitive host such as GitHub
  Pages. By default also:
  - flags every "/"-rooted link in page bodies that names something in the
    wiki — a title path like `[x](/Foo/Bar)` or a root path to a wiki file
    like `![m](/.attachments/map.png)` or `[x](/Cards.md)` — as
    `(absolute link (404s on github.com and Pages project sites; run check-links --fix))`,
    since github.com resolves those against the repo root and a GitHub Pages
    project site against the domain root (`--no-absolute-check` to skip).
    `--fix` rewrites them relative to the linking page. A "/"-rooted link
    that names nothing in the wiki (`/Nope`) is reported as a plain
    `(broken link)` instead, even with `--no-absolute-check`; a bare `/`
    link is ignored;
  - audits that every subpage folder has an index page and that the index
    page links every child in its body, since `WikiRepository.Write` can
    create a grandchild page without its parent ever existing, silently
    orphaning the subtree from `wikidown list` / `wikidown search` / the rest
    of `check-links` itself (`--no-index-check` to skip). See
    [Format § Index Pages](Getting-Started/Format.md).

  Always (even with `--no-absolute-check`) it also reports:
  - links and images whose target is a file **outside the wiki root**
    (`../../assets/x.png`, or `/assets/x.png` resolving to the Git repo
    root), as `(outside the wiki; run check-links --fix)` — no publishing
    route (`export-html`, `export-pdf`) ships files
    outside the wiki. Links to `.md` files outside the wiki are not
    flagged. A target starting with `/` resolves against the wiki root if
    the file exists there (then it's an absolute link, above), otherwise
    against the project root (the Git repo root, or the wiki's parent
    folder when there's no Git repo);
  - managed copies under `.attachments/from-repo/` that are stale
    (`<path>  (copy differs from its source; run check-links --fix)`) or
    unused (`<path>  (copy no page references; run check-links --fix)`).

  `--fix` resolves those: it copies each outside file byte-for-byte into
  `.attachments/from-repo/`, mirroring its path from the repo root
  (`/assets/cards/duck.png` → `.attachments/from-repo/assets/cards/duck.png`),
  and rewrites only the link target to the page-relative path of the copy
  (fragments such as `#page=2` and line endings are kept; no resizing).
  Files outside the repo entirely (`C:\art\x.png`, a `file:` URI) go to
  `.attachments/from-external/` with a warning and are never refreshed.
  `--fix` also refreshes stale copies, deletes unused ones (they're
  Git-tracked, so review the diff), and keeps a copy whose source was
  deleted, with a warning. It also makes "/"-rooted links relative to the
  linking page, keeping any fragment — on page `/Cards/Movement`,
  `/Rules#setup` → `../Rules.md#setup` and `/.attachments/map.png` →
  `../.attachments/map.png`. It prints `relink page:line old -> new`, then
  `copy|refresh|delete <path>` lines; `--fix --dry-run` prints the same
  prefixed with "would" and writes nothing.
  `wikidown check-links --fix --dry-run` · `wikidown check-links --fix`

  Prints one line per issue as `page:line -> target  (reason)` (link
  issues) or `folder -> detail  (reason)` (index issues), and exits
  non-zero if any issues are found, so it's CI-friendly. See
  [Format § Fixing check-links failures](Getting-Started/Format.md) for how
  to resolve each kind of reported issue.
- `backfill-breadcrumbs [--dry-run]` — one-time catch-up for a wiki that
  predates breadcrumb navigation: re-saves every page that has
  an ancestor but is missing its breadcrumb line, so it picks one up. Only
  needed once per existing wiki — `write`, `new`, and `move` all maintain
  breadcrumbs automatically going forward, so a wiki that's always been
  edited through this CLI never needs it. `--dry-run`
  lists which pages would change without writing anything. Prints a count.
- `export-pdf --output <path> [--from /Link/Path] [--title T] [--no-cover] [--no-toc] [--allow-html-skip]` —
  combine the whole wiki (or a subtree, with `--from`) into a single linked
  PDF:
  - an optional cover page (title defaults to the repo's folder name,
    override with `--title`, skip with `--no-cover`);
  - an optional in-document table of contents with page numbers and
    clickable entries, indented to match the nav hierarchy (skip with
    `--no-toc`), on the cover page when there is one;
  - one section per wiki page, with each page's own leading `# Title`
    heading placed at its nav depth, so the PDF's bookmark/outline panel
    mirrors the wiki's folder structure instead of listing every page flat;
  - internal wiki links — relative `.md` links, legacy absolute
    title-paths, and same-page `#fragment` links to headings — become real
    in-PDF jumps, not dead hrefs;
  - full markdown fidelity: headings, bold/italic, inline code, nested
    bullet/numbered lists, fenced code blocks, block quotes, pipe tables,
    and images (embedded when the relative path resolves; an image on its own line is centered at 75% of the text width, smaller if that would make it taller than three-quarters of a page).

  A missing/broken image renders a visible placeholder and prints
  `warning: {page}: image not found: {target}` (mirroring `check-links`);
  the export still completes, but the command exits 1 if there were any
  warnings (0 otherwise). Raw HTML in a page's markdown (e.g. a `<div>`)
  is unsupported and fails the whole export by default — pass
  `--allow-html-skip` to instead render a
  `[unsupported HTML block omitted]` placeholder and continue. An image
  or link pointing at a file outside the wiki prints
  `warning: {page}: outside the wiki: {target} (run check-links --fix)`
  and also makes the command exit 1; nothing is rewritten. A target
  starting with `/` follows the same rule as `check-links` (wiki root if
  the file is there, else the repo root — never the drive root).
  For example: `wikidown export-pdf --output wiki.pdf`.

  PDF font resolution is cross-platform: an embedded `EmbeddedFontResolver`
  ships Atkinson Hyperlegible Next (body text) and Atkinson Hyperlegible
  Mono (code) TrueType fonts inside the Wikidown.Pdf assembly instead of
  resolving fonts from the host OS (SIL Open Font License 1.1). Characters
  those fonts lack (arrows, box drawing, Greek, Cyrillic) are set in the
  also-embedded DejaVu Sans / DejaVu Sans Mono instead of printing blank.
  `export-pdf` works identically on Windows, Linux, and macOS.
- `pages [--title T] [--theme] [--force]` — set the wiki up to publish to
  GitHub Pages through a pipeline: writes `.github/workflows/pages.yml` at
  the root of the git checkout (it calls Wikidown's reusable workflow, which
  runs `export-html` and deploys) and a `_config.yml` in the wiki root.
  `--theme` also copies the starter theme (`_layouts/`, `_includes/`,
  `assets/wikidown.css`, the root `index.html` redirect) into the wiki for
  editing; without it the built-in theme is used. `--title` sets the site
  title (defaults to the repo folder name); `--force` overwrites existing
  files. It also lists leftovers from GitHub's Jekyll builder
  (`_data/navigation.yml`, Gemfiles, Jekyll keys in `_config.yml`), which
  0.14.0 dropped. Commit, set **Settings → Pages → Source** to "GitHub
  Actions", and push. See [Publishing to GitHub
  Pages](Getting-Started/Publishing-to-GitHub-Pages.md) and [Migrating from
  Jekyll Publishing](Getting-Started/Migrating-from-Jekyll-Publishing.md).
- `export-html --output <dir> [--base-url /prefix] [--title T] [--clean]` —
  render the wiki to a complete static site, in-process (Markdig + Fluid).
  This is how every Wikidown site is built. One
  `.html` per page, `index.html` redirect, `assets/` and `.attachments/`
  copied through, along with every other root static file (images,
  install scripts, favicons); relative `.md` links rewritten to `.html` (including `href`s in raw HTML and
  inline SVG; an inline `<svg>` block stays one HTML block across blank lines),
  titles from the first heading, nav built live from `.order`, and
  `_config.yml`'s `favicon` and `wikidown.exclude_from_site` honored, and the
  modules and styles in `wikidown.web_components` added to every page (see
  [Web Components](Site-Templates/Web-Components.md)). Uses theme files from
  the wiki root when present (so customizations apply) and the built-in
  copy otherwise. A leftover `_data/navigation.yml` is ignored, with a warning. `--base-url` prefixes
  theme links for sites served under a path (GitLab project sites);
  `--clean` empties the output folder first. Each reference to a file
  outside the wiki prints
  `warning: {page}: outside the wiki: {target} (run check-links --fix)`
  and the command exits 1; it never rewrites anything. Use it for local
  preview, and in CI for GitHub Pages (via `pages`), GitLab Pages, Azure
  Static Web Apps, or any static host — see [Publishing to GitHub
  Pages](Getting-Started/Publishing-to-GitHub-Pages.md).

See [Format](Getting-Started/Format.md) for the on-disk format the CLI
maintains, including the relative-link convention that `check-links`
enforces and the breadcrumb navigation it injects.
