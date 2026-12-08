"""Build articles/articles-index.json from articles/<slug>/index[.<lang>].md and update articles.html.

Output:
    {
      "topics":   [ {"path", "titles": {...}, "children": [...], "articles": [slug, ...]} ],
      "tags":     [ {"tag", "count"} ],
      "articles": [ {"slug", "primary", "date", "topic", "tags", "mods": [{"id", "public"}], "cover", "cover_alt",
                     "files": {"<file= copy>": {"bytes", "lines"}},
                     "langs": {"<lang>": {"title", "summary", "markdown"}, ...},
                     "refs": [{"id", "title", ..., "passages": [{"kind", "text"}], "fetched"}]} ]
    }
The primary file (index.md, else the first index.<lang>.md in site language order, see
article_refs.primary_file) carries the full front matter; other languages need title and summary.
Articles are sorted by date (newest first), then slug. The build stops on any problem:
front matter, topic, H1 in the body, missing media, mods, or references that are not verified
(see article_refs.py and articles/README.md).
"""

import datetime
import json
import os
import re
import sys

import article_refs
from build_html import update_html
from docs_locales import TRANSLATION_LANGS

SITE_DIR = os.path.dirname(os.path.abspath(__file__))
REPO_DIR = os.path.dirname(SITE_DIR)
ARTICLES_DIR = os.path.join(SITE_DIR, "articles")
TOPICS_FILE = os.path.join(ARTICLES_DIR, "topics.json")
OUT_FILE = os.path.join(ARTICLES_DIR, "articles-index.json")
MOD_REPO = "https://git.cthangover.ru/cthangover/mod_"

SLUG_RE = re.compile(r"^[a-z0-9-]+$")
TAG_RE = SLUG_RE
TOPIC_RE = re.compile(r"^[a-z0-9-]+(/[a-z0-9-]+){0,2}$")
DATE_RE = re.compile(r"^\d{4}-\d{2}-\d{2}$")
RESERVED_SLUGS = {"topic"}  # #/articles/topic/<path> is the topic route
PRIMARY_REQUIRED = ("title", "summary", "date", "topic", "tags")
TR_REQUIRED = ("title", "summary")
KNOWN_KEYS = {"title", "summary", "date", "topic", "tags", "mods", "cover"}
COVER_EXT_RE = re.compile(r"\.(jpe?g|png|webp|gif)$", re.I)
# first image of the body, in document order: markdown image (alt, file) or <img src>
FIRST_IMG_RE = re.compile(r"""!\[([^\]]*)\]\(\s*<?([^)\s>]+)|<img\b[^>]*\bsrc\s*=\s*["']([^"']+)["']""", re.I)
IMG_MD_RE = re.compile(r"!\[[^\]]*\]\(\s*<?([^)\s>]+)")
SRC_RE = re.compile(r"""\b(?:src|poster)\s*=\s*["']([^"']+)["']""", re.I)
H1_RE = re.compile(r"^ {0,3}#(?:[ \t]|$)")
# code blocks: src=<repo path>, file=<copy next to the article>
SOURCE_LANGS = {"csharp", "cs", "glsl", "gdshader", "json", "gdscript"}
FILE_EXTS = ("plant", "gdshader", "gdshaderinc", "cs", "json", "txt", "gd", "scenario", "tscn", "tres")
FILE_EXT_RE = re.compile(r"\.(" + "|".join(FILE_EXTS) + r")$", re.I)
ELISION_RE = re.compile(r"^\s*(?:(?://|#|--|;)\s*)?(?:\.\.\.|\u2026)\s*$")
NO_WS_RE = re.compile(r"\s+")


def split_list(value):
    return [v.strip() for v in value.split(",") if v.strip()]


def load_topics(problems):
    if not os.path.isfile(TOPICS_FILE):
        problems.append("articles/topics.json is missing")
        return {}
    with open(TOPICS_FILE, encoding="utf-8") as f:
        try:
            topics = json.load(f)
        except json.JSONDecodeError as e:
            problems.append(f"articles/topics.json is not valid JSON: {e}")
            return {}
    if not isinstance(topics, dict):
        problems.append("articles/topics.json must be an object {path: {lang: title}}")
        return {}
    for path, titles in topics.items():
        if not TOPIC_RE.match(path):
            problems.append(f"topics.json: bad topic path {path!r} (1-3 segments of [a-z0-9-])")
        if not isinstance(titles, dict) or not isinstance(titles.get("en"), str) or not titles["en"].strip():
            problems.append(f"topics.json: topic {path!r} needs an 'en' title")
        elif any(not isinstance(v, str) for v in titles.values()):
            problems.append(f"topics.json: topic {path!r}: titles must be strings")
        if "/" in path and path.rsplit("/", 1)[0] not in topics:
            problems.append(f"topics.json: topic {path!r} has no parent entry {path.rsplit('/', 1)[0]!r}")
    return topics


def body_problems(where, body):
    """H1 lines outside code fences are not allowed: the page renders the title itself."""
    out = []
    code_free = article_refs.strip_code(body)
    for n, line in enumerate(code_free.split("\n"), 1):
        if H1_RE.match(line):
            out.append(f"{where}: body line {n} is an H1 ({line.strip()[:60]!r}); "
                       "the title comes from front matter, start sections with '## '")
    return out


def media_problems(where, slug_dir, body):
    out = []
    code_free = article_refs.strip_code(body)
    refs = IMG_MD_RE.findall(code_free) + SRC_RE.findall(code_free)
    for ref in refs:
        if re.match(r"^([a-z][a-z0-9+.-]*:|//|/|#)", ref, re.I):
            continue
        path = ref.split("#", 1)[0].split("?", 1)[0]
        full = os.path.normpath(os.path.join(slug_dir, path))
        if not full.startswith(os.path.normpath(slug_dir) + os.sep):
            out.append(f"{where}: media {ref!r} points outside the article folder")
        elif not os.path.isfile(full):
            out.append(f"{where}: media file {ref!r} does not exist in articles/{os.path.basename(slug_dir)}/")
    return out


def find_cover(where, slug_dir, meta, body, problems):
    """(cover file, alt) for the list card: front-matter 'cover', else the first relative image of the body."""
    cover = meta.get("cover", "")
    if cover:
        path = cover.split("?", 1)[0]
        full = os.path.normpath(os.path.join(slug_dir, path))
        if re.match(r"^([a-z][a-z0-9+.-]*:|//|/|#)", cover, re.I) \
                or not full.startswith(os.path.normpath(slug_dir) + os.sep):
            problems.append(f"{where}: cover {cover!r} must be a file in the article folder")
        elif not COVER_EXT_RE.search(path):
            problems.append(f"{where}: cover {cover!r} must be an image (jpg, jpeg, png, webp, gif), not a video or other file")
        elif not os.path.isfile(full):
            problems.append(f"{where}: cover file {cover!r} does not exist in articles/{os.path.basename(slug_dir)}/")
        return cover, ""
    for m in FIRST_IMG_RE.finditer(article_refs.strip_code(body)):
        src = (m.group(2) or m.group(3)).split("#", 1)[0].split("?", 1)[0]
        if re.match(r"^([a-z][a-z0-9+.-]*:|//|/)", src, re.I) or not COVER_EXT_RE.search(src):
            continue
        return src, (m.group(1) or "").strip() if m.group(2) else ""
    return None, ""


def read_text(path):
    with open(path, encoding="utf-8", errors="replace", newline="") as f:
        return f.read().replace("\r\n", "\n").replace("\r", "\n")


def first_missing_chunk(snippet, source):
    """First chunk of the snippet (split at elision lines) not found, in order, in the source; None if all are."""
    hay = NO_WS_RE.sub("", source)
    chunks, cur = [], []
    for line in snippet.split("\n"):
        if ELISION_RE.match(line):
            chunks.append(cur)
            cur = []
        else:
            cur.append(line)
    chunks.append(cur)
    pos = 0
    for chunk in chunks:
        needle = NO_WS_RE.sub("", "\n".join(chunk))
        if not needle:
            continue
        at = hay.find(needle, pos)
        if at < 0:
            return "\n".join(l for l in chunk if l.strip())
        pos = at + len(needle)
    return None


def code_checks(where, slug_dir, body, offset, problems, warnings, notes, files):
    """src= must exist in the repo; snippets and file= copies should match it (warnings); unattributed code -> notes."""
    for n, (line, info, text) in enumerate(article_refs.iter_fences(body), 1):
        lang, attrs = article_refs.parse_info(info)
        block = f"{where}: code block {n} (line {line + offset})"
        src, copy = attrs.get("src"), attrs.get("file")
        source = None
        if src:
            full = os.path.normpath(os.path.join(REPO_DIR, src))
            if src.startswith("/") or ".." in src.split("/") or not full.startswith(REPO_DIR + os.sep):
                problems.append(f"{block}: src {src!r} must be a path relative to the repository root")
            elif not os.path.isfile(full):
                problems.append(f"{block}: src {src!r} does not exist in the repository")
            else:
                source = read_text(full)
        if copy:
            full = os.path.normpath(os.path.join(slug_dir, copy))
            if "/" in copy or "\\" in copy or not FILE_EXT_RE.search(copy):
                problems.append(f"{block}: file {copy!r} must be a text file next to the article "
                                f"({', '.join(FILE_EXTS)})")
            elif not os.path.isfile(full):
                problems.append(f"{block}: file {copy!r} does not exist in articles/{os.path.basename(slug_dir)}/")
            else:
                if text.strip():
                    problems.append(f"{block}: a block with file= must have an empty body")
                files[copy] = {"bytes": os.path.getsize(full), "lines": read_text(full).rstrip("\n").count("\n") + 1}
                if source is not None and read_text(full) != source:
                    warnings.append(f"{block}: file {copy!r} differs from {src}")
        elif source is not None and text.strip():
            missing = first_missing_chunk(text, source)
            if missing is not None:
                first = missing.split("\n")[0].strip()
                warnings.append(f"{block}: not found in {src}: {first[:100]!r}")
        if not src and lang.lower() in SOURCE_LANGS:
            notes.append(f"{block}: {lang} without src=")


def resolve_mods(where, value, problems):
    mods = []
    for mod_id in split_list(value):
        if os.path.isdir(os.path.join(REPO_DIR, "mods", mod_id)):
            mods.append({"id": mod_id, "public": True})
        elif os.path.isdir(os.path.join(REPO_DIR, "mods_private", mod_id)):
            mods.append({"id": mod_id, "public": False})
        else:
            problems.append(f"{where}: mod {mod_id!r} is in neither mods/ nor mods_private/")
    return mods


def read_article(slug, topics, problems, warnings, notes):
    slug_dir = os.path.join(ARTICLES_DIR, slug)
    primary_name, primary = article_refs.primary_file(slug_dir)
    article = {"slug": slug, "primary": primary, "langs": {}, "files": {}}
    files = sorted(n for n in os.listdir(slug_dir) if n.startswith("index") and n.endswith(".md"))
    for name in files:
        where = f"articles/{slug}/{name}"
        lang = "en" if name == "index.md" else name[len("index."):-len(".md")]
        if lang != "en" and lang not in TRANSLATION_LANGS:
            problems.append(f"{where}: unknown language {lang!r} (use index.<{'|'.join(sorted(TRANSLATION_LANGS))}>.md)")
            continue
        with open(os.path.join(slug_dir, name), encoding="utf-8") as f:
            raw = f.read()
        meta, body, error = article_refs.split_front_matter(raw)
        if error:
            problems.append(f"{where}: {error}")
            continue
        unknown = set(meta) - KNOWN_KEYS
        if unknown:
            problems.append(f"{where}: unknown front-matter keys: {', '.join(sorted(unknown))}")
        for key in PRIMARY_REQUIRED if lang == primary else TR_REQUIRED:
            if not meta.get(key):
                problems.append(f"{where}: front matter needs '{key}'")
        problems += body_problems(where, body)
        problems += media_problems(where, slug_dir, body)
        code_checks(where, slug_dir, body, raw.count("\n") - body.count("\n"), problems, warnings, notes, article["files"])
        article["langs"][lang] = {"title": meta.get("title", ""), "summary": meta.get("summary", ""),
                                  "markdown": body.strip("\n") + "\n"}
        if lang != primary:
            continue

        date = meta.get("date", "")
        if date:
            try:
                if not DATE_RE.match(date):
                    raise ValueError
                datetime.date.fromisoformat(date)
            except ValueError:
                problems.append(f"{where}: date {date!r} is not YYYY-MM-DD")
        article["date"] = date

        topic = meta.get("topic", "")
        if topic and not TOPIC_RE.match(topic):
            problems.append(f"{where}: topic {topic!r} must be 1-3 lowercase segments of [a-z0-9-], e.g. 3d/performance")
        elif topic:
            parts = topic.split("/")
            for i in range(1, len(parts) + 1):
                path = "/".join(parts[:i])
                if path not in topics:
                    problems.append(f"{where}: topic {path!r} is not in articles/topics.json")
        article["topic"] = topic

        tags = split_list(meta.get("tags", ""))
        for tag in tags:
            if not TAG_RE.match(tag):
                problems.append(f"{where}: tag {tag!r} must match [a-z0-9-]+")
        if len(set(tags)) != len(tags):
            problems.append(f"{where}: duplicate tags")
        article["tags"] = tags
        article["mods"] = resolve_mods(where, meta.get("mods", ""), problems)
        article["cover"], article["cover_alt"] = find_cover(where, slug_dir, meta, body, problems)

    if primary not in article["langs"]:
        return None
    try:
        refs = article_refs.load_refs(slug_dir)
    except ValueError:
        refs = []  # reported by check_article
    article["refs"] = [{
        **{k: r[k] for k in ("id", "title", "authors", "year", "publisher", "url") if k in r},
        "passages": [{"kind": p.get("kind"), "text": p.get("text")} for p in r.get("passages") or []
                     if isinstance(p, dict)],
        "fetched": (r.get("verified") or {}).get("fetched", ""),
    } for r in refs if isinstance(r, dict)]
    problems += article_refs.check_article(slug_dir)
    return article


def build_topics(topics, articles):
    """Nested topic tree in topics.json order; topics with no article below them are left out."""
    by_topic = {}
    for a in articles:  # already sorted newest first
        by_topic.setdefault(a["topic"], []).append(a["slug"])
    nodes = {path: {"path": path, "titles": titles, "children": [], "articles": by_topic.get(path, [])}
             for path, titles in topics.items()}
    roots = []
    for path, node in nodes.items():
        parent = path.rsplit("/", 1)[0] if "/" in path else None
        (nodes[parent]["children"] if parent in nodes else roots).append(node)

    def prune(list_):
        kept = []
        for node in list_:
            node["children"] = prune(node["children"])
            if node["articles"] or node["children"]:
                kept.append(node)
        return kept
    return prune(roots)


def main():
    args = sys.argv[1:]
    if set(args) - {"--strict-src"}:
        sys.exit("usage: build-articles-index.py [--strict-src]   (--strict-src: code-source warnings fail the build)")
    strict = "--strict-src" in args
    if not os.path.isdir(ARTICLES_DIR):
        sys.exit(f"Error: {ARTICLES_DIR} not found")
    problems, warnings, notes = [], [], []
    topics = load_topics(problems)
    articles = []
    for name in sorted(os.listdir(ARTICLES_DIR)):
        full = os.path.join(ARTICLES_DIR, name)
        if name.startswith((".", "_")) or not os.path.isdir(full):
            continue
        if not SLUG_RE.match(name) or name in RESERVED_SLUGS:
            problems.append(f"articles/{name}: folder name must match [a-z0-9-]+ and not be "
                            f"{', '.join(sorted(RESERVED_SLUGS))}")
            continue
        if not article_refs.primary_file(full)[0]:
            problems.append(f"articles/{name}: no index.md or index.<lang>.md")
            continue
        article = read_article(name, topics, problems, warnings, notes)
        if article:
            articles.append(article)
    for note in notes:
        print("NOTE  " + note)
    for warning in warnings:
        print("WARNING  " + warning)
    if strict and warnings:
        problems += ["code sources do not match (--strict-src): see the warnings above"]
    if problems:
        sys.exit("build-articles-index.py: the articles are not ready:\n  " + "\n  ".join(problems))

    articles.sort(key=lambda a: a["slug"])
    articles.sort(key=lambda a: a["date"], reverse=True)
    counts = {}
    for a in articles:
        for tag in a["tags"]:
            counts[tag] = counts.get(tag, 0) + 1
    output = {
        "topics": build_topics(topics, articles),
        "tags": [{"tag": t, "count": c} for t, c in sorted(counts.items(), key=lambda kv: (-kv[1], kv[0]))],
        "articles": [{k: a[k] for k in ("slug", "primary", "date", "topic", "tags", "mods", "cover", "cover_alt", "files", "langs", "refs")} for a in articles],
    }
    with open(OUT_FILE, "w", encoding="utf-8", newline="\n") as f:
        json.dump(output, f, ensure_ascii=False)

    file_count = sum(len(a["langs"]) for a in articles)
    total_bytes = sum(len(l["markdown"].encode("utf-8")) for a in articles for l in a["langs"].values())
    refs = sum(len(a["refs"]) for a in articles)
    update_html(os.path.join(SITE_DIR, "articles.html"), {}, scripts=("js/articles.js",))
    print(f"OK  {OUT_FILE}  ({len(articles)} articles, {file_count} files, {total_bytes} bytes, {refs} verified references)")


if __name__ == "__main__":
    main()
