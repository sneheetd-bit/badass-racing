# BADASS RACING

**A mobile-first 3D street and circuit racing game by Deshmukh and Sons Gaming World.**

Badass Racing is being developed for Android, with satisfying arcade-simulation driving, drifting, competitive circuits and private offline races over local Wi-Fi or a phone hotspot.

## Project status

**Milestone 0 — foundation in progress.** This repository contains the initial engineering plan and reusable Unity C# gameplay scripts. It is not yet a complete Unity project, playable APK, or verified multiplayer build.

## Target platform

- Android first; desktop Unity Editor support for development and testing.
- Unity 2022.3 LTS baseline (confirm installed editor version before creating the Unity project).
- C# gameplay code.
- Scalable quality settings for entry-level and mid-range Android devices, including phones with 4 GB RAM.

## Planned core experience

- Tunable arcade-simulation car handling, braking, handbrake drifting and nitro.
- Selectable chase, hood, bumper, cockpit and cinematic orbit camera views.
- Circuit racing with countdown, checkpoints, laps, positions and results.
- Private LAN rooms for **2–24 racers**, with host-selected capacity, over the same Wi-Fi network or phone hotspot. No internet server is required for local racing.
- Host-authoritative race state and real-time vehicle synchronization.
- Multiple vehicles, paint/customization and professional circuit environments.
- Optional online account services for cloud-saved progression and leaderboards. Offline LAN racing must remain usable without signing in.

The 24-player room limit is a design target inspired by full-grid circuit racing. Actual performance at each quality level must be profiled on real devices; lower-end phones may need reduced remote-car detail and effects.

## Repository layout

```text
Assets/
  Scripts/
    Camera/       # Selectable racing camera controller
    Input/        # Mobile control bridge
    Multiplayer/  # Private room capacity rules
    Race/         # Race state and lap progression
    Vehicle/      # Vehicle physics controller
docs/             # Design, camera, multiplayer and development plans
```

## Development principles

1. Build a fun, stable single-player driving loop before adding multiplayer complexity.
2. Keep `main` stable; active work happens on `dev`.
3. Keep LAN multiplayer local-first. Do not make a local race depend on cloud services.
4. Use host-authoritative race state and validate incoming player data.
5. Profile on real Android devices and provide scalable graphics settings.
6. Use original or properly licensed cars, tracks, audio and visual assets. Do not copy Need for Speed assets or branding.

## Getting started

Open this repository in a Unity 2022.3 LTS project after the Unity project shell and required scenes have been created. Add scripts under `Assets/Scripts` to the corresponding GameObjects and configure their Inspector references. See [the roadmap](docs/ROADMAP.md), [camera guide](docs/CAMERA_SYSTEM.md) and [LAN architecture](docs/MULTIPLAYER_ARCHITECTURE.md).

## Important

The scripts and plans are an initial foundation, not a claim that the game is complete or tested. Unity compilation, scene setup, device profiling, LAN testing and APK signing are still required.