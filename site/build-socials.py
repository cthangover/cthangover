"""Place the community links (data/socials.json) in the footer of every page.

One source of truth: data/socials.json lists the communities, the icons live
here (Simple Icons paths, CC0 1.0 — simpleicons.org), and every page with a
<footer> gets the same block with the markers

    <!-- socials:start --> ... <!-- socials:end -->

so a change of address or a new network is an edit of the JSON plus a rerun.
The block is rewritten in place when the markers are already there; on a page
that has none yet it is inserted at the end of footer > div.wrap.fgrid, and the
bare `rel="me"` Mastodon link the footer used to carry is dropped instead of
being duplicated. Icons inherit the link colour (css/style.css paints them
with `fill: currentColor`), so they follow the footer's hover state.

Run after editing data/socials.json   (also run by update_indexes.bat)
"""
import html
import json
import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parent
SOURCE = ROOT / "data" / "socials.json"

START = "<!-- socials:start -->"
END = "<!-- socials:end -->"
BLOCK = re.compile(r"[ \t]*<!-- socials:start -->.*?<!-- socials:end -->[ \t]*\n?", re.S)
LEGACY_MASTODON = re.compile(
    r'[ \t]*<a rel="me" href="https://mastodon\.gamedev\.place/@cthangover">Mastodon</a>[ \t]*\n?')
FOOTER_GRID = re.compile(r'<div class="wrap fgrid">')

# 24x24 glyph paths, Simple Icons 13 (CC0 1.0). The trademark itself belongs to
# its owner; it is used only to point at the project's own account there.
ICONS = {
    "telegram": "M11.944 0A12 12 0 0 0 0 12a12 12 0 0 0 12 12 12 12 0 0 0 12-12A12 12 0 0 0 12 0a12 12 0 0 0-.056 0zm4.962 7.224c.1-.002.321.023.465.14a.506.506 0 0 1 .171.325c.016.093.036.306.02.472-.18 1.898-.962 6.502-1.36 8.627-.168.9-.499 1.201-.82 1.23-.696.065-1.225-.46-1.9-.902-1.056-.693-1.653-1.124-2.678-1.8-1.185-.78-.417-1.21.258-1.91.177-.184 3.247-2.977 3.307-3.23.007-.032.014-.15-.056-.212s-.174-.041-.249-.024c-.106.024-1.793 1.14-5.061 3.345-.48.33-.913.49-1.302.48-.428-.008-1.252-.241-1.865-.44-.752-.245-1.349-.374-1.297-.789.027-.216.325-.437.893-.663 3.498-1.524 5.83-2.529 6.998-3.014 3.332-1.386 4.025-1.627 4.476-1.635z",
    "vk": "m9.489.004.729-.003h3.564l.73.003.914.01.433.007.418.011.403.014.388.016.374.021.36.025.345.03.333.033c1.74.196 2.933.616 3.833 1.516.9.9 1.32 2.092 1.516 3.833l.034.333.029.346.025.36.02.373.025.588.012.41.013.644.009.915.004.98-.001 3.313-.003.73-.01.914-.007.433-.011.418-.014.403-.016.388-.021.374-.025.36-.03.345-.033.333c-.196 1.74-.616 2.933-1.516 3.833-.9.9-2.092 1.32-3.833 1.516l-.333.034-.346.029-.36.025-.373.02-.588.025-.41.012-.644.013-.915.009-.98.004-3.313-.001-.73-.003-.914-.01-.433-.007-.418-.011-.403-.014-.388-.016-.374-.021-.36-.025-.345-.03-.333-.033c-1.74-.196-2.933-.616-3.833-1.516-.9-.9-1.32-2.092-1.516-3.833l-.034-.333-.029-.346-.025-.36-.02-.373-.025-.588-.012-.41-.013-.644-.009-.915-.004-.98.001-3.313.003-.73.01-.914.007-.433.011-.418.014-.403.016-.388.021-.374.025-.36.03-.345.033-.333c.196-1.74.616-2.933 1.516-3.833.9-.9 2.092-1.32 3.833-1.516l.333-.034.346-.029.36-.025.373-.02.588-.025.41-.012.644-.013.915-.009ZM6.79 7.3H4.05c.13 6.24 3.25 9.99 8.72 9.99h.31v-3.57c2.01.2 3.53 1.67 4.14 3.57h2.84c-.78-2.84-2.83-4.41-4.11-5.01 1.28-.74 3.08-2.54 3.51-4.98h-2.58c-.56 1.98-2.22 3.78-3.8 3.95V7.3H10.5v6.92c-1.6-.4-3.62-2.34-3.71-6.92Z",
    "youtube": "M23.498 6.186a3.016 3.016 0 0 0-2.122-2.136C19.505 3.545 12 3.545 12 3.545s-7.505 0-9.377.505A3.017 3.017 0 0 0 .502 6.186C0 8.07 0 12 0 12s0 3.93.502 5.814a3.016 3.016 0 0 0 2.122 2.136c1.871.505 9.376.505 9.376.505s7.505 0 9.377-.505a3.015 3.015 0 0 0 2.122-2.136C24 15.93 24 12 24 12s0-3.93-.502-5.814zM9.545 15.568V8.432L15.818 12l-6.273 3.568z",
    "mastodon": "M23.268 5.313c-.35-2.578-2.617-4.61-5.304-5.004C17.51.242 15.792 0 11.813 0h-.03c-3.98 0-4.835.242-5.288.309C3.882.692 1.496 2.518.917 5.127.64 6.412.61 7.837.661 9.143c.074 1.874.088 3.745.26 5.611.118 1.24.325 2.47.62 3.68.55 2.237 2.777 4.098 4.96 4.857 2.336.792 4.849.923 7.256.38.265-.061.527-.132.786-.213.585-.184 1.27-.39 1.774-.753a.057.057 0 0 0 .023-.043v-1.809a.052.052 0 0 0-.02-.041.053.053 0 0 0-.046-.01 20.282 20.282 0 0 1-4.709.545c-2.73 0-3.463-1.284-3.674-1.818a5.593 5.593 0 0 1-.319-1.433.053.053 0 0 1 .066-.054c1.517.363 3.072.546 4.632.546.376 0 .75 0 1.125-.01 1.57-.044 3.224-.124 4.768-.422.038-.008.077-.015.11-.024 2.435-.464 4.753-1.92 4.989-5.604.008-.145.03-1.52.03-1.67.002-.512.167-3.63-.024-5.545zm-3.748 9.195h-2.561V8.29c0-1.309-.55-1.976-1.67-1.976-1.23 0-1.846.79-1.846 2.35v3.403h-2.546V8.663c0-1.56-.617-2.35-1.848-2.35-1.112 0-1.668.668-1.67 1.977v6.218H4.822V8.102c0-1.31.337-2.35 1.011-3.12.696-.77 1.608-1.164 2.74-1.164 1.311 0 2.302.5 2.962 1.498l.638 1.06.638-1.06c.66-.999 1.65-1.498 2.96-1.498 1.13 0 2.043.395 2.74 1.164.675.77 1.012 1.81 1.012 3.12z",
    "boosty": "M2.661 14.337 6.801 0h6.362L11.88 4.444l-.038.077-3.378 11.733h3.15c-1.321 3.289-2.35 5.867-3.086 7.733-5.816-.063-7.442-4.228-6.02-9.155M8.554 24l7.67-11.035h-3.25l2.83-7.073c4.852.508 7.137 4.33 5.791 8.952C20.16 19.81 14.344 24 8.68 24h-.127z",
}


def render(items):
    """The marked footer block: one link per community, icon then name."""
    rows = []
    for item in items:
        name, url = item["name"], item["url"]
        icon = item.get("icon") or name.lower()
        if icon not in ICONS:
            raise SystemExit(f"data/socials.json: no icon '{icon}' for {name}")
        if not url.startswith("https://"):
            raise SystemExit(f"data/socials.json: {name} needs an https:// address, got {url}")
        rel = "noopener me" if item.get("rel") == "me" else "noopener"
        rows.append(
            f'      <a class="soc" href="{html.escape(url)}" target="_blank" rel="{rel}" '
            f'aria-label="{html.escape(name)}">'
            f'<svg class="soc-i" viewBox="0 0 24 24" aria-hidden="true" focusable="false">'
            f'<path d="{ICONS[icon]}"/></svg>'
            f'<span>{html.escape(name)}</span></a>')
    return "\n".join([
        f"    {START}",
        '    <div class="socials">',
        *rows,
        "    </div>",
        f"    {END}",
    ]) + "\n"


def grid_close(text):
    """Index of the `</div>` closing footer > div.wrap.fgrid, or None."""
    footer = text.find("<footer")
    if footer < 0:
        return None
    grid = FOOTER_GRID.search(text, footer)
    if not grid:
        return None
    depth = 0
    for tag in re.finditer(r"<div\b[^>]*>|</div>", text[grid.start():]):
        depth += -1 if tag.group(0).startswith("</") else 1
        if depth == 0:
            return grid.start() + tag.start()
    return None


def main():
    source = json.loads(SOURCE.read_text(encoding="utf-8"))
    items = [item for item in source["items"] if not item.get("name", "").startswith("_")]
    block = render(items)
    changed = 0
    for path in sorted(ROOT.glob("*.html")):
        text = path.read_text(encoding="utf-8")
        if "<footer" not in text:
            continue
        new = BLOCK.sub("", text)
        new = LEGACY_MASTODON.sub("", new)
        at = grid_close(new)
        if at is None:
            raise SystemExit(f"{path.name}: footer has no div.wrap.fgrid to place the links in")
        new = new[:at] + block + new[at:]
        if new != text:
            with path.open("w", encoding="utf-8", newline="") as f:
                f.write(new)
            changed += 1
        print(f"OK  {path.name}  ({len(items)} links)")
    if not changed:
        print("OK  nothing to change")
    return 0


if __name__ == "__main__":
    sys.exit(main())
