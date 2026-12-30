# Racing Camera System

The vehicle camera supports five selectable views:

1. **Chase** — smooth third-person follow camera; default for mobile driving.
2. **Hood** — forward view from the bonnet.
3. **Bumper** — low front-bumper view.
4. **Cockpit** — driver-seat view using a vehicle mount.
5. **Cinematic Orbit** — orbiting showcase camera for garage/replay moments.

Assign the vehicle target and optional hood, bumper and cockpit mount transforms in the Inspector. Missing mounts use fallback offsets. Connect a mobile camera button to CycleView(), or call SetView() for a specific view. The editor-only C key cycles views during development.

Camera mounts should be children of the vehicle and aligned to the intended forward direction. Keep cockpit geometry simple on low-memory Android quality presets. A replay camera and free-look controls can be added after the first playable milestone.