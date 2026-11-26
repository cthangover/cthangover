"""Build docs-index.json from all .md files in docs/ and update the HTML footer count.

Output:
    {
      "_tree": [ ... ],    // nested tree mirroring filesystem
      "_<lang>": { ... },  // optional translated titles and Markdown by canonical slug
      "slug": "...",       // flat slug -> content map
      ...
    }
"""

import json
import os
import sys

from build_html import update_html
from docs_locales import split_doc_name

SITE_DIR = os.path.dirname(os.path.abspath(__file__))
DOCS_DIR = os.path.join(SITE_DIR, "docs")
OUT_FILE = os.path.join(DOCS_DIR, "docs-index.json")


def read_md(path, default_title):
    """Return (title, content) from a .md file."""
    with open(path, encoding="utf-8") as f:
        content = f.read()
    title = default_title
    for line in content.splitlines():
        stripped = line.lstrip()
        if stripped.startswith("# ") and not stripped.startswith("## "):
            title = stripped[2:].strip()
            break
    return title, content


def walk_dir(dir_path, rel_prefix, translations):
    """Walk directory recursively, return (child_nodes, flat_docs)."""
    nodes = []
    docs = {}
    try:
        entries = sorted(os.listdir(dir_path))
    except OSError:
        return nodes, docs

    for name in entries:
        if name.startswith("."):
            continue
        if name == "docs-index.json":
            continue
        full = os.path.join(dir_path, name)

        if os.path.isdir(full):
            children, sub_docs = walk_dir(full, f"{rel_prefix}{name}/", translations)
            docs.update(sub_docs)

            # Check for index.md in this directory
            index_path = os.path.join(full, "index.md")
            if os.path.isfile(index_path):
                title, content = read_md(index_path, "index")
                slug = f"{rel_prefix}{name}/index"
                docs[slug] = content
                children = [c for c in children if c.get("slug") != slug]
                nodes.append({"title": title, "slug": slug, "children": children})
            elif children:
                nodes.append({"title": name, "slug": "", "children": children})

        elif name.endswith(".md"):
            basename, lang = split_doc_name(name)
            slug = f"{rel_prefix}{basename}"
            title, content = read_md(full, basename)
            if lang != "en":
                translations.setdefault(lang, {})[slug] = {"title": title, "markdown": content}
                continue
            docs[slug] = content
            nodes.append({"title": title, "slug": slug})

    return nodes, docs


def main():
    if not os.path.isdir(DOCS_DIR):
        print(f"Error: {DOCS_DIR} not found", file=sys.stderr)
        sys.exit(1)

    translations = {}
    tree, docs = walk_dir(DOCS_DIR, "", translations)
    output = {"_tree": tree}
    file_count = len(docs)
    total_bytes = sum(len(md.encode("utf-8")) for md in docs.values())
    for lang, pages in sorted(translations.items()):
        missing = pages.keys() - docs.keys()
        if missing:
            sys.exit(f"{lang} translations without an English page: " + ", ".join(sorted(missing)))
        output[f"_{lang}"] = pages
        file_count += len(pages)
        total_bytes += sum(len(page["markdown"].encode("utf-8")) for page in pages.values())
    output.update(docs)

    with open(OUT_FILE, "w", encoding="utf-8") as f:
        json.dump(output, f, ensure_ascii=False)

    update_html(os.path.join(SITE_DIR, "docs.html"), {"builtFileCount": file_count}, scripts=("js/docs.js",))
    print(f"OK  {OUT_FILE}  ({file_count} files, {total_bytes} bytes, tree depth built)")


if __name__ == "__main__":
    main()
