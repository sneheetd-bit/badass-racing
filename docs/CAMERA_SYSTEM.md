# Racing Camera System

The camera controller provides six selectable views and a temporary rear-view button:

1. **Chase** — standard smooth third-person camera; default for mobile driving.
2. **Close chase** — tighter follow camera for a closer, more aggressive perspective.
3. **Hood** — forward view from the bonnet.
4. **Bumper** — low front-bumper view.
5. **Cockpit** — driver-seat view using a cockpit mount.
6. **Cinematic orbit** — orbiting showcase view for garage, pre-race and replay moments.

A **rear-view hold** looks behind the car while the control is pressed, then returns to the selected camera when released.

## Unity setup

Assign the vehicle root to Target. Add child transforms for Hood Mount, Bumper Mount and Cockpit Mount, positioned at the intended camera locations and facing forward. Missing mounts use safe fallback offsets. Attach this controller to the active camera and wire UI buttons to the public methods:

- Cycle button: `CycleView()`
- Dedicated view buttons: `UseChaseView()`, `UseCloseChaseView()`, `UseHoodView()`, `UseBumperView()`, `UseCockpitView()`, `UseCinematicView()`
- Rear-view pointer down/up: `SetRearView(true/false)`

A dropdown or indexed selector can call `SetView(int)` using enum order 0–5. In the Unity Editor, C cycles views when editor keyboard cycling is enabled.

## Mobile performance and usability

Keep chase as the default. Avoid expensive camera post-processing on low-memory presets. Keep first-person mounts aligned with the car and ensure the cockpit dashboard does not block the road view. Camera changes should never alter vehicle physics or network state.