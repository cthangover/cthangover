#!/usr/bin/env python3
"""Review rain, downpour and the ground they leave behind in one running game process.

Each stage replays a weather sequence on the game clock (state:minutes;state:minutes), then measures and
captures the requested views. Frames travel as in-process attachments into one JPEG sheet per stage.
"""
import argparse
import json
from pathlib import Path
import time

from wilderness_route import HERE, debug, route_report

# Stage: (starting game minute of the day, weather sequence).
STAGES = {
    'dry': (720, 'weather/clear:30'),
    'rain': (720, 'weather/rain:40'),
    'downpour': (720, 'weather/downpour:40'),
    'after': (720, 'weather/downpour:40;weather/clear:90'),
    'noon-clear': (715, 'weather/clear:5'),
    'noon-cloudy': (715, 'weather/cloudy:5'),
    'sunset-clear': (1045, 'weather/clear:5'),
    'sunset-cloudy': (1045, 'weather/cloudy:5'),
    'dusk-clear': (1095, 'weather/clear:5'),
    'night-clear': (1375, 'weather/clear:5'),
    'dawn-clear': (355, 'weather/clear:5'),
    'noon-fog': (715, 'weather/fog:5'),
}

READY = """using System.Linq;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using Cthangover.Core.Mods.Host;
using Cthangover.Mods.Scene3d;
using Cthangover.Mods.Terrain;
public sealed class RainReviewReady : IDebugRuntimeScript {
    public Task<JsonNode> RunAsync(DebugScriptContext context, CancellationToken token) {
        var terrain = TerrainLifetime.LiveSessions.FirstOrDefault(session => session.Ready);
        JsonNode ready = terrain != null && Scene3dHost.Current?.Playable == true
            && !terrain.Scatter.Any(profile => profile.Updating);
        return Task.FromResult(ready);
    }
}
"""


def wait_ready(pid, seconds):
    deadline = time.monotonic() + seconds
    while time.monotonic() < deadline:
        if debug(pid, {'command': 'script.run', 'timeout_ms': 10000, 'source': READY,
                       'mods': ['terrain_base', 'scene3d_base']})['value']:
            return
        time.sleep(2)
    raise TimeoutError('The wilderness terrain did not become ready')


def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument('--pid', required=True, type=int)
    p.add_argument('--tier', default='high', choices=('low', 'medium', 'high', 'ultra'))
    p.add_argument('--stages', default='dry,rain,downpour,after')
    p.add_argument('--views', default='ground-near,arrival,meadow-verge,forest-edge')
    p.add_argument('--sheet-dir', type=Path, help='Write <stage>.jpg review sheets here')
    args = p.parse_args()
    source = (HERE / 'examples/RainReview.cs.txt').read_text(encoding='utf-8')
    wait_ready(args.pid, 240)
    results = []
    for stage in args.stages.split(','):
        body = (source.replace('__TIER__', args.tier).replace('__STAGE__', stage)
                .replace('__TICK__', str(STAGES[stage][0])).replace('__SEQUENCE__', STAGES[stage][1]).replace('__VIEWS__', args.views))
        value = debug(args.pid, {'command': 'script.run', 'timeout_ms': 30000, 'source': body,
                                 'mods': ['terrain_base', 'ui_base', 'graphics3d_base', 'time_base', 'weather_base',
                                          'sky3d_base', 'scene3d_base', 'nature_base']})['value']
        pictures = [] if args.sheet_dir else None
        results.append(route_report(args.pid, value['run_id'], pictures))
        if pictures:
            from benchmark.report_sheet import write_sheet
            args.sheet_dir.mkdir(parents=True, exist_ok=True)
            write_sheet(pictures, args.sheet_dir / f'{args.tier}-{stage}.jpg')
    errors = debug(args.pid, {'command': 'errors.pull'})
    problems = [entry for entry in errors.get('entries', errors.get('records', []))
                if 'CS1701' not in json.dumps(entry, ensure_ascii=False)]
    print(json.dumps({'stages': results, 'problems': problems[-40:]}, ensure_ascii=False))


if __name__ == '__main__':
    main()
