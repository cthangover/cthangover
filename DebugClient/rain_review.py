#!/usr/bin/env python3
"""Review rain, downpour and the ground they leave behind in one running game process.

Each stage replays a weather sequence on the game clock (state:minutes;state:minutes), then measures and
captures the requested views. Frames travel as in-process attachments into one JPEG sheet per stage.
"""
import argparse
import json
import math
from pathlib import Path
import re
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

# Terrain heights and the same points in the spaces a location author needs. TerrainSession-local metres are the
# station space; LocationContent-local is what a location3d object without Parent puts in Transform.Position.
PROBE = """using System;
using System.Linq;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using Cthangover.Core.Mods.Host;
using Cthangover.Mods.Scene3d;
using Cthangover.Mods.Terrain;
using Godot;
public sealed class RainReviewProbe : IDebugRuntimeScript {
    private static readonly float[] Points = { __POINTS__ };
    public Task<JsonNode> RunAsync(DebugScriptContext context, CancellationToken token) {
        var terrain = TerrainLifetime.LiveSessions.First(session => session.Ready);
        var content = Scene3dHost.Current?.ContentRoot ?? throw new InvalidOperationException("No location content");
        var data = terrain.Data;
        var points = new JsonArray();
        for (var i = 0; i < Points.Length; i += 2) {
            var x = Points[i];
            var z = Points[i + 1];
            var height = data.Sample(x, z);
            var normal = data.Normal((int)MathF.Round(x / data.World.Spacing), (int)MathF.Round(z / data.World.Spacing));
            var global = terrain.ToGlobal(new Vector3(x, height, z));
            var local = content.ToLocal(global);
            points.Add(new JsonObject { ["terrain_local"] = new JsonArray(x, height, z), ["normal_y"] = normal.Y,
                ["global"] = new JsonArray(global.X, global.Y, global.Z),
                ["content_local"] = new JsonArray(local.X, local.Y, local.Z) });
        }
        var origin = content.ToLocal(terrain.GlobalPosition);
        JsonNode result = new JsonObject { ["world"] = data.World.ID,
            ["terrain_origin_in_content"] = new JsonArray(origin.X, origin.Y, origin.Z),
            ["spaces"] = new JsonObject {
                ["terrain_local"] = "TerrainSession-local metres [x, Data.Sample(x, z), z]; the station coordinate space",
                ["normal_y"] = "Y of Data.Normal at the nearest terrain grid node (central difference), not interpolated",
                ["global"] = "Godot world space: terrain.ToGlobal(terrain_local)",
                ["content_local"] = "LocationContent-local: Transform.Position of a location3d object without Parent" },
            ["points"] = points };
        return Task.FromResult(result);
    }
}
"""


def number(text):
    value = float(text)
    if not math.isfinite(value):
        raise ValueError(f'Not a finite number: {text}')
    return repr(value) + 'f'


def station(text):
    """name:eyeX,eyeZ,eyeHeight:targetX,targetZ,targetHeight -> a C# station tuple appended to the table."""
    name, eye, target = text.split(':')
    if not re.fullmatch(r'[A-Za-z0-9][A-Za-z0-9_-]*', name):
        raise ValueError(f'Bad station name: {name}')
    ex, ez, eh = (number(v) for v in eye.split(','))
    tx, tz, th = (number(v) for v in target.split(','))
    return f',\n                  ("{name}",new({ex},{ez}),new({tx},{tz}),{eh},{th})'


def probe(pid, points):
    values = []
    for pair in points.split(';'):
        x, z = pair.split(',')
        values += [number(x), number(z)]
    source = PROBE.replace('__POINTS__', ', '.join(values))
    return debug(pid, {'command': 'script.run', 'timeout_ms': 10000, 'source': source,
                       'mods': ['terrain_base', 'scene3d_base']})['value']


# Survey of a terrain-local rectangle for laying out buildings. Three scripts share one rectangle: META (spaces,
# footprints, water bodies, location objects, cover profiles), GRID (one band of rows: height, trail mask,
# footprint wear, the drawn tread and water) and COVER (the non-ground-cover placements of one square tile).
SURVEY_USINGS = """using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json.Nodes;
using System.Threading;
using System.Threading.Tasks;
using Cthangover.Core.Mods.Host;
using Cthangover.Core.Mods.Resolvers;
using Cthangover.Mods.Scene3d;
using Cthangover.Mods.Terrain;
using Godot;
"""

SURVEY_META = SURVEY_USINGS + """public sealed class RainReviewSurveyMeta : IDebugRuntimeScript {
    private const float X0 = __X0__, Z0 = __Z0__, X1 = __X1__, Z1 = __Z1__;
    public Task<JsonNode> RunAsync(DebugScriptContext context, CancellationToken token) {
        var terrain = TerrainLifetime.LiveSessions.First(session => session.Ready);
        var host = Scene3dHost.Current ?? throw new InvalidOperationException("No location");
        var content = host.ContentRoot;
        var world = terrain.Data.World;
        var material = terrain.MaterialOverride ?? Entities.Collect<TerrainMaterial>()[world.Material];
        var origin = content.ToLocal(terrain.GlobalPosition);
        var space = content.GlobalTransform.AffineInverse() * terrain.GlobalTransform;
        var footprints = new JsonArray(); var yards = new JsonArray(); var paths = new JsonArray();
        foreach (var area in TerrainCoverFootprintSources.Read(world.Location)) {
            if (area is TerrainCoverFootprint f)
                footprints.Add(new JsonObject { ["id"] = f.Id, ["center"] = new JsonArray(f.Center.X, f.Center.Y),
                    ["axis"] = new JsonArray(f.Axis.X, f.Axis.Y), ["half_size"] = new JsonArray(f.HalfSize.X, f.HalfSize.Y),
                    ["apron"] = f.Apron, ["door_apron"] = f.DoorApron });
            if (area is TerrainCoverYard y) {
                var corners = new JsonArray();
                foreach (var c in y.Polygon) corners.Add(new JsonArray(c.X, c.Y));
                yards.Add(new JsonObject { ["id"] = y.Id, ["polygon"] = corners, ["edge"] = y.Edge, ["grass_height"] = y.GrassHeight,
                    ["density"] = y.Density, ["wear"] = y.WearAmount });
            }
            if (area is TerrainCoverPath p) {
                var line = new JsonArray();
                foreach (var c in p.Points) line.Add(new JsonArray(c.X, c.Y));
                paths.Add(new JsonObject { ["id"] = p.Id, ["points"] = line, ["width"] = p.Width, ["strength"] = p.Strength,
                    ["edge"] = p.Edge, ["wobble"] = p.Wobble });
            }
        }
        var waters = new JsonArray();
        foreach (var w in TerrainCoverWaterSources.Read(world.Location))
            waters.Add(new JsonObject { ["id"] = w.Id, ["center"] = new JsonArray(w.Center.X, w.Center.Y),
                ["half_size"] = new JsonArray(w.HalfSize.X, w.HalfSize.Y), ["level"] = w.Level, ["ellipse"] = w.Ellipse });
        var objects = new JsonArray();
        foreach (var item in host.Definition.Objects) {
            var p = item.Transform.Position;
            var local = new Vector3(p[0], p[1], p[2]);
            var parent = item.Parent == null ? content : content.FindChild(item.Parent, true, false) as Node3D;
            if (parent == null) continue;
            var global = parent.ToGlobal(local);
            var t = terrain.ToLocal(global);
            if (t.X < X0 || t.X > X1 || t.Z < Z0 || t.Z > Z1) continue;
            var c = content.ToLocal(global);
            objects.Add(new JsonObject { ["id"] = item.Id, ["object"] = item.Object, ["parent"] = item.Parent,
                ["terrain_local"] = new JsonArray(t.X, t.Y, t.Z), ["content_local"] = new JsonArray(c.X, c.Y, c.Z) });
        }
        var profiles = new JsonArray();
        foreach (var scatter in terrain.Scatter) {
            var s = scatter.Species;
            var skip = s.GroundCover || s.NearFieldCover ? "ground cover (grass, flowers): not a blocker" : null;
            profiles.Add(new JsonObject { ["id"] = s.ID, ["surveyed"] = skip == null, ["reason"] = skip });
        }
        JsonNode result = new JsonObject { ["world"] = world.ID, ["location"] = world.Location, ["spacing"] = world.Spacing,
            ["terrain_origin_in_content"] = new JsonArray(origin.X, origin.Y, origin.Z),
            ["terrain_to_content"] = new JsonObject {
                ["basis_columns"] = new JsonArray(new JsonArray(space.Basis.X.X, space.Basis.X.Y, space.Basis.X.Z),
                    new JsonArray(space.Basis.Y.X, space.Basis.Y.Y, space.Basis.Y.Z), new JsonArray(space.Basis.Z.X, space.Basis.Z.Y, space.Basis.Z.Z)),
                ["origin"] = new JsonArray(space.Origin.X, space.Origin.Y, space.Origin.Z) },
            ["trail_surface_strength"] = material?.TrailSurfaceStrength ?? 0,
            ["has_biome_raster"] = terrain.Scatter.Any(scatter => scatter.BiomeRaster != null),
            ["footprints"] = footprints, ["yards"] = yards, ["paths"] = paths, ["water_bodies"] = waters, ["objects"] = objects, ["cover_profiles"] = profiles };
        return Task.FromResult(result);
    }
}
"""

SURVEY_GRID = SURVEY_USINGS + """public sealed class RainReviewSurveyGrid : IDebugRuntimeScript {
    private const float X0 = __X0__, Z0 = __Z0__, Step = __STEP__;
    private const int Cols = __COLS__, Row0 = __ROW0__, Rows = __ROWS__;
    public Task<JsonNode> RunAsync(DebugScriptContext context, CancellationToken token) {
        var terrain = TerrainLifetime.LiveSessions.First(session => session.Ready);
        var data = terrain.Data;
        var world = data.World;
        var material = terrain.MaterialOverride ?? Entities.Collect<TerrainMaterial>()[world.Material];
        var strength = material?.TrailSurfaceStrength ?? 0;
        var raster = terrain.Scatter.Select(scatter => scatter.BiomeRaster).FirstOrDefault(r => r != null);
        var footprints = TerrainCoverFootprintSources.Read(world.Location);
        var waters = TerrainCoverWaterSources.Read(world.Location);
        var heights = new JsonArray(); var trails = new JsonArray(); var wears = new JsonArray();
        var treads = new JsonArray(); var water = new JsonArray();
        for (var r = Row0; r < Row0 + Rows; r++) {
            token.ThrowIfCancellationRequested();
            var z = Z0 + r * Step;
            var h = new JsonArray(); var t = new JsonArray(); var w = new JsonArray(); var d = new JsonArray(); var q = new JsonArray();
            for (var c = 0; c < Cols; c++) {
                var x = X0 + c * Step;
                var height = data.Sample(x, z);
                var point = new Vector2(x, z);
                var trail = raster?.Trail(x, z) ?? 0;
                var wear = 0f;
                foreach (var f in footprints) wear = MathF.Max(wear, f.Wear(point));
                var m = MathF.Max(trail, wear);
                var k = Math.Clamp((m - .47f) / .53f, 0, 1);
                var wet = (raster != null && raster.Exclusions(x, z).X > .5f) || waters.Any(b => b.Contains(point) && height <= b.Level);
                h.Add(MathF.Round(height * 1000) / 1000); t.Add(MathF.Round(trail * 1000) / 1000); w.Add(MathF.Round(wear * 1000) / 1000);
                d.Add(MathF.Round(k * k * (3 - 2 * k) * strength * 1000) / 1000); q.Add(wet);
            }
            heights.Add(h); trails.Add(t); wears.Add(w); treads.Add(d); water.Add(q);
        }
        JsonNode result = new JsonObject { ["row0"] = Row0, ["heights"] = heights, ["trail"] = trails, ["wear"] = wears,
            ["tread"] = treads, ["water"] = water };
        return Task.FromResult(result);
    }
}
"""

SURVEY_COVER = SURVEY_USINGS + """public sealed class RainReviewSurveyCover : IDebugRuntimeScript {
    private const float X0 = __X0__, Z0 = __Z0__, X1 = __X1__, Z1 = __Z1__;
    public async Task<JsonNode> RunAsync(DebugScriptContext context, CancellationToken token) {
        var terrain = TerrainLifetime.LiveSessions.First(session => session.Ready);
        var found = new JsonArray();
        foreach (var scatter in terrain.Scatter) {
            var s = scatter.Species;
            if (s.GroundCover || s.NearFieldCover) continue;
            foreach (var item in await scatter.SurveyArea(new Vector2(X0, Z0), new Vector2(X1, Z1), token)) {
                var p = item.Position;
                found.Add(new JsonObject { ["profile"] = s.ID, ["model"] = item.Model,
                    ["x"] = MathF.Round(p.X * 100) / 100, ["y"] = MathF.Round(p.Y * 100) / 100, ["z"] = MathF.Round(p.Z * 100) / 100,
                    ["radius"] = float.IsNaN(item.Radius) ? null : JsonValue.Create(MathF.Round(item.Radius * 100) / 100),
                    ["height"] = float.IsNaN(item.Height) ? null : JsonValue.Create(MathF.Round(item.Height * 100) / 100),
                    ["trunk_radius"] = float.IsNaN(item.TrunkRadius) ? null : JsonValue.Create(MathF.Round(item.TrunkRadius * 100) / 100) });
            }
        }
        return found;
    }
}
"""

SURVEY_MODS = ['terrain_base', 'scene3d_base', 'world3d_base']
SURVEY_GRID_SAMPLES = 4000
SURVEY_TILE = 30.0


def grid_spec(text):
    """"x0,z0,x1,z1,step" -> (x0, z0, x1, z1, step, cols, rows); the far edge is included when it falls on the grid."""
    x0, z0, x1, z1, step = (float(v) for v in text.split(','))
    if not all(math.isfinite(v) for v in (x0, z0, x1, z1, step)) or step <= 0 or x1 < x0 or z1 < z0:
        raise ValueError(f'Bad grid "{text}": need x0,z0,x1,z1,step with x1 >= x0, z1 >= z0, step > 0')
    cols = int(math.floor((x1 - x0) / step + 1e-6)) + 1
    rows = int(math.floor((z1 - z0) / step + 1e-6)) + 1
    return x0, z0, x1, z1, step, cols, rows


def bands(rows, cols, samples=SURVEY_GRID_SAMPLES):
    """Row bands (first row, count) of at most `samples` grid points each."""
    per = max(1, samples // cols)
    return [(r, min(per, rows - r)) for r in range(0, rows, per)]


def tiles(x0, z0, x1, z1, side=SURVEY_TILE):
    """Tiles (x0, z0, x1, z1) of at most `side` metres covering the rectangle; neighbours share an edge, so a
    placement exactly on it is reported by both and removed again by `unique`."""
    nx = max(1, math.ceil((x1 - x0) / side))
    nz = max(1, math.ceil((z1 - z0) / side))
    return [(x0 + i * side, z0 + j * side, min(x1, x0 + (i + 1) * side), min(z1, z0 + (j + 1) * side))
            for j in range(nz) for i in range(nx)]


def unique(blockers):
    seen = set()
    result = []
    for item in blockers:
        key = (item['profile'], item['x'], item['z'])
        if key not in seen:
            seen.add(key)
            result.append(item)
    return result


def fill(template, **values):
    for key, value in values.items():
        template = template.replace(f'__{key}__', value if isinstance(value, str) else (str(value) if isinstance(value, int) else number(value)))
    return template


def run_script(pid, source):
    return debug(pid, {'command': 'script.run', 'timeout_ms': 30000, 'source': source, 'mods': SURVEY_MODS})['value']


def probe_grid(pid, text, out):
    x0, z0, x1, z1, step, cols, rows = grid_spec(text)
    rect = dict(X0=x0, Z0=z0, X1=x1, Z1=z1)
    result = run_script(pid, fill(SURVEY_META, **rect))
    result['spaces'] = {
        'terrain_local': 'TerrainSession-local metres; grids, blockers and footprints are in this space',
        'content_local': 'LocationContent-local: Transform.Position of a location3d object without Parent '
                         '= terrain_to_content.origin + sum(basis_columns[i] * terrain_local[i]); '
                         'with an identity basis that is terrain_local + terrain_origin_in_content',
    }
    result['grid'] = {'origin': [x0, z0], 'step': step, 'size': [cols, rows],
                      'order': 'row-major: grid[r][c] is at x = x0 + c*step, z = z0 + r*step'}
    layers = {name: [] for name in ('heights', 'trail', 'wear', 'tread', 'water')}
    for row0, count in bands(rows, cols):
        band = run_script(pid, fill(SURVEY_GRID, X0=x0, Z0=z0, STEP=step, COLS=cols, ROW0=row0, ROWS=count))
        for name in layers:
            layers[name] += band[name]
    result.update(layers)
    result['layers'] = {
        'heights': 'TerrainData.Sample(x, z), metres',
        'trail': 'authored trail mask 0..1 (TerrainBiomeRaster.Trail)',
        'wear': 'cover area wear 0..1 (max TerrainCoverArea.Wear of footprints, yards and paths), stamped into the drawn trail mask',
        'tread': 'drawn trail = smoothstep(0.47, 1, max(trail, wear)) * trail_surface_strength, as surface.gdshader',
        'water': 'baked open-water exclusion > 0.5, or inside a location water body below its level',
        'blockers': 'placements of every scatter profile that is not ground cover, generated by the runtime placement '
                    'code for the whole rectangle (also where cells are not realised yet); radius and height from the '
                    'model bounds (null before the model loads), trunk_radius = scaled trunk collision radius',
    }
    blockers = []
    for tx0, tz0, tx1, tz1 in tiles(x0, z0, x1, z1):
        blockers += run_script(pid, fill(SURVEY_COVER, X0=tx0, Z0=tz0, X1=tx1, Z1=tz1))
    result['blockers'] = unique(blockers)
    out.parent.mkdir(parents=True, exist_ok=True)
    out.write_text(json.dumps(result, ensure_ascii=False, separators=(',', ':')), encoding='utf-8')
    return {'out': str(out), 'grid': [cols, rows], 'blockers': len(result['blockers']), 'objects': len(result['objects']),
            'footprints': len(result['footprints']), 'yards': len(result['yards']), 'paths': len(result['paths']),
            'water_points': sum(sum(1 for v in row if v) for row in result['water'])}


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
    p.add_argument('--probe', help='Only print terrain heights at "x,z;x,z" (terrain-local metres) and exit')
    p.add_argument('--probe-grid', help='Only survey the terrain-local rectangle "x0,z0,x1,z1,step" into --probe-out and exit')
    p.add_argument('--probe-out', type=Path, help='JSON file written by --probe-grid')
    p.add_argument('--station', action='append', default=[], type=station,
                   help='Extra view "name:eyeX,eyeZ,eyeHeight:targetX,targetZ,targetHeight", selectable by --views')
    args = p.parse_args()
    if args.probe_grid and not args.probe_out:
        p.error('--probe-grid needs --probe-out')
    source = (HERE / 'examples/RainReview.cs.txt').read_text(encoding='utf-8').replace('__STATIONS__', ''.join(args.station))
    wait_ready(args.pid, 240)
    if args.probe:
        print(json.dumps(probe(args.pid, args.probe), ensure_ascii=False))
        return
    if args.probe_grid:
        print(json.dumps(probe_grid(args.pid, args.probe_grid, args.probe_out), ensure_ascii=False))
        return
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
