"""Reference gate for technical articles (site/articles/<slug>/refs.json).

A reference may be cited only if its source was actually downloaded and every
passage is found verbatim in the downloaded text. Downloads are cached outside
the published site, in <repo>/gen/article_sources/<slug>/:
    <id>.src        raw bytes
    <id>.txt        extracted text
    <id>.meta.json  url, final url, content type, sha256, bytes, fetch date

Usage:
    python article_refs.py fetch <slug> <id> <url>   download one source, print what was extracted
    python article_refs.py verify <slug> [--refetch] check every passage, write "verified" into refs.json
    python article_refs.py check [<slug>]            offline gate (also used by build-articles-index.py)

Stdlib only; PDF text needs `pdftotext` on PATH or the pypdf package.
"""
import datetime
import hashlib
import html
import html.parser
import json
import os
import re
import shutil
import subprocess
import sys
import tempfile
import unicodedata
import urllib.error
import urllib.request

SITE_DIR = os.path.dirname(os.path.abspath(__file__))
REPO_DIR = os.path.dirname(SITE_DIR)
ARTICLES_DIR = os.path.join(SITE_DIR, "articles")
CACHE_DIR = os.path.join(REPO_DIR, "gen", "article_sources")

USER_AGENT = ("Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 "
              "(KHTML, like Gecko) Chrome/131.0.0.0 Safari/537.36")
TIMEOUT = 30
MAX_BYTES = 50 * 1024 * 1024
MIN_TEXT = 500
MIN_PASSAGE = 40

ID_RE = re.compile(r"^[a-z0-9-]+$")
SLUG_RE = ID_RE
CITE_RE = re.compile(r"\[@([^\]\s]+)\]")
KINDS = ("quote", "agreement")
REF_KEYS = ("id", "title", "authors", "year", "publisher", "url", "passages", "verified")
PASSAGE_KEYS = ("kind", "text", "claim")
VERIFIED_KEYS = ("sha256", "bytes", "fetched", "fingerprint")


class Unavailable(Exception):
    """The source cannot be downloaded or turned into usable text."""


# ---------------------------------------------------------------- markdown helpers

# Site language order (LANGS in js/i18n.js, English first): picks an article's primary file.
PRIMARY_ORDER = ("en", "ru", "es", "zh", "ja", "ko", "vi")


def primary_file(slug_dir):
    """(file name, language) of the article's primary file: index.md, else the first index.<lang>.md
    in PRIMARY_ORDER; (None, None) when the folder has none."""
    for lang in PRIMARY_ORDER:
        name = "index.md" if lang == "en" else f"index.{lang}.md"
        if os.path.isfile(os.path.join(slug_dir, name)):
            return name, lang
    return None, None


def split_front_matter(text):
    """Return (dict of front-matter keys, body, error or None). Keys are lower-case strings."""
    text = text.lstrip("﻿")
    lines = text.split("\n")
    if not lines or lines[0].strip() != "---":
        return {}, text, "no front matter: the file must start with a '---' line"
    meta = {}
    for i in range(1, len(lines)):
        line = lines[i].rstrip("\r")
        if line.strip() == "---":
            return meta, "\n".join(lines[i + 1:]), None
        if not line.strip() or line.lstrip().startswith("#"):
            continue
        key, sep, value = line.partition(":")
        if not sep or not key.strip():
            return meta, "", f"front matter line {i + 1} is not 'key: value': {line!r}"
        meta[key.strip().lower()] = value.strip()
    return meta, "", "front matter is not closed with a '---' line"


FENCE_RE = re.compile(r"^ {0,3}(`{3,}|~{3,})")
# Inline code: a backtick run closes only with a run of the same length.
INLINE_CODE_RE = re.compile(r"(?<!`)(`+)(?!`)(.+?)(?<!`)\1(?!`)", re.S)


def fence_segments(md):
    """Split markdown into text and fenced-code segments, in document order: yields (kind, lines, closed)
    with kind "text" or "fence". Joining all lines with "\n" gives md back. A fence segment holds its
    opening line, the body and the closing line; an unclosed fence runs to the end (closed False)."""
    fence, cur = None, []
    for line in md.split("\n"):
        m = FENCE_RE.match(line)
        if fence is None:
            if m:
                if cur:
                    yield "text", cur, True
                fence, cur = m.group(1), [line]
            else:
                cur.append(line)
            continue
        cur.append(line)
        if m and m.group(1)[0] == fence[0] and len(m.group(1)) >= len(fence) and not line.strip().strip(fence[0]):
            yield "fence", cur, True
            fence, cur = None, []
    if fence is not None:
        yield "fence", cur, False
    elif cur:
        yield "text", cur, True


def fence_opening(line):
    """(indent, fence run, info string) of a fence's opening line."""
    m = FENCE_RE.match(line)
    return line[:len(line) - len(line.lstrip(" "))], m.group(1), line.strip()[len(m.group(1)):].strip()


def iter_fences(md):
    """Yield (line number, info string, body) for every closed fenced code block (backtick or tilde)."""
    n = 1
    for kind, lines, closed in fence_segments(md):
        if kind == "fence" and closed:
            yield n, fence_opening(lines[0])[2], "\n".join(lines[1:-1])
        n += len(lines)


def parse_info(info):
    """Fence info string -> (language, {attribute: value}); same rules as CTRender.parseInfo."""
    parts = info.split()
    attrs = {}
    for part in parts[1:]:
        m = re.match(r"^([a-z]+)=(.+)$", part, re.I)
        if m:
            attrs[m.group(1).lower()] = m.group(2).strip("\"'")
    return (parts[0] if parts else ""), attrs


def strip_code(md):
    """Blank out fenced code blocks and inline code spans (line structure is kept)."""
    out = []
    fence = None
    for line in md.split("\n"):
        m = FENCE_RE.match(line)
        if fence:
            if m and m.group(1)[0] == fence[0] and len(m.group(1)) >= len(fence) \
                    and not line.strip().strip(fence[0]):
                fence = None
            out.append("")
            continue
        if m:
            fence = m.group(1)
            out.append("")
            continue
        out.append(line)
    text = "\n".join(out)
    return INLINE_CODE_RE.sub(lambda m: " " * len(m.group(0)), text)


def citations(md):
    """Cited ids, in order of first appearance, outside code."""
    seen = []
    for m in CITE_RE.finditer(strip_code(md)):
        if m.group(1) not in seen:
            seen.append(m.group(1))
    return seen


# ---------------------------------------------------------------- normalisation

ZERO_WIDTH = dict.fromkeys(map(ord, "­​‌‍⁠﻿"), None)
QUOTES = str.maketrans({
    "‘": "'", "’": "'", "‚": "'", "‛": "'", "′": "'", "´": "'", "`": "'",
    "“": '"', "”": '"', "„": '"', "‟": '"', "″": '"', "«": '"', "»": '"',
})
DASH_RE = re.compile(r"[‐‑‒–—―−﹘﹣－]")
WS_RE = re.compile(r"\s+")


def normalize(text):
    """NFKC, drop soft hyphens/zero-width chars, straight quotes, '-' dashes, single spaces."""
    text = unicodedata.normalize("NFKC", text).translate(ZERO_WIDTH).translate(QUOTES)
    text = DASH_RE.sub("-", text)
    return WS_RE.sub(" ", text).strip()


def longest_prefix(needle, hay):
    """Length of the longest prefix of needle found in hay (prefix presence is monotone)."""
    lo, hi = 0, len(needle)
    while lo < hi:
        mid = (lo + hi + 1) // 2
        if needle[:mid] in hay:
            lo = mid
        else:
            hi = mid - 1
    return lo


# ---------------------------------------------------------------- text extraction

class _TextExtractor(html.parser.HTMLParser):
    SKIP = {"script", "style", "noscript", "template", "svg", "head"}
    BLOCK = {"address", "article", "aside", "blockquote", "br", "dd", "div", "dl", "dt", "figcaption",
             "figure", "footer", "form", "h1", "h2", "h3", "h4", "h5", "h6", "header", "hr", "li",
             "main", "nav", "ol", "p", "pre", "section", "table", "td", "th", "tr", "ul", "title"}

    def __init__(self):
        super().__init__(convert_charrefs=True)
        self.parts = []
        self.skip = 0

    def handle_starttag(self, tag, attrs):
        if tag in self.SKIP:
            self.skip += 1
        elif tag in self.BLOCK:
            self.parts.append("\n")

    def handle_startendtag(self, tag, attrs):
        if tag in self.BLOCK:
            self.parts.append("\n")

    def handle_endtag(self, tag):
        if tag in self.SKIP:
            self.skip = max(0, self.skip - 1)
        elif tag in self.BLOCK:
            self.parts.append("\n")

    def handle_data(self, data):
        if not self.skip:
            self.parts.append(data)


def html_to_text(markup):
    parser = _TextExtractor()
    parser.feed(markup)
    parser.close()
    text = html.unescape("".join(parser.parts))
    lines = [WS_RE.sub(" ", line).strip() for line in text.split("\n")]
    return re.sub(r"\n{3,}", "\n\n", "\n".join(lines)).strip()


def _charset(content_type, raw, is_html):
    m = re.search(r"charset=([\w.:-]+)", content_type or "", re.I)
    if not m and is_html:
        m = re.search(rb"<meta[^>]+charset=[\"']?([\w.:-]+)", raw[:4096], re.I)
        if m:
            return m.group(1).decode("ascii", "replace")
    return m.group(1) if m else "utf-8"


def _decode(raw, charset):
    try:
        return raw.decode(charset, errors="replace")
    except LookupError:
        return raw.decode("utf-8", errors="replace")


def pdf_to_text(raw):
    if shutil.which("pdftotext"):
        with tempfile.TemporaryDirectory() as tmp:
            src = os.path.join(tmp, "source.pdf")
            with open(src, "wb") as f:
                f.write(raw)
            done = subprocess.run(["pdftotext", "-enc", "UTF-8", src, "-"], capture_output=True)
            if done.returncode != 0:
                raise Unavailable("pdftotext failed: " + done.stderr.decode("utf-8", "replace").strip())
            return done.stdout.decode("utf-8", "replace")
    try:
        import io
        import pypdf
    except ImportError:
        raise Unavailable("PDF text extraction is unavailable (install poppler-utils for pdftotext, or pypdf)")
    reader = pypdf.PdfReader(io.BytesIO(raw))
    return "\n".join(page.extract_text() or "" for page in reader.pages)


def extract_text(raw, content_type, url):
    ctype = (content_type or "").split(";")[0].strip().lower()
    head = raw[:1024].lstrip().lower()
    if ctype == "application/pdf" or raw[:5] == b"%PDF-":
        return pdf_to_text(raw)
    is_html = ctype in ("text/html", "application/xhtml+xml") or head.startswith((b"<!doctype html", b"<html"))
    if is_html:
        return html_to_text(_decode(raw, _charset(content_type, raw, True)))
    if ctype.startswith("text/") or ctype in ("application/json", "application/xml", "") \
            or re.search(r"\.(md|txt|rst)$", url, re.I):
        return _decode(raw, _charset(content_type, raw, False))
    raise Unavailable(f"unsupported content type {ctype!r}")


# ---------------------------------------------------------------- cache + download

def _paths(slug, ref_id):
    base = os.path.join(CACHE_DIR, slug, ref_id)
    return base + ".src", base + ".txt", base + ".meta.json"


def load_cached(slug, ref_id):
    """Return (meta, text) of a cached download, or (None, None)."""
    src, txt, meta_path = _paths(slug, ref_id)
    if not (os.path.isfile(txt) and os.path.isfile(meta_path)):
        return None, None
    with open(meta_path, encoding="utf-8") as f:
        meta = json.load(f)
    with open(txt, encoding="utf-8") as f:
        return meta, f.read()


def fetch(slug, ref_id, url):
    """Download url, extract its text and write the cache. Return (meta, text) or raise Unavailable."""
    if not SLUG_RE.match(slug):
        raise Unavailable(f"bad slug {slug!r}: use [a-z0-9-]+")
    if not ID_RE.match(ref_id):
        raise Unavailable(f"bad reference id {ref_id!r}: use [a-z0-9-]+")
    if not re.match(r"^https?://", url):
        raise Unavailable(f"not an http(s) url: {url!r}")
    request = urllib.request.Request(url, headers={
        "User-Agent": USER_AGENT,
        "Accept": "text/html,application/xhtml+xml,application/pdf,text/plain;q=0.9,*/*;q=0.8",
        "Accept-Language": "en-US,en;q=0.9",
    })
    try:
        with urllib.request.urlopen(request, timeout=TIMEOUT) as response:
            status = response.status
            final_url = response.geturl()
            content_type = response.headers.get("Content-Type", "")
            raw = response.read(MAX_BYTES + 1)
    except urllib.error.HTTPError as e:
        raise Unavailable(f"HTTP {e.code} {e.reason}")
    except (urllib.error.URLError, OSError, ValueError) as e:
        raise Unavailable(f"download failed: {getattr(e, 'reason', e)}")
    if status != 200:
        raise Unavailable(f"HTTP {status}")
    if not raw:
        raise Unavailable("empty response body")
    if len(raw) > MAX_BYTES:
        raise Unavailable(f"larger than {MAX_BYTES // (1024 * 1024)} MB")
    text = extract_text(raw, content_type, final_url)
    if len(text.strip()) < MIN_TEXT:
        raise Unavailable(f"only {len(text.strip())} characters of text extracted "
                          "(paywall, JavaScript-only page or captcha?)")
    meta = {
        "url": url,
        "final_url": final_url,
        "content_type": content_type,
        "sha256": hashlib.sha256(raw).hexdigest(),
        "bytes": len(raw),
        "fetched": datetime.date.today().isoformat(),
    }
    src, txt, meta_path = _paths(slug, ref_id)
    os.makedirs(os.path.dirname(src), exist_ok=True)
    with open(src, "wb") as f:
        f.write(raw)
    with open(txt, "w", encoding="utf-8") as f:
        f.write(text)
    with open(meta_path, "w", encoding="utf-8") as f:
        json.dump(meta, f, ensure_ascii=False, indent=2)
    return meta, text


# ---------------------------------------------------------------- refs.json

def refs_path(slug_dir):
    return os.path.join(slug_dir, "refs.json")


def load_refs(slug_dir):
    """Return the list of references ([] when refs.json is absent). Raises ValueError on bad JSON."""
    path = refs_path(slug_dir)
    if not os.path.isfile(path):
        return []
    with open(path, encoding="utf-8") as f:
        try:
            data = json.load(f)
        except json.JSONDecodeError as e:
            raise ValueError(f"refs.json is not valid JSON: {e}")
    if not isinstance(data, dict) or not isinstance(data.get("references"), list):
        raise ValueError('refs.json must be {"references": [...]}')
    return data["references"]


def _ordered(ref):
    out = {k: ref[k] for k in REF_KEYS if k in ref}
    if isinstance(out.get("passages"), list):
        out["passages"] = [
            ({k: p[k] for k in PASSAGE_KEYS if k in p} | {k: v for k, v in p.items() if k not in PASSAGE_KEYS})
            if isinstance(p, dict) else p
            for p in out["passages"]]
    if isinstance(out.get("verified"), dict):
        v = out["verified"]
        out["verified"] = {k: v[k] for k in VERIFIED_KEYS if k in v}
    out.update({k: v for k, v in ref.items() if k not in REF_KEYS})
    return out


def save_refs(slug_dir, refs):
    with open(refs_path(slug_dir), "w", encoding="utf-8", newline="\n") as f:
        json.dump({"references": [_ordered(r) for r in refs]}, f, ensure_ascii=False, indent=2)
        f.write("\n")


def fingerprint(ref, source_sha256):
    canon = {
        "url": ref.get("url"),
        "sha256": source_sha256,
        "passages": [{"kind": p.get("kind"), "text": p.get("text")} for p in ref.get("passages") or []],
    }
    blob = json.dumps(canon, ensure_ascii=False, sort_keys=True, separators=(",", ":"))
    return hashlib.sha256(blob.encode("utf-8")).hexdigest()


def schema_problems(refs):
    """Schema errors of a references list (verification state is not checked here)."""
    problems = []
    seen = set()
    for n, ref in enumerate(refs, 1):
        if not isinstance(ref, dict):
            problems.append(f"reference #{n} is not an object")
            continue
        rid = ref.get("id")
        where = f"reference {rid!r}" if isinstance(rid, str) else f"reference #{n}"
        if not isinstance(rid, str) or not ID_RE.match(rid):
            problems.append(f"{where}: id must match [a-z0-9-]+")
        elif rid in seen:
            problems.append(f"{where}: duplicate id")
        else:
            seen.add(rid)
        for key in ("title", "url"):
            if not isinstance(ref.get(key), str) or not ref[key].strip():
                problems.append(f"{where}: '{key}' is required")
        if isinstance(ref.get("url"), str) and not re.match(r"^https?://", ref["url"]):
            problems.append(f"{where}: url must be http(s)")
        for key in ("authors", "year", "publisher"):
            if key in ref and not isinstance(ref[key], str):
                problems.append(f"{where}: '{key}' must be a string")
        passages = ref.get("passages")
        if not isinstance(passages, list) or not passages:
            problems.append(f"{where}: 'passages' must be a non-empty list")
            continue
        for k, p in enumerate(passages, 1):
            pw = f"{where} passage {k}"
            if not isinstance(p, dict):
                problems.append(f"{pw}: not an object")
                continue
            if p.get("kind") not in KINDS:
                problems.append(f"{pw}: kind must be one of {', '.join(KINDS)}")
            if not isinstance(p.get("text"), str) or not p["text"].strip():
                problems.append(f"{pw}: 'text' is required")
            elif len(normalize(p["text"])) < MIN_PASSAGE:
                problems.append(f"{pw}: passage too short to prove anything "
                                f"(fewer than {MIN_PASSAGE} characters)")
            if not isinstance(p.get("claim"), str) or not p["claim"].strip():
                problems.append(f"{pw}: 'claim' is required")
    return problems


def check_article(slug_dir):
    """Offline gate: list of problems with the article's references and citations (empty = OK)."""
    slug = os.path.basename(os.path.normpath(slug_dir))
    try:
        refs = load_refs(slug_dir)
    except ValueError as e:
        return [f"{slug}: {e}"]
    problems = [f"{slug}/refs.json: {p}" for p in schema_problems(refs)]
    ids = {r.get("id") for r in refs if isinstance(r, dict)}

    for ref in refs:
        if not isinstance(ref, dict) or not isinstance(ref.get("id"), str):
            continue
        verified = ref.get("verified")
        if not isinstance(verified, dict) or not verified.get("fingerprint"):
            problems.append(f"{slug}/refs.json: reference {ref['id']!r} is not verified "
                            f"(run: python article_refs.py verify {slug})")
        elif verified.get("fingerprint") != fingerprint(ref, verified.get("sha256")):
            problems.append(f"{slug}/refs.json: reference {ref['id']!r} changed after verification "
                            f"(url or passages edited; run: python article_refs.py verify {slug})")

    primary, _ = primary_file(slug_dir)
    cited_primary = None
    for name in sorted(os.listdir(slug_dir)):
        if not (name.startswith("index") and name.endswith(".md")):
            continue
        with open(os.path.join(slug_dir, name), encoding="utf-8") as f:
            _, body, _ = split_front_matter(f.read())
        cited = citations(body)
        for cid in cited:
            if cid not in ids:
                problems.append(f"{slug}/{name}: citation [@{cid}] has no entry in refs.json")
        if name == primary:
            cited_primary = set(cited)
    if cited_primary is not None:
        for ref in refs:
            if isinstance(ref, dict) and isinstance(ref.get("id"), str) and ref["id"] not in cited_primary:
                problems.append(f"{slug}/refs.json: reference {ref['id']!r} is never cited in {primary}")
    return problems


# ---------------------------------------------------------------- verify

def verify_article(slug, refetch=False):
    """Check every passage of every reference; rewrite refs.json. Return True if all passed."""
    slug_dir = os.path.join(ARTICLES_DIR, slug)
    refs = load_refs(slug_dir)
    if not refs:
        print(f"{slug}: no references")
        return True
    problems = schema_problems(refs)
    if problems:
        for p in problems:
            print("ERROR " + p)
        return False

    rows = []
    for ref in refs:
        rid, url = ref["id"], ref["url"]
        reasons = []
        meta, text = (None, None) if refetch else load_cached(slug, rid)
        if meta is None or meta.get("url") != url:
            try:
                meta, text = fetch(slug, rid, url)
            except Unavailable as e:
                meta, text = None, None
                reasons.append(f"source unavailable: {e}")
        if meta is not None:
            hay = normalize(text)
            for k, p in enumerate(ref["passages"], 1):
                needle = normalize(p["text"])
                if needle in hay:
                    continue
                n = longest_prefix(needle, hay)
                reason = f"passage {k} not found"
                if n:
                    at = hay.find(needle[:n])
                    reason += (f"; matched up to {needle[:n][-40:]!r}, passage continues "
                               f"{needle[n:n + 40]!r}, source has {hay[at + n:at + n + 40]!r}")
                else:
                    reason += f"; even its start {needle[:30]!r} does not occur"
                reasons.append(reason)
        if reasons:
            ref.pop("verified", None)
        else:
            ref["verified"] = {
                "sha256": meta["sha256"],
                "bytes": meta["bytes"],
                "fetched": meta["fetched"],
                "fingerprint": fingerprint(ref, meta["sha256"]),
            }
        rows.append((rid, reasons))
    save_refs(slug_dir, refs)

    width = max(len(r[0]) for r in rows)
    for rid, reasons in rows:
        print(f"{'OK  ' if not reasons else 'FAIL'}  {rid.ljust(width)}  " + ("; ".join(reasons) or "all passages found"))
    failed = sum(1 for _, r in rows if r)
    print(f"{slug}: {len(rows) - failed} verified, {failed} failed")
    return not failed


# ---------------------------------------------------------------- CLI

def _article_slugs():
    if not os.path.isdir(ARTICLES_DIR):
        return []
    return sorted(n for n in os.listdir(ARTICLES_DIR)
                  if primary_file(os.path.join(ARTICLES_DIR, n))[0] and not n.startswith((".", "_")))


def main(argv):
    if len(argv) >= 1 and argv[0] == "fetch" and len(argv) == 4:
        _, slug, ref_id, url = argv
        try:
            meta, text = fetch(slug, ref_id, url)
        except Unavailable as e:
            print(f"UNAVAILABLE: {e} — this source must not be cited")
            return 1
        print(_paths(slug, ref_id)[1])
        print(f"sha256 {meta['sha256']}  {meta['bytes']} bytes  {len(text)} characters  ({meta['content_type']})")
        return 0
    if len(argv) >= 2 and argv[0] == "verify" and set(argv[2:]) <= {"--refetch"}:
        slug = argv[1]
        if not primary_file(os.path.join(ARTICLES_DIR, slug))[0]:
            print(f"no article {slug!r} in {ARTICLES_DIR}")
            return 1
        try:
            return 0 if verify_article(slug, refetch="--refetch" in argv[2:]) else 1
        except ValueError as e:
            print(f"ERROR {slug}: {e}")
            return 1
    if len(argv) in (1, 2) and argv[0] == "check":
        slugs = argv[1:] or _article_slugs()
        problems = []
        for slug in slugs:
            slug_dir = os.path.join(ARTICLES_DIR, slug)
            if not os.path.isdir(slug_dir):
                problems.append(f"no article {slug!r}")
                continue
            problems += check_article(slug_dir)
        for p in problems:
            print("ERROR " + p)
        print(f"{'FAIL' if problems else 'OK'}  {len(slugs)} article(s) checked, {len(problems)} problem(s)")
        return 1 if problems else 0
    print(__doc__.strip())
    return 2


if __name__ == "__main__":
    sys.exit(main(sys.argv[1:]))
