# Development Roadmap

## M0 — Repository and engineering foundation
- [x] Create dedicated public repository.
- [x] Keep work isolated on `dev`.
- [x] Add initial design brief and Unity gameplay scripts.
- [x] Add selectable racing camera controller.
- [x] Add private room capacity rules (2–24 racers).
- [x] Document LAN architecture and camera setup.
- [ ] Create and commit the Unity project shell, package manifest and project settings.
- [ ] Add a test scene and configure a four-wheel vehicle prefab.

## M1 — First playable driving prototype
- [ ] Configure a vehicle Rigidbody and four WheelColliders.
- [ ] Tune acceleration, steering, braking, grip and handbrake drift.
- [ ] Wire chase, hood, bumper, cockpit and cinematic camera views to the mobile UI.
- [ ] Build a greybox circuit with ordered checkpoints.
- [ ] Verify lap counting and race finish flow in Unity Editor.

## M2 — Android prototype
- [ ] Configure Android build settings and app identity.
- [ ] Add scalable quality presets and safe defaults for mobile.
- [ ] Build and install a development APK.
- [ ] Profile frame rate, memory, heat and input latency on real devices.

## M3 — Offline LAN multiplayer
- [ ] Create/join private rooms over local Wi-Fi/hotspot.
- [ ] Enforce host-selected room capacity from 2 up to 24 racers.
- [ ] Add host discovery and lobby readiness.
- [ ] Synchronize player inputs and vehicle snapshots with interpolation.
- [ ] Make the host authoritative for countdown, checkpoints, laps, positions and results.
- [ ] Handle disconnects, late joins, packet loss and host departure.
- [ ] Profile 2, 8, 16 and 24 racers for frame time, memory and bandwidth.
- [ ] Test with physical Android phones with mobile data disabled.

## M4 — Content and progression
- [ ] Add original/licensed vehicles and professional circuit environments.
- [ ] Add garage, paint and cosmetic customization.
- [ ] Add local profile and race history.
- [ ] Add optional email authentication, cloud saves and online leaderboards.

## M5 — Release readiness
- [ ] Device compatibility and performance matrix.
- [ ] Security, privacy and network abuse review.
- [ ] Accessibility and control settings.
- [ ] Store assets, privacy disclosures and release signing.
- [ ] Final APK/AAB validation and release checklist.

## Definition of done

A milestone is complete only when its acceptance checks pass and the result is documented. Source code being present in GitHub does not mean the game has been compiled, built or tested.