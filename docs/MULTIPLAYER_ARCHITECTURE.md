# Offline LAN Multiplayer Architecture

## Private room size

- A private room supports **2–24 racers including the host**.
- The host selects a capacity from 2 to 24; the default and initial target are **24 racers**.
- This is a full-grid design target inspired by professional circuit racing. Real-world series vary in grid size, and 24-player support is not a claim that every Android phone can render 24 detailed cars at maximum settings.
- The lobby displays connected racers, selected capacity and remaining slots. The host rejects joins when full.
- On lower-end phones, reduce remote-car detail, update frequency and effects. Profile actual hardware before declaring 24-player support release-ready.

## Network model

Use a host-authoritative local session over the same Wi-Fi network or phone hotspot. LAN discovery, joining and racing must work without internet access. A dedicated cloud server is not required for local play.

- Host owns room state, race countdown, checkpoint validation, lap count, finish order and final results.
- Clients send validated player input (steer, throttle, brake, handbrake, nitro), not trusted race outcomes.
- Host broadcasts compact vehicle snapshots with sequence numbers and timestamps.
- Clients interpolate remote vehicles between snapshots; use limited prediction for local responsiveness and reconcile against host state.
- Do not broadcast every visual effect or every wheel transform. Derive cosmetic effects locally.
- Use a configurable send rate and distance/visibility-aware update budget. Measure bandwidth and CPU at 2, 8, 16 and 24 players.
- Provide room codes / host discovery, ready state, late-join policy, disconnect handling and host-departure handling.

## Reliability and abuse resistance

Validate input ranges, player identity, checkpoint order, lap progression and race transitions on the host. Ignore stale or malformed snapshots. A disconnect must not corrupt race ordering. Do not expose account credentials or personal information in LAN packets.

## Accounts and online services

Email sign-in, cloud saves and global leaderboards are separate optional online features. They must never be prerequisites for creating or joining an offline LAN room. Local play and local profile progression should remain usable without internet.

## Acceptance tests

1. Two Android phones connect over a phone hotspot with mobile data disabled.
2. A private lobby enforces selected capacity and refuses an extra player.
3. Test 2, 8, 16 and 24 simulated/connected racers while measuring frame time, memory, packet loss and bandwidth.
4. Host-authoritative checkpoints prevent skipping and invalid lap completion.
5. Disconnect and host departure produce a defined lobby/race outcome.
6. Remote cars interpolate smoothly under realistic LAN jitter.
