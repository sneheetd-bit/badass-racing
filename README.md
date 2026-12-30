# BADASS RACING

**A mobile-first 3D street and circuit racing game by Deshmukh and Sons Gaming World.**

Badass Racing is being developed for Android, with arcade-simulation driving, drifting, competitive circuits and private offline races over local Wi-Fi or a phone hotspot.

## Current project state

The repository now includes a Unity project shell targeting **Unity 2022.3 LTS**, an initial greybox prototype scene, runtime-generated test car and oval circuit, mobile touch controls, a switchable racing camera, and the first race/checkpoint logic. These files have not yet been imported or compiled in the Unity Editor; treat this as an unverified development foundation, not a tested APK.

## Open the project

1. Install Unity 2022.3 LTS with Android Build Support, Android SDK & NDK tools, and OpenJDK.
2. Clone this repository and switch to the `dev` branch.
3. Open the repository root in Unity Hub.
4. Open `Assets/Scenes/Prototype.unity` and press Play.
5. For an Android build, select Android in Build Settings and build the included Prototype scene.

The prototype generates a simple oval circuit and primitive test car at runtime. It is intended to validate the gameplay loop and touch input before replacing greybox content with authored models, materials, sound and track art.

## Planned core experience

- Tunable arcade-simulation car handling, braking, handbrake drifting and nitro.
- Six camera views: chase, close chase, hood, bumper, cockpit and cinematic orbit, plus a temporary rear-view control.
- Circuit racing with countdown, checkpoints, laps, positions and results.
- Private LAN rooms for **2–24 racers including the host**, with host-selected capacity, over the same Wi-Fi network or phone hotspot.
- Host-authoritative race state and real-time vehicle synchronization.
- Multiple vehicles, customization and professional circuit environments.
- Optional online account services for cloud-saved progression and leaderboards. Offline LAN racing must remain usable without signing in.

The 24-player room limit is a design target. Actual performance must be profiled on real devices; low-memory phones may need reduced remote-car detail and effects.

## Repository layout

```text
Assets/
  Scenes/Prototype.unity
  Scripts/
    Bootstrap/ (runtime prototype setup)
    Camera/
    Input/
    Multiplayer/
    Prototype/
    Race/
    Vehicle/
Packages/manifest.json
ProjectSettings/
docs/
```

## Development principles

1. Build and profile a stable driving loop before adding multiplayer complexity.
2. Keep `main` stable; active work happens on `dev`.
3. Keep LAN multiplayer local-first. Do not make local races depend on cloud services.
4. Use host-authoritative race state and validate incoming player data.
5. Profile on real Android devices and provide scalable graphics settings.
6. Use original or properly licensed cars, tracks, audio and visual assets.

## Important

The project shell and prototype scripts are an initial implementation. Unity import, compilation, scene execution, Android build, device profiling, LAN testing and APK signing still need to be performed. Do not treat source being present in GitHub as proof of a successful build.
