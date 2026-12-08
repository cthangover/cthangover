"""Build sitemap.xml from all .md files in docs/ and quickstart/.

The site is a single-page app served with a history-API fallback,
so every content page is exposed as a real path:

    https://<host>/docs/<slug>
    https://<host>/quickstart/<lang>/<page>
    https://<host>/articles/<slug>

Output:
    <?xml version="1.0" encoding="UTF-8"?>
    <urlset xmlns="http://www.sitemaps.org/schemas/sitemap/0.9">
      <url><loc>...</loc><lastmod>...</lastmod></url>
      ...
    </urlset>
"""

import os
from datetime import datetime, timezone

from article_refs import primary_file
from docs_locales import split_doc_name

SITE_URL = "https://cthangover.ru"
DOCS_DIR = "docs"
QUICKSTART_DIR = "quickstart"
ARTICLES_DIR = "articles"
OUT_FILE = "sitemap.xml"


def lastmod(path):
    """Return the file's modification date as YYYY-MM-DD (UTC)."""
    ts = os.path.getmtime(path)
    return datetime.fromtimestamp(ts, tz=timezone.utc).strftime("%Y-%m-%d")


def collect_docs():
    """Return one canonical URL per documentation article."""
    urls = []
    for root, dirs, files in os.walk(DOCS_DIR):
        dirs[:] = sorted(d for d in dirs if not d.startswith("."))
        for name in sorted(files):
            if not name.endswith(".md") or split_doc_name(name)[1] != "en":
                continue
            full = os.path.join(root, name)
            slug = os.path.relpath(full, DOCS_DIR).replace("\\", "/")[:-3]
            urls.append((f"{SITE_URL}/docs/{slug}", lastmod(full)))
    return urls


def collect_quickstart():
    """Walk quickstart/ and return (url, lastmod) for every language page."""
    urls = []
    if not os.path.isdir(QUICKSTART_DIR):
        return urls

    for lang in sorted(os.listdir(QUICKSTART_DIR)):
        lang_dir = os.path.join(QUICKSTART_DIR, lang)
        if not os.path.isdir(lang_dir):
            continue
        for name in sorted(os.listdir(lang_dir)):
            if not name.endswith(".md"):
                continue
            full = os.path.join(lang_dir, name)
            page = name[:-3]
            urls.append((f"{SITE_URL}/quickstart/{lang}/{page}", lastmod(full)))

    return urls


def collect_articles():
    """Return one canonical URL per article (lastmod of its primary file)."""
    urls = []
    if not os.path.isdir(ARTICLES_DIR):
        return urls
    for slug in sorted(os.listdir(ARTICLES_DIR)):
        name = primary_file(os.path.join(ARTICLES_DIR, slug))[0]
        if slug.startswith((".", "_")) or not name:
            continue
        urls.append((f"{SITE_URL}/articles/{slug}", lastmod(os.path.join(ARTICLES_DIR, slug, name))))
    return urls


def main():
    urls = [
        (f"{SITE_URL}/", lastmod("index.html")),
        (f"{SITE_URL}/docs.html", lastmod("docs.html")),
        (f"{SITE_URL}/quickstart.html", lastmod("quickstart.html")),
        (f"{SITE_URL}/articles.html", lastmod("articles.html")),
        (f"{SITE_URL}/private.html", lastmod("private.html")),
        (f"{SITE_URL}/offer.html", lastmod("offer.html")),
        (f"{SITE_URL}/privacy.html", lastmod("privacy.html")),
    ]
    for page in ("terms", "consent-pd", "consent-ads", "consent-author", "cookies"):
        urls.append((f"{SITE_URL}/{page}.html", lastmod(f"{page}.html")))
    urls += collect_docs()
    urls += collect_quickstart()
    urls += collect_articles()

    lines = [
        '<?xml version="1.0" encoding="UTF-8"?>',
        '<urlset xmlns="http://www.sitemaps.org/schemas/sitemap/0.9">',
    ]
    for loc, date in urls:
        lines.append("  <url>")
        lines.append(f"    <loc>{loc}</loc>")
        lines.append(f"    <lastmod>{date}</lastmod>")
        lines.append("  </url>")
    lines.append("</urlset>")

    with open(OUT_FILE, "w", encoding="utf-8") as f:
        f.write("\n".join(lines) + "\n")

    print(f"OK  {OUT_FILE}  ({len(urls)} URLs)")


if __name__ == "__main__":
    main()
