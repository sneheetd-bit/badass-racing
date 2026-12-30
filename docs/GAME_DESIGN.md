# Badass Racing — Game Design Brief

## Product identity

- **Working title:** Badass Racing
- **Studio label:** Deshmukh and Sons Gaming World
- **Audience:** Players around 18–20, while keeping the game accessible to a wider audience.
- **Presentation:** Modern, clean, colorful racing presentation with readable mobile UI.
- **Platform priority:** Android phones.

## Experience pillars

### Driving feel
The car should feel responsive and weighty rather than behaving like a frictionless object. Steering response, grip, braking, handbrake rotation and nitro acceleration should be tunable per vehicle.

### Competitive racing
A race needs a clear start countdown, ordered checkpoints, lap tracking, position, finish state and results. A player must not be able to skip a checkpoint and still complete a valid lap.

### Play together offline
Players on the same Wi-Fi network or phone hotspot should be able to create or join a private room. The host coordinates the race. Internet connectivity must not be required for local race discovery, joining or gameplay.

### Phone-friendly quality
Visual quality must scale with device capability. A stable frame rate, readable controls and low memory pressure are more important than expensive effects on a 4 GB RAM phone.

## Initial gameplay scope

**First playable milestone**
- One test vehicle with four WheelColliders.
- One small greybox circuit.
- Chase camera.
- Mobile throttle, brake/reverse, steering and handbrake controls.
- Lap/checkpoint flow and a finish result.

**Next milestones**
- Drift scoring and nitro.
- Garage and vehicle selection.
- Multiple polished circuits.
- LAN room discovery, lobby, synchronization and reconnect handling.
- Cosmetic customization and persistent progression.

## Driving model

Use Unity WheelColliders as the first implementation baseline. Tune suspension, tire friction, steering angle, torque distribution, braking and handbrake torque with a test track. The controller is intentionally a starting point; believable handling requires iterative tuning and playtesting.

## Performance baseline

Initial target: a stable 30 FPS on supported 4 GB RAM Android devices, with optional higher frame rates on stronger devices. Use quality presets, baked lighting where practical, restrained post-processing, texture compression, LODs and pooled effects. Final targets must be confirmed by profiling on actual hardware.

## Monetization and accounts

No monetization is part of the first playable milestone. Email sign-in, cloud saves and online leaderboards are optional services for a later milestone. Offline LAN play should not be blocked by account creation.
