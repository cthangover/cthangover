#!/usr/bin/env python3
"""Open one tool window in a running game, play optional steps and capture the tool window's own viewport.

Steps run in order inside one debug-script call (30 s budget): wait:<frames>, sleep:<milliseconds>, press:<node>, set:<node>=<value>,
click:<node>@<x>,<y>[,right][,shift], drag:<node>@<x1>,<y1>><x2>,<y2>, key:<Name>, entity:<key>[@<mod>], shot:<name>. A node is a name
searched below the window, or a path under it when it contains "/"; click and drag positions are 0..1 fractions of
the node's rect. entity selects a record of an entity editor window as a click in its list does (opening <mod> first when
given). After every interaction the script waits for the window's debounce timers. Without a shot step one
"window" picture is taken at the end. --reuse continues the window an earlier run left open (and keeps it open
unless --close), so a long load can be watched across several calls. Pictures travel as in-process attachments and are written as JPEGs.
"""
import argparse
import json
from pathlib import Path
import re
import time

from wilderness_route import HERE, debug

MODS = ['ui_base', 'tools_base']
NAME = re.compile(r'[A-Za-z0-9][A-Za-z0-9_-]*')
FRACTION = r'(-?\d+(?:\.\d+)?)'
CLICK = re.compile(rf'(.+)@{FRACTION},{FRACTION}((?:,(?:right|shift))*)')
DRAG = re.compile(rf'(.+)@{FRACTION},{FRACTION}>{FRACTION},{FRACTION}')
ENTITY = re.compile(r'([^@\s]+)(?:@([A-Za-z0-9_]+))?')

READY = """using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using Cthangover.Core.Mods.Host;
using Cthangover.Core.UI.Tool;
public sealed class ToolReviewReady : IDebugRuntimeScript {
    public Task<JsonNode> RunAsync(DebugScriptContext context, CancellationToken token)
        => Task.FromResult<JsonNode>(ToolFactory.Instance.Get(__TOOL__) != null);
}
"""


def step(text):
    """kind:argument -> a C# string[] literal for the step table."""
    kind, _, rest = text.partition(':')
    if kind == 'wait':
        frames = int(rest)
        if not 0 < frames <= 600:
            raise ValueError(f'wait needs 1..600 frames: {text}')
        parts = [kind, str(frames)]
    elif kind == 'sleep':
        milliseconds = int(rest)
        if not 0 < milliseconds <= 20000:
            raise ValueError(f'sleep needs 1..20000 milliseconds: {text}')
        parts = [kind, str(milliseconds)]
    elif kind == 'press' and rest:
        parts = [kind, rest]
    elif kind == 'set' and '=' in rest:
        node, value = rest.split('=', 1)
        if not node:
            raise ValueError(f'set needs a node: {text}')
        parts = [kind, node, value]
    elif kind == 'click' and CLICK.fullmatch(rest):
        node, x, y, flags = CLICK.fullmatch(rest).groups()
        parts = [kind, node, x, y, flags.strip(',')]
    elif kind == 'drag' and DRAG.fullmatch(rest):
        parts = [kind, *DRAG.fullmatch(rest).groups()]
    elif kind == 'key' and re.fullmatch(r'[A-Za-z0-9+]+', rest):
        parts = [kind, rest]
    elif kind == 'entity' and ENTITY.fullmatch(rest):
        key, mod = ENTITY.fullmatch(rest).groups()
        parts = [kind, key, mod or '']
    elif kind == 'shot' and NAME.fullmatch(rest):
        parts = [kind, rest]
    else:
        raise ValueError(f'Bad step: {text}')
    return 'new[] { ' + ', '.join(json.dumps(part, ensure_ascii=True) for part in parts) + ' }'


def window_size(text):
    """WIDTHxHEIGHT -> (width, height) in pixels."""
    match = re.fullmatch(r'([1-9]\d{2,3})x([1-9]\d{2,3})', text)
    if not match:
        raise ValueError(f'Bad window size: {text}')
    return int(match.group(1)), int(match.group(2))


def script(tool, steps, frames, keep, size=(0, 0), reuse=False):
    if not NAME.fullmatch(tool):
        raise ValueError(f'Bad tool id: {tool}')
    source = (HERE / 'examples/ToolReview.cs.txt').read_text(encoding='utf-8')
    return (source.replace('__TOOL__', tool).replace('__FRAMES__', str(int(frames)))
            .replace('__KEEP__', 'true' if keep else 'false').replace('__REUSE__', 'true' if reuse else 'false').replace('__WIDTH__', str(size[0]))
            .replace('__HEIGHT__', str(size[1])).replace('__STEPS__', ', '.join(steps)))


def wait_ready(pid, tool, mods, seconds):
    source = READY.replace('__TOOL__', json.dumps(tool))
    deadline = time.monotonic() + seconds
    while time.monotonic() < deadline:
        try:
            if debug(pid, {'command': 'script.run', 'timeout_ms': 10000, 'source': source, 'mods': mods})['value']:
                return
        except RuntimeError:
            pass
        time.sleep(2)
    raise TimeoutError(f'Tool {tool} did not become available')


def pictures(pid, run_id):
    from dev_control import PipeSession
    from benchmark.report_sheet import image_attachments

    with PipeSession(pid) as channel:
        chunk_size = 512 * 1024 if channel.supports_large_chunks else 32 * 1024
        return list(image_attachments(channel.read_report, pid, run_id, chunk_size=chunk_size))


def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument('--pid', required=True, type=int)
    p.add_argument('--tool', required=True, help='Tool id as registered in ToolFactory')
    p.add_argument('--step', action='append', default=[], type=step,
                   help='Repeatable: wait:<frames>, sleep:<milliseconds>, press:<node>, set:<node>=<value>, click:<node>@x,y[,right][,shift], '
                        'drag:<node>@x1,y1>x2,y2, key:<Name>, entity:<key>[@<mod>], shot:<name>')
    p.add_argument('--frames', type=int, default=30, help='Frames to wait after opening the window')
    p.add_argument('--window-size', type=window_size, default=(0, 0), help='Resize the tool window to WIDTHxHEIGHT first')
    p.add_argument('--keep-open', action='store_true', help='Leave the tool window open after the capture')
    p.add_argument('--reuse', action='store_true',
                   help='Continue the window an earlier run left open (opens one if none); keeps it open unless --close')
    p.add_argument('--close', action='store_true', help='Close the window at the end even with --reuse or --keep-open')
    p.add_argument('--mods', default='', help='Extra comma-separated mod ids the script may reference')
    p.add_argument('--sheet-dir', type=Path, help='Write <tool>-<shot>.jpg pictures here')
    args = p.parse_args()
    mods = MODS + [mod for mod in args.mods.split(',') if mod]
    wait_ready(args.pid, args.tool, mods, 240)
    value = debug(args.pid, {'command': 'script.run', 'timeout_ms': 30000, 'mods': mods,
                             'source': script(args.tool, args.step, args.frames, (args.keep_open or args.reuse) and not args.close,
                                           args.window_size, args.reuse)})['value']
    if args.sheet_dir:
        args.sheet_dir.mkdir(parents=True, exist_ok=True)
        for name, payload in pictures(args.pid, value['run_id']):
            (args.sheet_dir / f'{args.tool}-{name}.jpg').write_bytes(payload)
    debug(args.pid, {'command': 'tests.results.ack', 'run_id': value['run_id']})
    errors = debug(args.pid, {'command': 'errors.pull'})
    problems = [entry for entry in errors.get('entries', errors.get('records', []))
                if 'CS1701' not in json.dumps(entry, ensure_ascii=False)]
    print(json.dumps({'tool': args.tool, 'shots': value['shots'], 'problems': problems[-40:]}, ensure_ascii=False))


if __name__ == '__main__':
    main()
