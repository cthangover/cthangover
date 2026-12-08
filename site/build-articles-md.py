"""Bake every article into self-contained Markdown files for agents and write llms.txt.

Input: articles/<slug>/index.md (English) and articles/<slug>/index.<lang>.md, refs.json and the file= copies
next to them (format: articles/README.md). Run after build-articles-index.py, which validates the articles.

Output, one file per language file of an article (public URL = page URL + ".md" / ".<lang>.md"):
    articles/<slug>.md          from index.md
    articles/<slug>.<lang>.md   from index.<lang>.md
    llms.txt                    site summary and every article with links to its .md files

A baked file holds the title, the summary, a meta list (date, topic, tags, mods, page URL, other languages),
the body and the reference list. In the body:
    [@ref-id]                   -> [n], numbered in order of first citation, as on the page
    relative links and media    -> https://cthangover.ru/articles/<slug>/...
    ```lang src=<path>          -> ```lang with the path on the line above
    ```lang file=<copy> ...     -> the copy inlined (at most 64 KB) with its download URL above
Code inside fences and inline code spans is left as it is. Files are written only when their bytes change;
top-level articles/*.md files that no article produces are removed (articles/README.md is kept).
"""

import json
import os
import posixpath
import re
import sys
import urllib.parse

import article_refs
from docs_locales import TRANSLATION_LANGS

SITE_DIR = os.path.dirname(os.path.abspath(__file__))
REPO_DIR = os.path.dirname(SITE_DIR)
ARTICLES_DIR = os.path.join(SITE_DIR, "articles")
TOPICS_FILE = os.path.join(ARTICLES_DIR, "topics.json")
LLMS_FILE = os.path.join(SITE_DIR, "llms.txt")
KEEP_FILES = {"README.md"}
SITE_URL = "https://cthangover.ru"
MOD_REPO = "https://git.cthangover.ru/cthangover/mod_"
INLINE_LIMIT = 64 * 1024

SLUG_RE = re.compile(r"^[a-z0-9-]+$")
ABSOLUTE_RE = re.compile(r"^([a-z][a-z0-9+.-]*:|//|#)", re.I)
# inline link or image destination: ](url "title") or ](<url>)
MD_DEST_RE = re.compile(r"(\]\(\s*)(<[^>\n]*>|[^)\s]+)")
# reference definition: [label]: url
REF_DEF_RE = re.compile(r"^( {0,3}\[[^\]\n]+\]:[ \t]*)(<[^>\n]*>|\S+)", re.M)
HTML_TAG_RE = re.compile(r"<[a-z][a-z0-9-]*\b[^<>]*>", re.I)
HTML_URL_ATTR_RE = re.compile(r"""(\b(?:src|poster|href)\s*=\s*)(["'])([^"']*)\2""", re.I)
BACKTICKS_RE = re.compile(r"`+")

LANG_NAMES = {"en": "English", "ru": "Русский", "es": "Español", "zh": "中文", "ja": "日本語", "ko": "한국어",
              "vi": "Tiếng Việt"}
# page strings from js/i18n.js where the page has them (art_*); the rest follow them
LABELS = {
    "en": {"date": "Date", "topic": "Topic", "tags": "Tags", "mods": "Sources in the project", "page": "Page",
           "langs": "Other languages", "refs": "References", "private": "private", "download": "download",
           "lines": "{n} lines", "accessed": "accessed", "quote": "Quoted", "agreement": "Supports our conclusion"},
    "ru": {"date": "Дата", "topic": "Тема", "tags": "Теги", "mods": "Исходники в проекте", "page": "Страница",
           "langs": "Другие языки", "refs": "Источники", "private": "приватный", "download": "скачать",
           "lines": "строк: {n}", "accessed": "дата обращения", "quote": "Цитата",
           "agreement": "Подтверждает наш вывод"},
    "es": {"date": "Fecha", "topic": "Tema", "tags": "Etiquetas", "mods": "Código en el proyecto", "page": "Página",
           "langs": "Otros idiomas", "refs": "Referencias", "private": "privado", "download": "descargar",
           "lines": "{n} líneas", "accessed": "consultado el", "quote": "Cita",
           "agreement": "Respalda nuestra conclusión"},
    "zh": {"date": "日期", "topic": "主题", "tags": "标签", "mods": "项目中的源代码", "page": "页面",
           "langs": "其他语言", "refs": "参考文献", "private": "私有", "download": "下载", "lines": "{n} 行",
           "accessed": "访问日期", "quote": "引用", "agreement": "支持我们的结论"},
    "ja": {"date": "日付", "topic": "トピック", "tags": "タグ", "mods": "プロジェクト内のソース", "page": "ページ",
           "langs": "他の言語", "refs": "参考文献", "private": "非公開", "download": "ダウンロード", "lines": "{n} 行",
           "accessed": "閲覧日", "quote": "引用", "agreement": "結論を裏付ける"},
    "ko": {"date": "날짜", "topic": "주제", "tags": "태그", "mods": "프로젝트의 소스", "page": "페이지",
           "langs": "다른 언어", "refs": "참고 문헌", "private": "비공개", "download": "다운로드", "lines": "{n}줄",
           "accessed": "접속일", "quote": "인용", "agreement": "결론을 뒷받침함"},
    "vi": {"date": "Ngày", "topic": "Chủ đề", "tags": "Thẻ", "mods": "Mã nguồn trong dự án", "page": "Trang",
           "langs": "Ngôn ngữ khác", "refs": "Tài liệu tham khảo", "private": "riêng tư", "download": "tải xuống",
           "lines": "{n} dòng", "accessed": "truy cập ngày", "quote": "Trích dẫn",
           "agreement": "Ủng hộ kết luận của chúng tôi"},
}

LLMS_HEAD = """# cthangover

> cthangover is a game platform on Godot 4.6 .NET: a C# kernel discovers mods, compiles them with Roslyn at
> launch and runs the selected game collection. The site holds its documentation and technical articles.

Each technical article is published as plain Markdown, one file per language, with absolute links to its media
and a numbered reference list. The pages under https://cthangover.ru/articles/ show the same articles in a
browser.
"""


def baked_name(slug, lang):
    return f"{slug}.md" if lang == "en" else f"{slug}.{lang}.md"


def baked_url(slug, lang):
    return f"{SITE_URL}/articles/{baked_name(slug, lang)}"


def read_text(path):
    with open(path, encoding="utf-8", errors="replace", newline="") as f:
        return f.read().replace("\r\n", "\n").replace("\r", "\n")


def load_topics():
    if not os.path.isfile(TOPICS_FILE):
        return {}
    with open(TOPICS_FILE, encoding="utf-8") as f:
        topics = json.load(f)
    return topics if isinstance(topics, dict) else {}


def topic_text(topics, path, lang):
    """'3D / Nature and vegetation' in the article's language (English where a title is missing)."""
    parts = path.split("/")
    titles = []
    for i in range(1, len(parts) + 1):
        entry = topics.get("/".join(parts[:i])) or {}
        titles.append(entry.get(lang) or entry.get("en") or parts[i - 1])
    return " / ".join(titles)


def size_text(n):
    return f"{n} B" if n < 1024 else f"{n / 1024:.1f} KB"


def link_text(s):
    return s.replace("\\", "\\\\").replace("[", "\\[").replace("]", "\\]")


def code_span(s):
    run = max((len(m) for m in BACKTICKS_RE.findall(s)), default=0)
    fence = "`" * (run + 1)
    pad = " " if s.startswith("`") or s.endswith("`") else ""
    return f"{fence}{pad}{s}{pad}{fence}"


class Baker:
    """Bakes the language files of one article; counts what it rewrote."""

    def __init__(self, slug, slug_dir, problems):
        self.slug = slug
        self.slug_dir = slug_dir
        self.problems = problems
        self.urls = 0

    # ------------------------------------------------------------ urls
    def absolute(self, url, where):
        if not url or ABSOLUTE_RE.match(url):
            return url
        if url.startswith("/"):
            self.urls += 1
            return SITE_URL + url
        cut = min([i for i in (url.find("?"), url.find("#")) if i >= 0], default=len(url))
        path, rest = url[:cut], url[cut:]
        full = posixpath.normpath(posixpath.join("articles", self.slug, path))
        if full == ".." or full.startswith("../"):
            self.problems.append(f"{where}: link {url!r} points above the site root")
            return url
        self.urls += 1
        return f"{SITE_URL}/{full}{'/' if path.endswith('/') else ''}{rest}"

    def dest(self, match, where):
        value = match.group(2)
        if value.startswith("<"):
            return match.group(1) + "<" + self.absolute(value[1:-1], where) + ">"
        return match.group(1) + self.absolute(value, where)

    def html_tag(self, match, where):
        return HTML_URL_ATTR_RE.sub(
            lambda m: m.group(1) + m.group(2) + self.absolute(m.group(3), where) + m.group(2), match.group(0))

    # ------------------------------------------------------------ prose
    def prose(self, text, numbers, where):
        """Citations and urls of text outside fences; inline code spans stay untouched."""
        spans = []

        def hide(m):
            spans.append(m.group(0))
            return f"\x00{len(spans) - 1}\x00"

        text = article_refs.INLINE_CODE_RE.sub(hide, text)

        def cite(m):
            if m.group(1) not in numbers:
                self.problems.append(f"{where}: citation [@{m.group(1)}] has no entry in refs.json")
                return m.group(0)
            return f"[{numbers[m.group(1)]}]"

        text = article_refs.CITE_RE.sub(cite, text)
        text = MD_DEST_RE.sub(lambda m: self.dest(m, where), text)
        text = REF_DEF_RE.sub(lambda m: self.dest(m, where), text)
        text = HTML_TAG_RE.sub(lambda m: self.html_tag(m, where), text)
        return re.sub(r"\x00(\d+)\x00", lambda m: spans[int(m.group(1))], text)

    # ------------------------------------------------------------ code
    def src_caption(self, src, labels):
        m = re.match(r"^mods/([^/]+)/(.+)$", src)
        if m:
            url = f"{MOD_REPO}{m.group(1)}/src/branch/master/{urllib.parse.quote(m.group(2))}"
            return f"[{code_span(src)}]({url})"
        if src.startswith("mods_private/"):
            return f"{code_span(src)} ({labels['private']})"
        return code_span(src)

    def fence(self, lines, closed, labels, where):
        indent, run, info = article_refs.fence_opening(lines[0])
        lang, attrs = article_refs.parse_info(info)
        if not closed:
            self.problems.append(f"{where}: code fence {lines[0].strip()!r} is never closed")
        if lang.lower() == "mermaid":
            return lines
        src, copy = attrs.get("src"), attrs.get("file")
        if not copy:
            out = [indent + self.src_caption(src, labels)] if src else []
            return out + [indent + run + lang] + lines[1:]
        full = os.path.join(self.slug_dir, copy)
        if "/" in copy or "\\" in copy or not os.path.isfile(full):
            self.problems.append(f"{where}: file {copy!r} does not exist in articles/{self.slug}/")
            return lines
        if any(l.strip() for l in lines[1:-1]):
            self.problems.append(f"{where}: a block with file={copy} must have an empty body")
        content = read_text(full).rstrip("\n")
        size = os.path.getsize(full)
        url = f"{SITE_URL}/articles/{self.slug}/{urllib.parse.quote(copy)}"
        self.urls += 1
        caption = (self.src_caption(src, labels) if src else code_span(copy)) + \
            f" · {labels['lines'].format(n=content.count(chr(10)) + 1)} · {size_text(size)}" + \
            f" · {labels['download']}: {url}"
        if size > INLINE_LIMIT:
            return [indent + caption]
        longest = max((len(m) for m in BACKTICKS_RE.findall(content)), default=0)
        ticks = "`" * max(3, longest + 1)
        return [indent + caption, indent + ticks + lang] + content.split("\n") + [indent + ticks]

    # ------------------------------------------------------------ article
    def body(self, md, numbers, labels, where):
        out = []
        for kind, lines, closed in article_refs.fence_segments(md):
            if kind == "text":
                out.append(self.prose("\n".join(lines), numbers, where))
            else:
                out.append("\n".join(self.fence(lines, closed, labels, where)))
        return "\n".join(out)


def refs_section(order, refs, labels):
    lines = [f"## {labels['refs']}", ""]
    for n, rid in enumerate(order, 1):
        r = refs[rid]
        head = []
        if r.get("authors"):
            head.append(r["authors"])
        head.append(f"[{link_text(r['title'])}]({r['url']})")
        pub = ", ".join(v for v in (r.get("publisher"), r.get("year")) if v)
        if pub:
            head.append(pub)
        fetched = (r.get("verified") or {}).get("fetched")
        if fetched:
            head.append(f"{labels['accessed']} {fetched}")
        lines.append(f"{n}. " + ". ".join(head) + ".")
        for p in r.get("passages") or []:
            if isinstance(p, dict) and p.get("text"):
                kind = labels["agreement" if p.get("kind") == "agreement" else "quote"]
                lines.append(f"   - {kind}: “{p['text']}”")
    return "\n".join(lines)


def bake_article(slug, topics, problems):
    """Return (sort key, {file name: text}, llms entry, rewritten url count) of one article."""
    slug_dir = os.path.join(ARTICLES_DIR, slug)
    primary_name, primary = article_refs.primary_file(slug_dir)
    langs = {}
    for lang in article_refs.PRIMARY_ORDER:
        name = "index.md" if lang == "en" else f"index.{lang}.md"
        path = os.path.join(slug_dir, name)
        if not os.path.isfile(path):
            continue
        meta, body, error = article_refs.split_front_matter(read_text(path))
        if error:
            problems.append(f"articles/{slug}/{name}: {error}")
            continue
        langs[lang] = (name, meta, body.strip("\n") + "\n")
    for name in sorted(os.listdir(slug_dir)):
        if name.startswith("index.") and name.endswith(".md") and name != "index.md" \
                and name[len("index."):-len(".md")] not in TRANSLATION_LANGS:
            problems.append(f"articles/{slug}/{name}: unknown language")
    if primary not in langs:
        return None
    try:
        refs = {r["id"]: r for r in article_refs.load_refs(slug_dir) if isinstance(r, dict) and "id" in r}
    except ValueError as e:
        problems.append(f"articles/{slug}: {e}")
        return None

    pmeta = langs[primary][1]
    date, topic = pmeta.get("date", ""), pmeta.get("topic", "")
    tags = [t.strip() for t in pmeta.get("tags", "").split(",") if t.strip()]
    mods = [m.strip() for m in pmeta.get("mods", "").split(",") if m.strip()]
    baker = Baker(slug, slug_dir, problems)
    files = {}
    for lang, (name, meta, body) in langs.items():
        where = f"articles/{slug}/{name}"
        labels = LABELS[lang]
        order = article_refs.citations(body)
        numbers = {rid: n for n, rid in enumerate(order, 1) if rid in refs}
        mod_items = []
        for mod in mods:
            if os.path.isdir(os.path.join(REPO_DIR, "mods", mod)):
                mod_items.append(f"[{mod}]({MOD_REPO}{mod})")
            else:
                mod_items.append(f"{mod} ({labels['private']})")
        others = [f"[{LANG_NAMES[o]}]({baked_url(slug, o)})" for o in langs if o != lang]
        meta_lines = [f"- {labels['date']}: {date}"]
        if topic:
            meta_lines.append(f"- {labels['topic']}: {topic_text(topics, topic, lang)}")
        if tags:
            meta_lines.append(f"- {labels['tags']}: {', '.join(tags)}")
        if mod_items:
            meta_lines.append(f"- {labels['mods']}: {', '.join(mod_items)}")
        meta_lines.append(f"- {labels['page']}: {SITE_URL}/articles/{slug}")
        if others:
            meta_lines.append(f"- {labels['langs']}: {', '.join(others)}")
        parts = [f"# {meta.get('title', '')}", meta.get("summary", ""), "\n".join(meta_lines),
                 baker.body(body, numbers, labels, where).strip("\n")]
        if numbers:
            parts.append(refs_section([rid for rid in order if rid in refs], refs, labels))
        files[baked_name(slug, lang)] = "\n\n".join(parts) + "\n"

    head = langs["en"] if "en" in langs else langs[primary]
    first = "en" if "en" in langs else primary
    others = ", ".join(f"[{o}]({baked_url(slug, o)})" for o in langs if o != first)
    entry = f"- [{link_text(head[1].get('title', ''))}]({baked_url(slug, first)}): {head[1].get('summary', '')}"
    if others:
        entry += f" Other languages: {others}."
    return (date, slug), files, entry, baker.urls


def write_if_changed(path, text):
    data = text.encode("utf-8")
    if os.path.isfile(path):
        with open(path, "rb") as f:
            if f.read() == data:
                return False
    with open(path, "wb") as f:
        f.write(data)
    return True


def main():
    if sys.argv[1:]:
        sys.exit("usage: build-articles-md.py")
    if not os.path.isdir(ARTICLES_DIR):
        sys.exit(f"Error: {ARTICLES_DIR} not found")
    problems = []
    topics = load_topics()
    baked, urls = [], 0
    for name in sorted(os.listdir(ARTICLES_DIR)):
        full = os.path.join(ARTICLES_DIR, name)
        if name.startswith((".", "_")) or not os.path.isdir(full):
            continue
        if name.lower() == "readme" or not SLUG_RE.match(name):
            problems.append(f"articles/{name}: folder name must match [a-z0-9-]+ and not be README "
                            "(articles/README.md is the format spec)")
            continue
        if not article_refs.primary_file(full)[0]:
            continue
        result = bake_article(name, topics, problems)
        if result:
            baked.append(result)
            urls += result[3]
    if problems:
        sys.exit("build-articles-md.py: the articles cannot be baked:\n  " + "\n  ".join(problems))

    baked.sort(key=lambda b: b[0][1])
    baked.sort(key=lambda b: b[0][0], reverse=True)
    produced = {}
    for _, files, _, _ in baked:
        produced.update(files)
    written = sum(write_if_changed(os.path.join(ARTICLES_DIR, n), t) for n, t in sorted(produced.items()))
    removed = 0
    for name in sorted(os.listdir(ARTICLES_DIR)):
        full = os.path.join(ARTICLES_DIR, name)
        if name.endswith(".md") and name not in KEEP_FILES and name not in produced and os.path.isfile(full):
            os.remove(full)
            removed += 1

    llms = LLMS_HEAD + "\n## Articles\n\n" + "".join(b[2] + "\n" for b in baked)
    llms_written = write_if_changed(LLMS_FILE, llms)
    print(f"OK  {ARTICLES_DIR}  ({len(baked)} articles, {len(produced)} Markdown files, {urls} absolute URLs, "
          f"{written} written, {removed} removed; llms.txt {'written' if llms_written else 'unchanged'})")


if __name__ == "__main__":
    main()
