"""Exercise live development commands against one disposable copy of the game."""

import argparse
import json
import os
from pathlib import Path
import struct
import subprocess
import sys
import tempfile
import time
import zlib

CLIENT = Path(__file__).resolve().parents[1] / "DebugClient" / "dev_control.py"
sys.path.insert(0, str(CLIENT.parent))
from dev_control import PipeUnavailable, request

MOD = "test_development_control"
# One generated file per entity: the probe's typed commands, their contracts and the state they share.
# VALUE, EXTRA and TRANSFER_VERSION are replaced by write_probe.
SOURCES = {
    "ProbeState.cs": """using Godot;

/// <summary>Cross-call owner of the probe's runtime state; command instances stay stateless.</summary>
public static class ProbeState
{
    /// <summary>The value saved by checkpoints; 0 in a fresh assembly.</summary>
    public static int Value;

    /// <summary>Makes the next checkpoint save fail.</summary>
    public static bool FailSave;

    /// <summary>The probe texture, resolved once so assets.refresh can be shown to update it in place.</summary>
    public static Texture2D Texture;
}
""",
    "ProbeSaveable.cs": """using System;
using System.Collections.Generic;
using Cthangover.Core.Events;
using Cthangover.Core.Mods;
using Cthangover.Core.Mods.HotReload;
using Cthangover.Core.Scenes;
using Godot;

[assembly: System.Reflection.AssemblyMetadata(ModLiveSceneTransfer.VersionKey, TRANSFER_VERSION)]

/// <summary>Saves the probe state and, during a live scene transfer, the checkpoint scene's camera values.</summary>
public sealed class ProbeSaveable : IModSaveable
{
    private List<float> restoredSceneProbe;

    public void OnSave(ModSlot slot)
    {
        if (ProbeState.FailSave)
            throw new InvalidOperationException("checkpoint probe save failure");
        var data = new DataBlob();
        data.WriteJson(ProbeState.Value);
        slot.Data["state"] = data;
        if (ModLiveSceneTransfer.IsTransferring)
        {
            var scene = ((SceneTree)Engine.GetMainLoop()).CurrentScene;
            if (scene?.GetNodeOrNull<Node3D>("CheckpointScene") is { } live)
            {
                var probe = new DataBlob();
                probe.WriteJson(ProbeScene.Values(live));
                slot.Data["scene_probe"] = probe;
            }
        }
    }

    public void OnLoadVoid(ModSlot slot)
    {
        ProbeState.Value = slot.Data["state"].ReadJson<int>();
        if (ModLiveSceneTransfer.IsTransferring && slot.Data.TryGetValue("scene_probe", out var probe))
        {
            restoredSceneProbe = probe.ReadJson<List<float>>();
            ModEventBus.Subscribe<SceneEnteredEvent>(RestoreSceneProbe, modId: slot.Metadata.ModId);
        }
    }

    private void RestoreSceneProbe(SceneEnteredEvent scene)
    {
        ModEventBus.Unsubscribe<SceneEnteredEvent>(RestoreSceneProbe);
        ProbeScene.Apply(ProbeScene.Attach(scene.Root), restoredSceneProbe);
        restoredSceneProbe = null;
    }
}
""",
    "ProbeScene.cs": """using System;
using System.Collections.Generic;
using Cthangover.Core.Scenes;
using Godot;

/// <summary>Builds the checkpoint probe scene with the active assembly and reads or writes its camera values.</summary>
public static class ProbeScene
{
    public static float[] Values(Node3D scene)
    {
        var camera = scene.GetNode<Camera3D>("Camera");
        var position = camera.Position;
        return new[] { position.X, position.Y, position.Z, camera.Fov, scene.GetNode<MeshInstance3D>("Terrain").Position.Y };
    }

    public static Node3D Attach(Node root)
    {
        var source = TscnScenes.LoadAndBuild("scenes/dev_control_checkpoint.tscn");
        if (source is not Node3D node || node.GetType().Assembly != typeof(ProbeScene).Assembly)
        {
            source?.Free();
            throw new InvalidOperationException("Could not build the checkpoint probe with the active assembly.");
        }
        root.AddChild(node);
        return node;
    }

    public static void Apply(Node3D node, IReadOnlyList<float> values)
    {
        var camera = node.GetNode<Camera3D>("Camera");
        camera.Position = new Vector3(values[0], values[1], values[2]);
        camera.Fov = values[3];
        node.GetNode<MeshInstance3D>("Terrain").Position = new Vector3(0, values[4], 0);
    }
}
""",
    "ProbeNoInput.cs": """/// <summary>Arguments of the probe commands that take none.</summary>
public sealed class ProbeNoInput
{
}
""",
    "ProbeRoutineInput.cs": """/// <summary>Arguments of the versioned routine; the CLI smoke passes both to prove --arg and --json-arg reach it typed.</summary>
public sealed class ProbeRoutineInput
{
    public string Label { get; init; }

    public int Repeat { get; init; } = 1;
}
""",
    "ProbeFailSaveInput.cs": """using System.Text.Json.Serialization;

/// <summary>Arguments of fail-save.</summary>
public sealed class ProbeFailSaveInput
{
    [JsonRequired]
    public bool Enabled { get; init; }
}
""",
    "ProbeAttachInput.cs": """/// <summary>Arguments of attach-scene-probe.</summary>
public sealed class ProbeAttachInput
{
    /// <summary>Moves the probe camera to known values after attaching it.</summary>
    public bool ChangeView { get; init; }
}
""",
    "ProbeLocale.cs": """/// <summary>Result of read-locale.</summary>
public sealed class ProbeLocale
{
    public string Language { get; init; }
    public string Label { get; init; }
    public string Obsolete { get; init; }
}
""",
    "ProbeSceneView.cs": """/// <summary>Result of read-scene-probe: native identities and camera values of the attached probe scene.</summary>
public sealed class ProbeSceneView
{
    public ulong Scene { get; init; }
    public ulong Camera { get; init; }
    public ulong Terrain { get; init; }
    public float[] Values { get; init; }
}
""",
    "ProbeTextureView.cs": """/// <summary>Result of texture.</summary>
public sealed class ProbeTextureView
{
    public ulong Id { get; init; }
    public int Width { get; init; }
    public float Red { get; init; }
}
""",
    "Probe.cs": """using System.Threading;
using System.Threading.Tasks;
using Cthangover.Core.Mods.HotReload;

/// <summary>The routine whose name and value change between reloads.</summary>
public sealed class ProbeRoutineCommand : ModDevelopmentCommand<ProbeRoutineInput, string>
{
    public override string Name => EXTRA;

    public override string Description => "Returns the value compiled into this version of the probe.";

    public override Task<string> ExecuteAsync(ProbeRoutineInput input, ModDevelopmentContext context, CancellationToken token)
        => Task.FromResult(VALUE);
}
""",
    "ProbeValueCommand.cs": """using System.Threading;
using System.Threading.Tasks;
using Cthangover.Core.Mods.HotReload;

/// <summary>Returns the value compiled into this version of the probe under a fixed name.</summary>
public sealed class ProbeValueCommand : ModDevelopmentCommand<ProbeNoInput, string>
{
    public override string Name => "probe";

    public override string Description => "Returns the value compiled into this version of the probe.";

    public override Task<string> ExecuteAsync(ProbeNoInput input, ModDevelopmentContext context, CancellationToken token)
        => Task.FromResult(VALUE);
}
""",
    "ProbeReadLocaleCommand.cs": """using System.Threading;
using System.Threading.Tasks;
using Cthangover.Core.Mods.HotReload;
using Godot;

/// <summary>Reads the probe's translated strings in the current locale.</summary>
public sealed class ProbeReadLocaleCommand : ModDevelopmentCommand<ProbeNoInput, ProbeLocale>
{
    public override string Name => "read-locale";

    public override string Description => "Returns the current locale and the probe's translated label and obsolete key.";

    public override Task<ProbeLocale> ExecuteAsync(ProbeNoInput input, ModDevelopmentContext context, CancellationToken token)
        => Task.FromResult(new ProbeLocale
        {
            Language = TranslationServer.GetLocale(),
            Label = TranslationServer.Translate("dev_control_probe_label").ToString(),
            Obsolete = TranslationServer.Translate("dev_control_probe_obsolete").ToString()
        });
}
""",
    "ProbeSavePlayerSlotCommand.cs": """using System.Threading;
using System.Threading.Tasks;
using Cthangover.Core.Mods.HotReload;
using Cthangover.Core.Settings;

/// <summary>Saves the manual player slot with state 1, then sets the live state to 42.</summary>
public sealed class ProbeSavePlayerSlotCommand : ModDevelopmentCommand<ProbeNoInput, string>
{
    public override string Name => "save-player-slot";

    public override string Description => "Saves the manual slot with state 1 and leaves the live state at 42; returns the slot name.";

    public override Task<string> ExecuteAsync(ProbeNoInput input, ModDevelopmentContext context, CancellationToken token)
    {
        ProbeState.Value = 1;
        SaveService.Save("manual");
        ProbeState.Value = 42;
        context.MarkChanged();
        return Task.FromResult("manual");
    }
}
""",
    "ProbeFailSaveCommand.cs": """using System.Threading;
using System.Threading.Tasks;
using Cthangover.Core.Mods.HotReload;

/// <summary>Makes later checkpoint saves of the probe fail (enabled) or succeed again.</summary>
public sealed class ProbeFailSaveCommand : ModDevelopmentCommand<ProbeFailSaveInput, bool>
{
    public override string Name => "fail-save";

    public override string Description => "Makes the probe's checkpoint save throw while enabled is true; returns enabled.";

    public override Task<bool> ExecuteAsync(ProbeFailSaveInput input, ModDevelopmentContext context, CancellationToken token)
    {
        ProbeState.FailSave = input.Enabled;
        context.MarkChanged();
        return Task.FromResult(input.Enabled);
    }
}
""",
    "ProbeReadStateCommand.cs": """using System.Threading;
using System.Threading.Tasks;
using Cthangover.Core.Mods.HotReload;

/// <summary>Reads the probe state a checkpoint saves and restores.</summary>
public sealed class ProbeReadStateCommand : ModDevelopmentCommand<ProbeNoInput, int>
{
    public override string Name => "read-state";

    public override string Description => "Returns the probe state saved by checkpoints.";

    public override Task<int> ExecuteAsync(ProbeNoInput input, ModDevelopmentContext context, CancellationToken token)
        => Task.FromResult(ProbeState.Value);
}
""",
    "ProbeAttachSceneCommand.cs": """using System.Threading;
using System.Threading.Tasks;
using Cthangover.Core.Mods.HotReload;

/// <summary>Adds the checkpoint probe scene to the current scene, optionally with known camera values.</summary>
public sealed class ProbeAttachSceneCommand : ModDevelopmentCommand<ProbeAttachInput, bool>
{
    public override string Name => "attach-scene-probe";

    public override string Description => "Adds the checkpoint probe scene to the current scene; change_view moves its camera to known values.";

    public override Task<bool> ExecuteAsync(ProbeAttachInput input, ModDevelopmentContext context, CancellationToken token)
    {
        var node = ProbeScene.Attach(context.Tree.CurrentScene);
        if (input.ChangeView)
            ProbeScene.Apply(node, new[] { 1.25f, 3.75f, 8.5f, 51.5f, 2.25f });
        context.MarkChanged();
        return Task.FromResult(true);
    }
}
""",
    "ProbeReadSceneCommand.cs": """using System.Threading;
using System.Threading.Tasks;
using Cthangover.Core.Mods.HotReload;
using Godot;

/// <summary>Reads the attached probe scene, or null when the current scene has none.</summary>
public sealed class ProbeReadSceneCommand : ModDevelopmentCommand<ProbeNoInput, ProbeSceneView>
{
    public override string Name => "read-scene-probe";

    public override string Description => "Returns the attached probe scene's identities and camera values, or null.";

    public override Task<ProbeSceneView> ExecuteAsync(ProbeNoInput input, ModDevelopmentContext context, CancellationToken token)
    {
        var scene = context.Tree.CurrentScene;
        var node = scene.GetNodeOrNull<Node3D>("CheckpointScene");
        if (node == null)
            return Task.FromResult<ProbeSceneView>(null);
        return Task.FromResult(new ProbeSceneView
        {
            Scene = scene.GetInstanceId(),
            Camera = node.GetNode<Camera3D>("Camera").GetInstanceId(),
            Terrain = node.GetNode<MeshInstance3D>("Terrain").GetInstanceId(),
            Values = ProbeScene.Values(node)
        });
    }
}
""",
    "ProbeBuildSceneCommand.cs": """using System.Threading;
using System.Threading.Tasks;
using Cthangover.Core.Mods.HotReload;
using Cthangover.Core.Scenes;

/// <summary>Builds the checkpoint scene once and reports whether its script came from the active assembly.</summary>
public sealed class ProbeBuildSceneCommand : ModDevelopmentCommand<ProbeNoInput, bool>
{
    public override string Name => "build-scene";

    public override string Description => "Builds and frees the checkpoint scene; true when its script type belongs to the active probe assembly.";

    public override Task<bool> ExecuteAsync(ProbeNoInput input, ModDevelopmentContext context, CancellationToken token)
    {
        var node = TscnScenes.LoadAndBuild("scenes/dev_control_checkpoint.tscn");
        try
        {
            return Task.FromResult(node?.GetType().Assembly == typeof(ProbeBuildSceneCommand).Assembly);
        }
        finally
        {
            node?.Free();
        }
    }
}
""",
    "ProbeFinishCommand.cs": """using System.Threading;
using System.Threading.Tasks;
using Cthangover.Core.Bootstrap;
using Cthangover.Core.Mods.HotReload;
using Godot;

/// <summary>Quits the game half a second after replying.</summary>
public sealed class ProbeFinishCommand : ModDevelopmentCommand<ProbeNoInput, bool>
{
    public override string Name => "finish";

    public override string Description => "Quits the game 0.5 s after the reply.";

    public override Task<bool> ExecuteAsync(ProbeNoInput input, ModDevelopmentContext context, CancellationToken token)
    {
        context.Tree.CreateTimer(0.5).Timeout += Stop;
        context.MarkChanged();
        return Task.FromResult(true);
    }

    private static void Stop() => ApplicationExit.Quit((SceneTree)Engine.GetMainLoop());
}
""",
    "ProbeTextureCommand.cs": """using System.Threading;
using System.Threading.Tasks;
using Cthangover.Core.Mods.HotReload;
using Cthangover.Core.Mods.Resolvers;

/// <summary>Reads the probe texture resolved once per assembly, to show assets.refresh updating it in place.</summary>
public sealed class ProbeTextureCommand : ModDevelopmentCommand<ProbeNoInput, ProbeTextureView>
{
    public override string Name => "texture";

    public override string Description => "Returns the instance id, width and first red value of the probe texture.";

    public override Task<ProbeTextureView> ExecuteAsync(ProbeNoInput input, ModDevelopmentContext context, CancellationToken token)
    {
        ProbeState.Texture ??= Textures.Resolve("cthangover_dev_probe");
        using var image = ProbeState.Texture.GetImage();
        return Task.FromResult(new ProbeTextureView
        {
            Id = ProbeState.Texture.GetInstanceId(),
            Width = ProbeState.Texture.GetWidth(),
            Red = image.GetPixel(0, 0).R
        });
    }
}
""",
}


def write_probe(path, value, extra, transfer_version="1"):
    """Writes every probe source next to path (src/Probe.cs holds the versioned routine)."""
    for name, source in SOURCES.items():
        source = source.replace("VALUE", json.dumps(value)).replace("EXTRA", json.dumps(extra))
        (path.parent / name).write_text(source.replace("TRANSFER_VERSION", json.dumps(transfer_version)), encoding="utf-8")


def write_locale(directory, version, include_obsolete=False):
    directory.mkdir(exist_ok=True)
    for language in ("en", "ru"):
        text = f"dev_control_probe_label={language}-{version}\n"
        if include_obsolete:
            text += f"dev_control_probe_obsolete={language}-obsolete\n"
        (directory / f"{language}.properties").write_text(text, encoding="utf-8")


def install_checkpoint_scene(fixture):
    (fixture / "scenes").mkdir()
    (fixture / "src/CheckpointScene.cs").write_text(
        "namespace DevelopmentProbe { public partial class CheckpointScene : Godot.Node3D { } }\n", encoding="utf-8"
    )
    (fixture / "scenes/dev_control_checkpoint.tscn").write_text(
        f'[gd_scene format=3]\n\n[ext_resource type="Script" path="res://mods/{MOD}/src/CheckpointScene.cs" id="1"]\n'
        '\n[sub_resource type="PlaneMesh" id="Plane"]\n'
        '\n[node name="CheckpointScene" type="Node3D"]\nscript = ExtResource("1")\n'
        '\n[node name="Camera" type="Camera3D" parent="."]\n'
        '\n[node name="Terrain" type="MeshInstance3D" parent="."]\nmesh = SubResource("Plane")\n',
        encoding="utf-8"
    )


def chunk(kind, data):
    return struct.pack(">I", len(data)) + kind + data + struct.pack(">I", zlib.crc32(kind + data))


def write_texture(path, width, red):
    pixels = bytes([red, 0, 100, 255]) * width
    contents = b"\x89PNG\r\n\x1a\n"
    contents += chunk(b"IHDR", struct.pack(">IIBBBBB", width, 1, 8, 6, 0, 0, 0))
    contents += chunk(b"IDAT", zlib.compress(b"\0" + pixels)) + chunk(b"IEND", b"")
    path.write_bytes(contents)


def command(process, name, accepted=True, **params):
    deadline = time.monotonic() + 120
    while True:
        try:
            answer = request(process.pid, {"command": name, **params})
            break
        except PipeUnavailable as error:
            if process.poll() is not None or time.monotonic() > deadline:
                raise RuntimeError(f"Cannot reach game for {name}: {error}") from error
            time.sleep(0.25)
    assert answer["ok"] == accepted, (name, answer)
    return answer.get("result")


def cli(process, *args, stdin=None, legacy=False, exit_code=0):
    target = str(process.pid) if legacy else f"--pid={process.pid}"
    run = subprocess.run(
        [sys.executable, "-X", "utf8", str(CLIENT), target, *args],
        input=stdin, encoding="utf-8", capture_output=True, timeout=30,
    )
    assert run.returncode == exit_code, (args, run.returncode, run.stdout, run.stderr)
    return json.loads(run.stdout).get("result") if run.stdout else None


def run(project, output, godot, checkpoint_only=False, locale_only=False):
    manifest = project / "config" / "mod_config.json"
    config = json.loads(manifest.read_text(encoding="utf-8"))
    assert config.get("development_control") is True, "Use an isolated copy with development_control enabled."
    fixture = project / "mods" / MOD
    assert not fixture.exists(), "The fixture needs a fresh project copy."
    with tempfile.TemporaryDirectory(prefix="cthangover-dev-profile-") as home, (output / "process.log").open("wb") as log:
        env = dict(os.environ, APPDATA=home, LOCALAPPDATA=home, XDG_DATA_HOME=home)
        process = subprocess.Popen(
            [godot, "--path", str(project), "--log-file", str(output / "godot.log"),
             "--", "--game=novel_template", "--new", "--no-hot-reload"],
            cwd=project, env=env, stdout=log, stderr=subprocess.STDOUT,
        )
        try:
            before = command(process, "status")
            deadline = time.monotonic() + 30
            while before["scene"] != "my_novel_town" and time.monotonic() < deadline:
                time.sleep(0.25)
                before = command(process, "status")
            assert before["scene"] == "my_novel_town" and MOD not in before["mods"], before
            assert cli(process, "status")["pid"] == process.pid
            assert cli(process, "-", legacy=True, stdin='{"command":"status"}')["pid"] == process.pid
            assert cli(process, "raw", stdin='{"command":"status"}')["pid"] == process.pid

            (fixture / "src").mkdir(parents=True)
            (fixture / "ui").mkdir()
            (fixture / "manifest.json").write_text(json.dumps({"id": MOD, "name": "Development probe", "version": "1.0.0",
                                                             "sources": ["src/*.cs"]}), encoding="utf-8")
            code = fixture / "src" / "Probe.cs"
            texture = fixture / "ui" / "cthangover_dev_probe.png"
            write_probe(code, "first", "old-routine")
            write_texture(texture, 1, 255)
            write_locale(fixture / "locale", "first", include_obsolete=True)
            if checkpoint_only:
                install_checkpoint_scene(fixture)

            attached = cli(process, "mod.attach", f"--mod={MOD}", "--checkpoint=false")
            assert attached["loaded"] == [MOD] and attached["unloaded"] == [] and attached["kept"], attached
            assert command(process, "old-routine", provider=MOD) == "first"
            initial_locale = command(process, "read-locale", provider=MOD)
            language = initial_locale["language"]
            assert initial_locale["label"] == f"{language}-first", initial_locale
            assert initial_locale["obsolete"] == f"{language}-obsolete", initial_locale

            if checkpoint_only:
                verify_checkpoint(process, before, code, Path(home))
                assert process.wait(timeout=15) == 0
                print("PASS development checkpoint", flush=True)
                return
            if locale_only:
                write_locale(fixture / "locale", "second")
                updated = cli(process, "mod.reload", f"--mod={MOD}", "--checkpoint=false")
                assert updated["applied"] and MOD in updated["kept"] and not updated["unloaded"], updated
                assert updated["leaked"] == [], updated
                updated_locale = assert_locale_after_reload(process, language)
                after = command(process, "status")
                assert after["scene_instance"] == before["scene_instance"] and before["pid"] == after["pid"]
                command(process, "finish", provider=MOD)
                assert process.wait(timeout=15) == 0
                evidence = dict(before=before, attached=attached, updated=updated, after=after,
                                initial_locale=initial_locale, updated_locale=updated_locale)
                (output / "result.json").write_text(json.dumps(evidence, indent=2), encoding="utf-8")
                print("PASS development locale", flush=True)
                return

            assert any(row["name"] == "old-routine" for row in cli(process, "commands", f"--mod={MOD}"))
            node = cli(process, "node.inspect", "--path=/root/SceneManager", "--field=currentSceneName",
                       "--field=isInitialized", "--property=name")
            assert node["fields"]["currentSceneName"] == "my_novel_town" and node["properties"]["name"] == "SceneManager", node
            assert node["fields"]["isInitialized"] is True, node
            runtime = cli(process, "runtime.inspect", "--mod=__core__")
            assert runtime["state"] and runtime["pid"] == process.pid, runtime

            old_image = command(process, "texture", provider=MOD)
            write_texture(texture, 2, 0)
            asset = cli(process, "assets.refresh", f"--mod={MOD}", "--path=ui/cthangover_dev_probe.png")
            new_image = command(process, "texture", provider=MOD)
            assert asset["live_textures"] == 1 and old_image["id"] == new_image["id"], (asset, old_image, new_image)
            assert old_image["width"] == 1 and new_image["width"] == 2 and old_image["red"] == 1 and new_image["red"] == 0

            write_probe(code, "second", "new-routine")
            write_locale(fixture / "locale", "second")
            cli(process, "mod.reload", f"--mod={MOD}", "--checkpoint=maybe", exit_code=2)
            updated = cli(process, "mod.reload", f"--mod={MOD}", "--checkpoint=false")
            assert updated["loaded"] == [MOD] and updated["unloaded"] == [MOD] and updated["leaked"] == [], updated
            updated_locale = assert_locale_after_reload(process, language)
            assert cli(process, "invoke", f"--provider={MOD}", "--command=new-routine",
                       "--arg=label=probe", "--json-arg=repeat=2") == "second"
            command(process, "old-routine", accepted=False, provider=MOD)
            code.write_text("this is not a valid program", encoding="utf-8")
            rejected = cli(process, "mod.reload", f"--mod={MOD}", exit_code=1)
            assert not rejected["applied"] and rejected["errors"], rejected
            assert command(process, "new-routine", provider=MOD) == "second"
            after = command(process, "status")
            assert after["scene_instance"] == before["scene_instance"] and before["pid"] == after["pid"]

            cli(process, "scene.switch", "--scene=my_novel_home")
            deadline = time.monotonic() + 15
            while time.monotonic() < deadline:
                switched = command(process, "status")
                if switched["scene"] == "my_novel_home":
                    break
                time.sleep(0.1)
            assert switched["scene"] == "my_novel_home" and before["pid"] == switched["pid"], switched
            command(process, "finish", provider=MOD)
            assert process.wait(timeout=15) == 0
            evidence = dict(before=before, attached=attached, updated=updated, rejected=rejected, inspected=node,
                            before_texture=old_image, after_texture=new_image, initial_locale=initial_locale,
                            updated_locale=updated_locale, after=after, switched=switched)
            (output / "result.json").write_text(json.dumps(evidence, indent=2), encoding="utf-8")
            print("PASS development control", flush=True)
        finally:
            if process.poll() is None:
                process.kill()
                process.wait(timeout=10)


def assert_locale_after_reload(process, language):
    locale = command(process, "read-locale", provider=MOD)
    assert locale == {"language": language, "label": f"{language}-second",
                      "obsolete": "dev_control_probe_obsolete"}, locale
    return locale


def verify_checkpoint(process, before, code, home):
    assert command(process, "build-scene", provider=MOD) is True
    command(process, "save-player-slot", provider=MOD)
    session = next(home.rglob("last_session.json"))
    continue_entry = session.read_bytes()
    saves = next(home.rglob("manual.json")).parent
    assert json.loads(continue_entry)["FileName"] == "manual"

    write_probe(code, "checkpoint", "checkpoint-routine")
    command(process, "fail-save", provider=MOD, enabled=True)
    rejected = request(process.pid, {"command": "mod.reload", "mod": MOD, "checkpoint": True})
    assert not rejected["ok"] and "checkpoint probe save failure" in json.dumps(rejected), rejected
    assert command(process, "old-routine", provider=MOD) == "first"
    assert command(process, "status")["scene_instance"] == before["scene_instance"]
    assert command(process, "read-state", provider=MOD) == 42
    assert not list(saves.glob("__hot_reload*"))

    command(process, "fail-save", provider=MOD, enabled=False)
    parked_saves = saves.with_name("parked-saves")
    saves.rename(parked_saves)
    try:
        saves.touch()
        rejected = request(process.pid, {"command": "mod.reload", "mod": MOD, "checkpoint": True})
        assert not rejected["ok"] and "Could not create hot reload checkpoint" in json.dumps(rejected), rejected
        assert command(process, "status")["scene_instance"] == before["scene_instance"]
    finally:
        saves.unlink(missing_ok=True)
        parked_saves.rename(saves)

    saved = cli(process, "mod.reload", f"--mod={MOD}", "--checkpoint")
    assert saved["applied"] and saved["leaked"] == [] and saved["loaded"] == [MOD], saved
    deadline = time.monotonic() + 15
    while time.monotonic() < deadline:
        status = command(process, "status")
        if status["scene_instance"] != before["scene_instance"] and status["scene"] == before["scene"]:
            break
        time.sleep(0.1)
    else:
        raise RuntimeError("The reloaded gameplay scene did not become active.")
    assert status["pid"] == before["pid"]
    assert command(process, "checkpoint-routine", provider=MOD) == "checkpoint"
    assert command(process, "build-scene", provider=MOD) is True
    assert command(process, "read-state", provider=MOD) == 42
    assert session.read_bytes() == continue_entry
    assert not list(saves.glob("__hot_reload*"))
    restored = verify_transfer(process, status, code, saves, session, continue_entry)
    verify_discard(process, restored, code, saves, session, continue_entry)
    command(process, "finish", provider=MOD)


def verify_transfer(process, before, code, saves, session, continue_entry):
    assert command(process, "attach-scene-probe", provider=MOD, change_view=True) is True
    view = command(process, "read-scene-probe", provider=MOD)
    write_probe(code, "incompatible-runtime", "transfer-routine", transfer_version="2")
    rejected = request(process.pid, {"command": "mod.reload", "mod": MOD, "transfer_live_state": True})
    assert not rejected["ok"] and "incompatible" in json.dumps(rejected), rejected
    assert command(process, "status")["scene_instance"] == before["scene_instance"]
    assert command(process, "read-scene-probe", provider=MOD) == view
    assert command(process, "read-state", provider=MOD) == 42

    write_probe(code, "transferred-runtime", "transfer-routine")
    applied = cli(process, "mod.reload", f"--mod={MOD}", "--transfer-live-state")
    assert applied["applied"] and not applied["leaked"], applied
    assert MOD in applied["transferred_state_owners"], applied
    status = wait_for_reload_scene(process, before)
    deadline = time.monotonic() + 5
    while (recovered := command(process, "read-scene-probe", provider=MOD)) is None and time.monotonic() < deadline:
        time.sleep(0.1)
    assert recovered is not None, "The replacement did not restore its scene probe."
    assert recovered["values"] == view["values"]
    assert all(recovered[field] != view[field] for field in ("scene", "camera", "terrain"))
    assert command(process, "transfer-routine", provider=MOD) == "transferred-runtime"
    assert command(process, "read-state", provider=MOD) == 42
    assert session.read_bytes() == continue_entry
    assert not list(saves.glob("__hot_reload*"))
    assert not list(saves.glob("__live_reload*"))
    return status


def verify_discard(process, before, code, saves, session, continue_entry):
    flag = "destroy_unsaved_data_and_accept_loss"
    write_probe(code, "new-runtime", "discard-routine")
    for args in ({}, {flag: False}, {flag: "true"}, {flag: True, "checkpoint": True}):
        rejected = request(process.pid, {"command": "mod.reload", "mod": MOD, **args})
        assert not rejected["ok"], rejected
        assert command(process, "status")["scene_instance"] == before["scene_instance"]
        assert command(process, "read-state", provider=MOD) == 42

    # This process has an isolated profile created solely for the test.
    accepted = cli(process, "mod.reload", f"--mod={MOD}", "--destroy-unsaved-data-and-accept-loss")
    assert accepted["applied"] and not accepted["leaked"], accepted
    assert accepted["lost"] and before["scene"] in accepted["lost"][0], accepted
    wait_for_reload_scene(process, before)
    assert command(process, "discard-routine", provider=MOD) == "new-runtime"
    assert command(process, "read-state", provider=MOD) == 0
    assert session.read_bytes() == continue_entry
    assert not list(saves.glob("__hot_reload*"))


def wait_for_reload_scene(process, before):
    deadline = time.monotonic() + 15
    while time.monotonic() < deadline:
        status = command(process, "status")
        if status["scene_instance"] != before["scene_instance"] and status["scene"] == before["scene"]:
            break
        time.sleep(0.1)
    else:
        raise RuntimeError("The scene did not restart after the reload.")
    assert status["pid"] == before["pid"]
    return status


if __name__ == "__main__":
    parser = argparse.ArgumentParser(description=__doc__)
    parser.add_argument("--project", type=Path, required=True)
    parser.add_argument("--output", type=Path, required=True)
    parser.add_argument("--godot", default=os.environ.get("GODOT_BIN", "godot"))
    mode = parser.add_mutually_exclusive_group()
    mode.add_argument("--checkpoint-only", action="store_true")
    mode.add_argument("--locale-only", action="store_true")
    args = parser.parse_args()
    args.output.mkdir(parents=True, exist_ok=True)
    run(args.project.resolve(), args.output.resolve(), args.godot, args.checkpoint_only, args.locale_only)
