#!/usr/bin/env bash
# Builds the GitHub Pages copy of the site: site/ -> site_github/.
#
# One source of truth: edit site/ (the RU site, served by nginx at the domain root)
# and re-run this script; site_github/ is generated output and must not be edited.
#
#   build_site.sh                    build and publish; GitHub defaults: url https://cthangover.github.io/,
#                                    repo https://github.com/cthangover
#   build_site.sh --url=<url>        another public address (e.g. a custom domain)
#   build_site.sh --repo=<url>       repository base for source links (default https://github.com/cthangover)
#   build_site.sh --out=<dir>        output folder (default site_github)
#   build_site.sh --no-push          build only, do not commit/push to cthangover.github.io
#   build_site.sh --push-url=<url>   repository to push to (default https://github.com/cthangover/cthangover.github.io.git)
#
# What changes for GitHub Pages (nginx serves site/ at the domain root):
# - root-absolute paths (/css/..., /js/..., fetch("/data/mods.json"), "/img/shots/") become relative, so the
#   site also works under <user>.github.io[/<repo>];
# - .nojekyll: without it Jekyll turns docs/**/*.md into html and parses {{ }} / {% %} in them;
# - 404.html: nginx answers old /docs/<slug> and /quickstart/<lang>/<page> addresses with index.html, whose
#   script redirects to docs.html#/docs/... ; Pages has no such fallback, its 404 page does that instead;
# - sitemap.xml keeps only real files (the /docs/... routes would be 404 on Pages);
# - canonical/og/robots point at --url, repository links at --repo (the GitHub copy must not send visitors
#   to git.cthangover.ru: the RU infrastructure is not reachable from outside the RF segment);
# - build scripts, local server, bat/ps1 and __pycache__ are left out.
set -Eeuo pipefail
trap 'echo "site: failed at line $LINENO (exit $?)" >&2' ERR

HERE="$(cd "$(dirname "$0")" && pwd)"
OUT="$HERE/site_github"
URL="https://cthangover.github.io/"
REPO="https://github.com/cthangover"
PUSH=1
PUSH_URL="https://github.com/cthangover/cthangover.github.io.git"

while [ "$#" -gt 0 ]; do
  case "$1" in
    --url=*) URL=$(printf '%s' "$1" | cut -d= -f2-) ;;
    --repo=*) REPO=$(printf '%s' "$1" | cut -d= -f2-) ;;
    --out=*) OUT=$(printf '%s' "$1" | cut -d= -f2-) ;;
    --push-url=*) PUSH_URL=$(printf '%s' "$1" | cut -d= -f2-) ;;
    --push) PUSH=1 ;;
    --no-push) PUSH=0 ;;
    *) sed -n '2,18p' "$0"; exit 2 ;;
  esac
  shift
done
URL=$(printf '%s' "$URL" | sed 's#/*$#/#')
case "$OUT" in
  /*) ;;
  *) OUT="$HERE/$OUT" ;;
esac
OUT=$(realpath -m -- "$OUT")
case "$HERE/" in
  "$OUT/"*) echo "site: output must not contain the project: $OUT" >&2; exit 2 ;;
esac
case "$OUT/" in
  "$HERE/site/"*) echo "site: output must not overwrite site sources: $OUT" >&2; exit 2 ;;
esac
TARGET="$OUT"
mkdir -p "$(dirname "$TARGET")"
STAGING=$(mktemp -d "$(dirname "$TARGET")/.site-build.XXXXXX")
trap 'rm -rf -- "$STAGING"' EXIT
OUT="$STAGING"

# Refresh the source indices and their static HTML statistics before copying the site.
echo "site: refreshing source indices"
"${PYTHON:-python3}" "$HERE/site/build-docs-index.py"
"${PYTHON:-python3}" "$HERE/site/build-quickstart-index.py"
"${PYTHON:-python3}" "$HERE/site/build-mods-catalog.py"
"${PYTHON:-python3}" "$HERE/site/build-articles-index.py"
"${PYTHON:-python3}" "$HERE/site/build-socials.py"

# Everything is generated except the site sources that are not web content.
echo "site: preparing GitHub Pages files"
(cd "$HERE/site" && find . -type f \
  ! -path './юрист/*' ! -iname '*.docx' \
  ! -name '*.py' ! -name '*.pyc' ! -name '*.bat' ! -name '*.ps1' \
  ! -name '.gdignore' ! -name '.gitkeep' ! -name 'git.sitemap.xml' \
  ! -path '*/__pycache__/*' -print0) |
  (cd "$HERE/site" && xargs -0 cp --parents -t "$OUT")

# Root-absolute -> relative. HTML attributes: "/" -> "./", "/x" -> "x" (protocol-relative "//" untouched).
for f in "$OUT"/*.html; do
  sed -i -E 's#(href|src)="/"#\1="./"#g; s#(href|src)="/([^/"])#\1="\2#g' "$f"
done
# JS string literals that start with a site folder or page ("/docs.html#...", "/img/shots/", "/data/mods.json").
for f in "$OUT"/js/*.js; do
  sed -i -E 's#(["'"'"'])/(docs|quickstart|articles|img|data|css|js|examples)([/.])#\1\2\3#g' "$f"
done

# Public address: canonical/og links of the pages and docs.js, robots.txt.
if [ "$URL" != "https://cthangover.ru/" ]; then
  sed -i "s#https://cthangover.ru/#$URL#g" "$OUT"/*.html "$OUT"/js/*.js "$OUT"/robots.txt
fi

# Repository links: never point a GitHub Pages visitor at the Gitea server.
if [ -n "$REPO" ]; then
  # article folders are skipped: their file= copies of sources must stay verbatim
  find "$OUT" -type f \( -name "*.html" -o -name "*.js" -o -name "*.json" -o -name "*.xml" -o -name "*.txt" -o -name "*.md" \) \
    ! -path "$OUT/articles/*/*" -print0 |
    while IFS= read -r -d "" f; do
      sed -i -e "s|https://git.cthangover.ru/cthangover/cthangover/src/branch/master/site/docs|https://github.com/cthangover/cthangover/tree/master/site/docs|g" -e "s|https://git.cthangover.ru/cthangover/cthangover/src/branch/master/site/articles|https://github.com/cthangover/cthangover/tree/master/site/articles|g" -e "s|https://git.cthangover.ru/cthangover/cthangover/src/branch/master/LICENSE|https://github.com/cthangover/cthangover/blob/master/LICENSE|g" -e "s|https://git.cthangover.ru/cthangover/mod_live2d/raw/branch/master/|https://raw.githubusercontent.com/cthangover/mod_live2d/master/|g" -e "s|https://git.cthangover.ru/cthangover|$REPO|g" "$f"
    done
fi

# Sitemap: the real pages only.
{
  echo '<?xml version="1.0" encoding="UTF-8"?>'
  echo '<urlset xmlns="http://www.sitemaps.org/schemas/sitemap/0.9">'
  for p in "" docs.html quickstart.html articles.html; do
    echo "  <url><loc>$URL$p</loc></url>"
  done
  echo '</urlset>'
} > "$OUT/sitemap.xml"

# 404 page: old path addresses -> hash routes (the base is whatever precedes /docs or /quickstart, so it works
# under /<repo>/ too); anything else gets a link home.
cat > "$OUT/404.html" <<'EOF'
<!doctype html>
<html lang="en">
<head>
<meta charset="utf-8">
<meta name="viewport" content="width=device-width, initial-scale=1">
<meta name="robots" content="noindex">
<title>cthangover - page not found</title>
<script>
(function () {
  var p = location.pathname;
  var m = p.match(/^(.*?)\/(docs|quickstart|articles)(?:\/(.*?))?\/?$/i);
  if (!m) return;
  var base = m[1] + "/";
  var kind = m[2].toLowerCase();
  location.replace(kind === "docs"
    ? base + "docs.html#/docs/" + (m[3] || "index")
    : kind === "articles"
    ? base + "articles.html" + location.search + (m[3] ? "#/articles/" + m[3] : "")
    : base + "quickstart.html" + (m[3] ? "#/quickstart/" + m[3] : ""));
})();
</script>
<style>
  body { margin: 0; min-height: 100vh; display: grid; place-items: center; background: #0e0f15; color: #e8e5de;
         font: 16px/1.5 system-ui, sans-serif; }
  a { color: #d9a441; }
</style>
</head>
<body>
<main><h1>404</h1><p>Page not found. <a id="home" href="./">Go to the home page</a></p></main>
<script>
  /* on <user>.github.io/<repo>/ the home page is /<repo>/ */
  if (/\.github\.io$/i.test(location.hostname)) {
    var seg = location.pathname.split("/")[1];
    if (seg && !/\./.test(seg)) document.getElementById("home").href = "/" + seg + "/";
  }
</script>
</body>
</html>
EOF

touch "$OUT/.nojekyll"

cat > "$OUT/README.md" <<'EOF'
# cthangover site - GitHub Pages build

Generated from the site/ folder by build_site.sh; do not edit the files here, edit site/ and rebuild.

Publish: push the contents of this folder as the root of the repository (or of a gh-pages branch), then
Settings -> Pages -> Deploy from a branch -> / (root).
EOF

# Do not remove the destination directory: Windows can keep it open and deny its removal
# after rm -rf has already emptied it. Prepare everything first, copy new files before
# removing obsolete ones, and retain the directory itself for local servers and Explorer.
for required in index.html docs.html quickstart.html articles.html css/style.css js/main.js js/i18n.js \
  data/mods.json docs/docs-index.json quickstart/quickstart-index.json articles/articles-index.json 404.html; do
  test -s "$OUT/$required"
done
echo "site: updating $TARGET"
mkdir -p "$TARGET"
cp -R "$OUT/." "$TARGET/"
while IFS= read -r -d '' entry; do
  relative=${entry#"$TARGET/"}
  if [ ! -e "$OUT/$relative" ]; then
    rm -rf -- "$entry"
  fi
done < <(find "$TARGET" -depth -mindepth 1 -print0)
OUT="$TARGET"

if [ "$PUSH" -eq 1 ]; then
  TMP=$(mktemp -d)
  git clone --quiet "$PUSH_URL" "$TMP/repo"
  find "$TMP/repo" -mindepth 1 -maxdepth 1 ! -name .git -exec rm -rf {} +
  (cd "$OUT" && tar -cf - .) | (cd "$TMP/repo" && tar -xf -)
  # Windows files come from /mnt/c with 777 permissions; normalize so commits do not churn modes.
  find "$TMP/repo" -type f -exec chmod 644 {} +
  (
    cd "$TMP/repo"
    git add -A
    if git diff --cached --quiet; then
      echo "site: no changes to publish"
    else
      git -c user.name=iisaev -c user.email=vpcoder@ya.ru commit -m "Site: publish GitHub Pages build"
      git push origin HEAD
      echo "site: published"
    fi
  )
  rm -rf "$TMP"
fi

echo "built $OUT ($(find "$OUT" -type f | wc -l) files, url $URL, repo $REPO)"
