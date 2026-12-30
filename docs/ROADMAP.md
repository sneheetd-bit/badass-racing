# Development Roadmap

## M0 — Repository and Unity foundation
- [x] Create dedicated public repository and isolate work on `dev`.
- [x] Add game design, camera and LAN architecture.
- [x] Add vehicle, race, camera and touch-input scripts.
- [x] Add Unity project shell, package manifest and Android player identity.
- [x] Add a runtime-generated greybox prototype scene, oval track, test car and touch HUD.
- [ ] Import in Unity 2022.3 LTS and resolve any editor/compiler issues.
- [ ] Verify scene play mode and tune WheelCollider setup.

## M1 — First playable driving prototype
- [ ] Verify acceleration, steering, braking, reverse and handbrake drift.
- [ ] Verify chase, close chase, hood, bumper, cockpit, cinematic and rear-view controls.
- [ ] Improve track boundaries, checkpoint visuals, HUD feedback and race results.
- [ ] Add basic audio, vehicle feedback and quality presets.
- [ ] Confirm a complete lap and finish flow in Unity Editor.

## M2 — Android prototype
- [ ] Configure Android build settings and app identity.
- [ ] Add scalable quality settings for 4 GB RAM devices.
- [ ] Build and install a development APK.
- [ ] Profile frame rate, memory, heat and input latency on real devices.

## M3 — Offline LAN multiplayer
- [ ] Create/join private rooms over local Wi-Fi/hotspot.
- [ ] Enforce host-selected room capacity from 2 up to 24 racers.
- [ ] Add host discovery, room codes and lobby readiness.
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
- [ ] Security, privacy, network abuse and account review.
- [ ] Accessibility and control settings.
- [ ] Store assets, privacy disclosures and release signing.
- [ ] Final APK/AAB validation and release checklist.

## Definition of done

A milestone is complete only when its acceptance checks pass. Source code being present in GitHub does not mean the game has been compiled, built or tested.
