#!/usr/bin/env python3
"""Fast structural checks for the Badass Racing Unity repository.

This does not compile C# or replace opening the project in Unity Editor.
"""
import json
import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
errors = []

def require(condition, message):
    if not condition:
        errors.append(message)

version_file = ROOT / "ProjectSettings/ProjectVersion.txt"
require(version_file.is_file(), "Missing ProjectSettings/ProjectVersion.txt")
if version_file.is_file():
    require("2022.3" in version_file.read_text(encoding="utf-8"),
            "Project baseline should be Unity 2022.3 LTS")

manifest_file = ROOT / "Packages/manifest.json"
require(manifest_file.is_file(), "Missing Packages/manifest.json")
if manifest_file.is_file():
    try:
        manifest = json.loads(manifest_file.read_text(encoding="utf-8"))
        require("com.unity.ugui" in manifest.get("dependencies", {}),
                "Unity UI package is required by the prototype HUD")
    except json.JSONDecodeError as exc:
        errors.append(f"Packages/manifest.json is invalid JSON: {exc}")

scene = ROOT / "Assets/Scenes/Prototype.unity"
scene_meta = ROOT / "Assets/Scenes/Prototype.unity.meta"
build_settings = ROOT / "ProjectSettings/EditorBuildSettings.asset"
require(scene.is_file(), "Missing prototype scene")
require(scene_meta.is_file(), "Missing prototype scene metadata")
require(build_settings.is_file(), "Missing EditorBuildSettings.asset")

if scene.is_file() and scene_meta.is_file() and build_settings.is_file():
    scene_guid_match = re.search(r"^guid: ([0-9a-f]{32})$", scene_meta.read_text(encoding="utf-8"), re.M)
    build_text = build_settings.read_text(encoding="utf-8")
    require(scene_guid_match is not None, "Prototype scene metadata has no valid GUID")
    if scene_guid_match:
        require(scene_guid_match.group(1) in build_text,
                "Build settings do not reference the prototype scene GUID")
    require("Assets/Scenes/Prototype.unity" in build_text,
            "Prototype scene is not enabled in build settings")

# Every C# source file must have stable Unity metadata.
scripts = list((ROOT / "Assets/Scripts").rglob("*.cs"))
require(bool(scripts), "No C# scripts found")
for script in scripts:
    meta = Path(str(script) + ".meta")
    require(meta.is_file(), f"Missing Unity metadata: {meta.relative_to(ROOT)}")

# Confirm that the scene's bootstrap reference resolves to the intended script.
if scene.is_file():
    scene_text = scene.read_text(encoding="utf-8")
    bootstrap_meta = ROOT / "Assets/Scripts/Prototype/PrototypeBootstrap.cs.meta"
    if bootstrap_meta.is_file():
        match = re.search(r"^guid: ([0-9a-f]{32})$", bootstrap_meta.read_text(encoding="utf-8"), re.M)
        require(match is not None, "Bootstrap metadata has no valid GUID")
        if match:
            require(match.group(1) in scene_text,
                    "Prototype scene does not reference PrototypeBootstrap")

room_rules = ROOT / "Assets/Scripts/Multiplayer/PrivateRoomSettings.cs"
camera_script = ROOT / "Assets/Scripts/Camera/RacingCameraController.cs"
if room_rules.is_file():
    text = room_rules.read_text(encoding="utf-8")
    require("MaximumPlayers = 24" in text, "Private room maximum must remain 24")
if camera_script.is_file():
    text = camera_script.read_text(encoding="utf-8")
    for view in ("Chase", "CloseChase", "Hood", "Bumper", "Cockpit", "CinematicOrbit"):
        require(view in text, f"Missing camera view: {view}")

if errors:
    print("Badass Racing project validation failed:")
    for error in errors:
        print(f" - {error}")
    sys.exit(1)

print(f"Project structure checks passed ({len(scripts)} C# scripts).")
print("Note: Unity Editor compilation and Android builds still require a Unity-capable runner.")
