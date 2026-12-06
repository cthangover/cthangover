#!/usr/bin/env python3
"""Measure the named wilderness route in one running game process."""
import argparse
import json
import os
from pathlib import Path
import subprocess
import sys
import time
import uuid

HERE = Path(__file__).resolve().parent


def debug(pid, request):
    request['operation_id'] = str(uuid.uuid4())
    result = subprocess.run([sys.executable, '-B', str(HERE / 'dev_control.py'), '--pid', str(pid), 'raw', '-'],
                            input=json.dumps(request), encoding='utf-8', stdout=subprocess.PIPE,
                            stderr=subprocess.PIPE, timeout=40, env={**os.environ, 'PYTHONIOENCODING': 'utf-8'})
    response = json.loads(result.stdout)
    if not response['ok']:
        raise RuntimeError(json.dumps(response, ensure_ascii=False))
    return response['result']


def route_report(pid, run_id, pictures=None):
    from dev_control import PipeSession

    with PipeSession(pid) as channel:
        read = channel.read_report
        headers = read(pid, {'command': 'tests.results', 'run_id': run_id, 'view': 'toc', 'kind': 'json', 'limit': 50})
        records = None
        stations = []
        for entry in headers['entries']:
            if entry['kind'] != 'json' or entry['name'] not in ('route', 'station'):
                continue
            selection = read(pid, {'command': 'tests.results', 'run_id': run_id, 'view': 'entry', 'id': entry['id']})
            if selection['truncated'] or selection['data'] is None:
                raise RuntimeError(f"Route report entry {entry['name']} exceeds the response limit")
            if entry['name'] == 'station':
                stations.append(selection['data'])
            else:
                records = selection['data']
        if records is None:
            raise RuntimeError('No route summary in the in-memory report')
        records['stations'] = stations
        if pictures is not None:
            from benchmark.report_sheet import image_attachments
            chunk_size = 512 * 1024 if channel.supports_large_chunks else 32 * 1024
            pictures.extend(image_attachments(read, pid, run_id, chunk_size=chunk_size))
    debug(pid, {'command': 'tests.results.ack', 'run_id': run_id})
    return records


def station_results(passes):
    return {(run['preset'], station['station']): station for run in passes for station in run['stations']}


def tier_source(tier=None, restore=None):
    action = ('return System.Text.Json.JsonSerializer.SerializeToNode(Graphics3dSession.Preferences.Snapshot());'
              if tier is None and restore is None else
              f'Graphics3dSession.Preferences.Replace(System.Text.Json.JsonSerializer.Deserialize<Graphics3dUserState>({json.dumps(json.dumps(restore))}));'
              if restore is not None else
              f'Graphics3dSession.Preferences.Replace(new Graphics3dUserState {{ Preset = "graphics3d/{tier}" }});')
    refresh = ('' if tier is None and restore is None else
               'var graphics = Graphics3dSession.Current; graphics.Apply(); await graphics.ApplyTask.WaitAsync(token); return null;')
    return f"""using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using Cthangover.Core.Mods.Host;
using Cthangover.Mods.Graphics3d;
public sealed class SelectReviewTier : IDebugRuntimeScript {{
    public async Task<JsonNode> RunAsync(DebugScriptContext context, CancellationToken token) {{
        {action}
        {refresh}
    }}
}}
"""


def reenter(pid):
    mark = 'route-' + uuid.uuid4().hex
    bookmark = debug(pid, {'command': 'log.mark', 'name': mark})
    debug(pid, {'command': 'scene.switch', 'scene': 'ognishchanin_wilderness'})
    expires = time.monotonic() + 120
    missing = {'scene.loading_hidden', 'scene.entry_frames', 'terrain.background_scatter'}
    stages = {}
    cursor = bookmark['next']
    through = None
    while missing and time.monotonic() < expires:
        request = {'command': 'log.query', 'mark': mark, 'since': cursor, 'category': 'LOAD_PROFILE'}
        if through is not None:
            request['through'] = through
        page = debug(pid, request)
        if page['history_truncated']:
            raise RuntimeError('Wilderness re-entry diagnostics were evicted before collection')
        for entry in page['entries']:
            try:
                value = json.loads(entry['message'])
            except ValueError:
                continue
            phase = value.get('phase') if isinstance(value, dict) else None
            if phase in missing:
                stages[phase] = value
                missing.remove(phase)
        cursor = page['next']
        through = page['through'] if page['has_more'] else None
        if missing and through is None:
            time.sleep(.5)
    if missing:
        raise TimeoutError('No complete profiled wilderness re-entry: ' + ', '.join(sorted(missing)))
    return stages


def run(args):
    state = None
    if args.reenter_per_tier:
        state = debug(args.pid, {'command': 'script.run', 'mods': ['graphics3d_base'], 'source': tier_source()})['value']
    try:
        measure(args)
    finally:
        if state is not None:
            debug(args.pid, {'command': 'script.run', 'mods': ['graphics3d_base'], 'source': tier_source(restore=state)})


def measure(args):
    if args.output:
        args.output.mkdir(parents=True, exist_ok=True)
    source = (HERE / 'examples/WildernessRoute.cs.txt').read_text(encoding='utf-8')
    stages = reenter(args.pid) if args.reenter and not args.reenter_per_tier else {}
    passes = []
    pictures = [] if args.sheet else None
    groups = args.views.split(';')
    for tier in args.tiers.split(','):
        if tier not in ('low', 'medium', 'high', 'ultra'):
            raise ValueError(f'Unsupported tier {tier}')
        tier_entry = {}
        if args.reenter_per_tier:
            debug(args.pid, {'command': 'script.run', 'mods': ['graphics3d_base'], 'source': tier_source(tier)})
            tier_entry = reenter(args.pid)
        pass_row = None
        for group in groups:
            body = (source.replace('__TIER__', tier).replace('__VIEWS__', group)
                    .replace('__OUTPUT__', (str(args.output.resolve()) if args.output else '').replace('"', '""'))
                    .replace('__ATTACH_FRAMES__', '1' if pictures is not None else '0'))
            result = debug(args.pid, {'command': 'script.run', 'mods': ['terrain_base', 'ui_base', 'graphics3d_base',
                                                                       'time_base', 'weather_base', 'sky3d_base', 'scene3d_base'],
                                      'timeout_ms': 30000, 'source': body})['value']
            if result['pid'] != args.pid:
                raise RuntimeError('Route switched game processes')
            result = route_report(args.pid, result['run_id'], pictures)
            if pass_row is None:
                pass_row = result
            else:
                pass_row['stations'].extend(result['stations'])
        pass_row['entry'] = tier_entry
        passes.append(pass_row)
    result = {'pid': args.pid, 'budgets': {
        'warm_high_entry_guard_ms': 20000, 'first_20s_max_ms': 50, 'frame_p95_ms': 33.33,
        'cold_boot_ms': None, 'background_ms': None, 'ram_mib': None, 'vram_mib': None,
        'repeat_p95_tolerance_percent': args.repeat_tolerance_percent}, 'entry': stages, 'route': passes}
    budgets = result['budgets']
    stations = station_results(passes)
    result['checks'] = {
        'in_process_entry_within_guard_reference': stages['scene.loading_hidden']['elapsedMs'] <= budgets['warm_high_entry_guard_ms'] if stages else None,
        'in_process_first_20s_within_limit': stages['scene.entry_frames']['detail']['maxMs'] <= budgets['first_20s_max_ms'] if stages else None,
        'high_station_p95': {name: sample['frames']['p95'] <= budgets['frame_p95_ms']
                             for (tier, name), sample in stations.items() if tier == 'high'},
    }
    if args.baseline:
        previous = json.loads(args.baseline.read_text(encoding='utf-8-sig'))
        baseline = station_results(previous['route'])
        result['comparison'] = []
        for key in sorted(stations.keys() & baseline.keys()):
            old_p95 = baseline[key]['frames']['p95']
            new_p95 = stations[key]['frames']['p95']
            percent = (new_p95 - old_p95) * 100 / old_p95
            result['comparison'].append({'preset': key[0], 'station': key[1], 'previous_p95_ms': old_p95,
                                         'p95_ms': new_p95, 'delta_percent': percent,
                                         'within_tolerance': (abs(percent) <= args.repeat_tolerance_percent
                                                              if args.repeat_tolerance_percent is not None else None)})
    if pictures is not None:
        from benchmark.report_sheet import write_sheet
        write_sheet(pictures, args.sheet)
    if args.output:
        target = args.output / 'wilderness-route.json'
        target.write_text(json.dumps(result, indent=2) + '\n', encoding='utf-8')
        print(target)
    else:
        print(json.dumps(result))


def main():
    p = argparse.ArgumentParser(description=__doc__)
    p.add_argument('--pid', required=True, type=int)
    output = p.add_mutually_exclusive_group()
    output.add_argument('--output', type=Path, help='Explicitly export route JSON and PNG captures')
    output.add_argument('--sheet', type=Path, help='Write one JPEG using in-process attachments')
    p.add_argument('--tiers', default='low,medium,high')
    p.add_argument('--reenter', action='store_true')
    p.add_argument('--reenter-per-tier', action='store_true')
    p.add_argument('--views', default='arrival,forest-edge,lake,marsh', help='Comma-separated ordered sets of views separated by semicolons')
    p.add_argument('--baseline', type=Path, help='Compare p95 with the saved JSON from another pass')
    p.add_argument('--repeat-tolerance-percent', type=float, help='Published tolerance for the p95 comparison')
    args = p.parse_args()
    if args.repeat_tolerance_percent is not None and (not args.baseline or args.repeat_tolerance_percent < 0):
        p.error('--repeat-tolerance-percent requires a baseline and a nonnegative tolerance')
    if args.sheet and len(args.tiers.split(',')) * len(args.views.replace(';', ',').split(',')) > 12:
        p.error('--sheet supports at most twelve panels')
    run(args)


if __name__ == '__main__':
    main()
