"""Build a review JPEG from selected report attachments without staging image files."""

import base64
import hashlib
import io
import json
import os
from pathlib import Path
import subprocess


def image_attachments(debug, pid, run_id, names=None, *, chunk_size=32768):
    headers = debug(pid, {"command": "tests.results", "run_id": run_id, "view": "toc", "kind": "blob", "limit": 50})
    for entry in headers["entries"]:
        if names is not None and entry["name"] not in names:
            continue
        if entry["content_type"] not in ("image/jpeg", "image/png"):
            continue
        size = entry["size_bytes"]
        if not 0 < size <= 4 * 1024 * 1024:
            raise ValueError(f"{entry['name']} exceeds the image download budget")
        payload = bytearray()
        while len(payload) < size:
            chunk = debug(pid, {"command": "tests.attachment", "run_id": run_id, "id": entry["id"],
                                "sha256": entry["sha256"], "offset": len(payload), "length": chunk_size})
            data = base64.b64decode(chunk["bytes"], validate=True)
            if not data or len(payload) + len(data) > size:
                raise ValueError(f"Invalid chunk for {entry['name']}")
            payload.extend(data)
        if hashlib.sha256(payload).hexdigest().lower() != entry["sha256"].lower():
            raise ValueError(f"Attachment {entry['name']} failed its checksum")
        yield entry["name"], bytes(payload)


def write_sheet(pictures, path: Path):
    if path.suffix.casefold() not in (".jpg", ".jpeg") or not 1 <= len(pictures) <= 12:
        raise ValueError("A review sheet requires a JPEG path and 1–12 images")
    try:
        from PIL import Image, ImageDraw, ImageOps
    except ImportError:
        if os.name != "nt":
            raise
        write_windows_sheet(pictures, path)
        return
    columns = min(2, len(pictures))
    panel_width, panel_height, label_height = 1360, 770, 36
    with Image.new("RGB", (columns * panel_width,
                          ((len(pictures) + columns - 1) // columns) * (panel_height + label_height)), "#181a1b") as sheet:
        draw = ImageDraw.Draw(sheet)
        for index, (label, payload) in enumerate(pictures):
            x = index % columns * panel_width
            y = index // columns * (panel_height + label_height)
            with Image.open(io.BytesIO(payload)) as source, source.convert("RGB") as rgb, \
                    ImageOps.contain(rgb, (panel_width, panel_height), Image.Resampling.LANCZOS) as tile:
                sheet.paste(tile, (x + (panel_width - tile.width) // 2, y + label_height))
            draw.text((x + 12, y + 10), label, fill="#ffffff")
        sheet.save(path, format="JPEG", quality=91)


def write_windows_sheet(pictures, path):
    # Python on the Windows host may have no image packages. The subprocess
    # takes attachment bytes on stdin and writes only the selected final JPEG.
    script = r"""
$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.Drawing
$rows=@([Console]::In.ReadToEnd() | ConvertFrom-Json)
$cols=[Math]::Min(2,$rows.Count); $w=1360; $h=770; $label=36
$sheet=[Drawing.Bitmap]::new($cols*$w,[int]([Math]::Ceiling($rows.Count/$cols))*($h+$label))
$draw=[Drawing.Graphics]::FromImage($sheet)
try {
    $draw.Clear([Drawing.Color]::FromArgb(24,26,27))
    for ($i=0; $i -lt $rows.Count; $i++) {
        $buffer=[IO.MemoryStream]::new([Convert]::FromBase64String($rows[$i].bytes))
        try {
            $picture=[Drawing.Image]::FromStream($buffer)
            try {
                $scale=[Math]::Min($w/$picture.Width,$h/$picture.Height)
                $width=[int]($picture.Width*$scale); $height=[int]($picture.Height*$scale)
                $x=[int](($i % $cols)*$w); $y=[int]([Math]::Floor($i/$cols)*($h+$label))
                $draw.DrawImage($picture,[int]($x+($w-$width)/2),$y+$label,$width,$height)
                $draw.DrawString([string]$rows[$i].name,[Drawing.SystemFonts]::DefaultFont,[Drawing.Brushes]::White,$x+12,$y+10)
            } finally { $picture.Dispose() }
        } finally { $buffer.Dispose() }
    }
    $sheet.Save($env:CTH_BENCHMARK_SHEET,[Drawing.Imaging.ImageFormat]::Jpeg)
} finally { $draw.Dispose(); $sheet.Dispose() }
"""
    encoded = base64.b64encode(script.encode("utf-16le")).decode("ascii")
    rows = [{"name": name, "bytes": base64.b64encode(payload).decode("ascii")} for name, payload in pictures]
    subprocess.run(["powershell.exe", "-NoProfile", "-NonInteractive", "-EncodedCommand", encoded],
                   input=json.dumps(rows).encode("ascii"), check=True, timeout=30,
                   env={**os.environ, "CTH_BENCHMARK_SHEET": str(path.resolve())})
