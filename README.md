# BADASS RACING

**A mobile-first 3D street and circuit racing game by Deshmukh and Sons Gaming World.**

Badass Racing is being developed for Android, with satisfying arcade-simulation driving, drift control, competitive circuits and private offline races over a local Wi-Fi network or phone hotspot.

## Project status

**Milestone 0 — foundation in progress.** This repository contains the initial engineering plan and reusable Unity C# gameplay scripts. It is not yet a complete Unity project, a playable APK, or a verified multiplayer build.

## Target platform

- Android first; desktop Unity Editor support for development and testing.
- Unity 2022.3 LTS baseline (confirm the installed editor version before creating the Unity project).
- C# gameplay code.
- Scalable quality settings for entry-level and mid-range Android devices, including phones with 4 GB RAM.

## Planned core experience

- Third-person chase camera and responsive car handling.
- Acceleration, braking, steering, handbrake drifting and nitro.
- Circuit racing with countdown, checkpoints, laps, positions and results.
- Private LAN rooms over the same Wi-Fi network or a phone hotspot, without requiring an internet server for the race itself.
- Multiple vehicles, paint/customization and track selection.
- Optional online account services for cloud-saved progression and leaderboards. Offline LAN racing must remain usable without signing in.

## Repository layout

```text
Assets/
  Scripts/
    Input/       # Mobile control bridge
    Race/        # Race state and lap progression
    Vehicle/     # Vehicle physics controller
docs/            # Design and development plans
```

## Development principles

1. Build a fun, stable single-player driving loop before adding multiplayer complexity.
2. Keep `main` stable; active work happens on `dev`.
3. Make LAN multiplayer local-first. Do not make the race depend on cloud services.
4. Use host-authoritative race state and validate incoming player data.
5. Profile on real Android devices and provide scalable graphics settings.
6. Use original or properly licensed cars, tracks, audio and visual assets. Do not copy Need for Speed assets or branding.

## Getting started

Open this repository in a Unity 2022.3 LTS project after the Unity project shell and required scenes have been created. Add the scripts under `Assets/Scripts` to the corresponding GameObjects and configure their Inspector references. See [the roadmap](docs/ROADMAP.md) before attempting an Android build.

## Important

The scripts and plans here are an initial foundation, not a claim that the game is complete or tested. Unity compilation, scene setup, device profiling, LAN testing and APK signing are still required.
