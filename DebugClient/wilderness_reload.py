#!/usr/bin/env python3
"""Check checkpoint reloads against the renderer log and advancing frames in one game process."""

import argparse
import json
import os
from pathlib import Path
import re
import subprocess
import sys
import time
import uuid

HERE = Path(__file__).resolve().parent
MODS = ('vegetation3d_base', 'terrain_base', 'water3d_base')
SOURCES = {
    'vegetation3d_base': 'src/PlantLifecycle.cs',
    'terrain_base': 'src/Runtime/TerrainLifecycleConsumer.cs',
    'water3d_base': 'src/Runtime/Water3dInitializer.cs',
}
RENDERER_ERROR = re.compile(r'material_set_shader|Parameter "material" is null|'
                            r'\(servers/rendering/[^)]+\)')
READY = r'''
using System;
using System.Linq;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using Cthangover.Core.Mods.Host;
using Cthangover.Mods.Scene3d;
using Cthangover.Mods.Terrain;
using Godot;

public sealed class WildernessReady : IDebugRuntimeScript
{
    public async Task<JsonNode> RunAsync(DebugScriptContext context, CancellationToken token)
    {
        await context.Tree.ToSignal(context.Tree, SceneTree.SignalName.ProcessFrame);
        var first = Engine.GetProcessFrames();
        for (var index = 0; index < 3; index++)
        {
            token.ThrowIfCancellationRequested();
            await context.Tree.ToSignal(context.Tree, SceneTree.SignalName.ProcessFrame);
        }
        var host = Scene3dHost.Current;
        var terrain = TerrainLifetime.LiveSessions.SingleOrDefault(session =>
            session.Ready && session.ScatterInstances > 0 && session.Data.World.ID == "ognishchanin/wilderness");
        return new JsonObject { ["pid"] = System.Environment.ProcessId, ["frames"] = Engine.GetProcessFrames() - first,
            ["ready"] = host?.Playable == true && terrain != null && context.Tree.Root.GetCamera3D() != null,
            ["scene_error"] = host?.Error,
            ["terrain"] = terrain?.GetInstanceId() ?? 0, ["scatter_instances"] = terrain?.ScatterInstances ?? 0 };
    }
}
'''


def request(pid, body, timeout=100):
    response = subprocess.run(
        [sys.executable, '-B', str(HERE / 'dev_control.py'), '--pid', str(pid),
         '--connect-timeout', '5', 'raw', '-'],
        input=json.dumps(body), encoding='utf-8', stdout=subprocess.PIPE, stderr=subprocess.PIPE,
        timeout=timeout, env={**os.environ, 'PYTHONIOENCODING': 'utf-8'})
    if not response.stdout:
        raise RuntimeError(response.stderr.strip() or f'DebugHost exited {response.returncode}')
    return json.loads(response.stdout)


def probe(pid, timeout):
    deadline = time.monotonic() + timeout
    while True:
        reply = request(pid, {'command': 'script.run', 'source': READY,
                              'mods': ['scene3d_base', 'terrain_base'], 'timeout_ms': 8000}, 15)
        if not reply['ok']:
            raise RuntimeError(json.dumps(reply, ensure_ascii=False))
        result = reply['result']['value']
        if result['ready'] and result['pid'] == pid and result['frames'] >= 3:
            return result
        if result['scene_error'] or time.monotonic() >= deadline:
            raise RuntimeError(f'Expected a playable wilderness in process {pid}: {result}')
        time.sleep(1)


def renderer_errors(log, offset):
    samples = []
    count = 0
    with log.open(encoding='utf-8', errors='replace') as stream:
        stream.seek(offset)
        for line in stream:
            if RENDERER_ERROR.search(line):
                count += 1
                if len(samples) < 12:
                    samples.append(line.rstrip())
    return count, samples


def run(args):
    with args.log.open('rb') as log:
        log.seek(0, os.SEEK_END)
        offset = log.tell()
    previous = probe(args.pid, 25)
    report = {'pid': args.pid, 'before': previous, 'reloads': []}
    args.output.parent.mkdir(parents=True, exist_ok=True)
    mods = args.mods.split(',')
    for mod in mods:
        for iteration in range(1, args.repeat + 1):
            operation = str(uuid.uuid4())
            row = {'mod': mod, 'iteration': iteration, 'operation_id': operation}
            report['reloads'].append(row)
            started = time.monotonic()
            source = HERE.parent / 'mods_private' / mod / SOURCES[mod]
            original = None
            edited = None
            try:
                # The reload command retains an assembly when its source fingerprint is unchanged.
                if args.rebuild:
                    original = source.read_bytes()
                    edited = original + f'\n// Reload test {operation}\n'.encode('ascii')
                    source.write_bytes(edited)
                reply = request(args.pid, {'command': 'mod.reload', 'mod': mod,
                                           'checkpoint': True, 'operation_id': operation})
                row['reply'] = reply
                result = reply.get('result', {})
                if not reply['ok'] or not result.get('applied') or result.get('errors') or result.get('leaked'):
                    raise RuntimeError('Checkpoint reload was not clean')
                if args.rebuild and mod not in result.get('unloaded', ()):
                    raise RuntimeError('The selected assembly was retained despite the source edit')
                state = probe(args.pid, 65)
                row['after'] = state
                if state['terrain'] == previous['terrain']:
                    raise RuntimeError('Checkpoint did not reconstruct terrain')
                previous = state
            except Exception as error:
                row['failure'] = str(error)
                if isinstance(error, subprocess.TimeoutExpired):
                    try:
                        row['operation_status'] = request(args.pid, {'command': 'operation.status',
                                                                    'operation_id': operation}, 10)
                    except (RuntimeError, subprocess.TimeoutExpired) as status_error:
                        row['operation_status_error'] = str(status_error)
                raise
            finally:
                if original is not None:
                    if source.read_bytes() == edited:
                        source.write_bytes(original)
                    else:
                        row['failure'] = f'Source changed externally while testing: {source}'
                errors, samples = renderer_errors(args.log, offset)
                row['renderer_error_lines'] = errors
                row['renderer_errors_sample'] = samples
                row['elapsed_ms'] = round((time.monotonic() - started) * 1000, 1)
                args.output.write_text(json.dumps(report, indent=2) + '\n', encoding='utf-8')
            if errors or 'failure' in row:
                raise RuntimeError(row.get('failure', 'Renderer errors occurred during reload'))
            with args.log.open('rb') as log:
                log.seek(0, os.SEEK_END)
                offset = log.tell()


def main():
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument('--pid', type=int, required=True)
    parser.add_argument('--log', type=Path, required=True)
    parser.add_argument('--output', type=Path, required=True)
    parser.add_argument('--repeat', type=int, default=3)
    parser.add_argument('--mods', default=','.join(MODS))
    parser.add_argument('--rebuild', action='store_true', help='Temporarily change each selected source fingerprint')
    args = parser.parse_args()
    if args.repeat < 1 or any(mod not in MODS for mod in args.mods.split(',')):
        parser.error('Supply a positive repeat count and the supported vegetation, terrain or water mods.')
    run(args)


if __name__ == '__main__':
    main()
