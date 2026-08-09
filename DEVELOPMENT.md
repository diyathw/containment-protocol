# Containment Protocol — Development Log

## Current milestone

Phase 1 core prototype and its first visual-art pass are implemented. Later systems (infection, voting, vaccines, shotgun authorization, voice chat, and networking) are intentionally not included yet.

## Visual upgrade

- The project uses URP 17.5.0, the package version bundled with Unity 6000.5.
- The local player is a rigged CC0 humanoid wearing an in-project laboratory coat treatment.
- `DR_MAYA_CHEN` and `DR_ELIAS_VOSS` provide two visible laboratory researcher NPCs.
- Real CC0 laboratory counters, microscopes, centrifuges, glassware, and PPE replace the most obvious placeholder props.
- SMAA, bloom, ACES tonemapping, fog, emissive accents, and emergency lighting establish the containment-lab presentation.
- Full source and license details are recorded in `THIRD_PARTY_NOTICES.md` and beside each imported pack.

## Architecture

- `GameBootstrap` is the only ordered entry point and wires explicit scene references.
- `GameStateController` owns the match state; Phase 1 uses `Active`, `LabRepaired`, and `Sterilization` outcomes.
- `RepairSystem` owns shared repair progress. Three `RepairStation` components contribute 34% each.
- `SterilizationTimer` owns the configurable global countdown.
- `InteractionSystem` finds nearby `IInteractable` components and supports hold-to-complete interactions.
- `PlayerController` and `FollowCamera` contain movement and presentation only.
- `HudController` subscribes to system events and does not own gameplay state.
- `CountdownModel` and `RepairProgressModel` are pure C# domain objects covered by EditMode tests.

Authority-sensitive rules are behind focused system APIs (`TryContribute`, `TrySetState`). A future network authority can call those APIs without moving rules into UI or player scripts.

## Phase 1 files

- Runtime: `Assets/_Project/Scripts/`
- Scene generator: `Assets/_Project/Editor/PhaseOneSceneBuilder.cs`
- Generated scene: `Assets/_Project/Scenes/PhaseOneLab.unity`
- Balance config: `Assets/_Project/Data/PhaseOneMatchConfig.asset`
- Tests: `Assets/_Project/Tests/EditMode/`

## Open and configure on macOS

1. Open Unity Hub.
2. Select **Add > Add project from disk**.
3. Choose the `containment-protocol` folder.
4. Open it with Unity `6000.5.6f1`.
5. Let packages, URP shaders, textures, and FBX models finish importing. The first visual import can take several minutes on a Mac; later opens are much faster.
6. The upgraded Phase 1 scene is generated automatically. If needed, run **Tools > Containment Protocol > Apply URP Visual Upgrade**, then **Tools > Containment Protocol > Rebuild Phase 1 Scene**.
7. Open `Assets/_Project/Scenes/PhaseOneLab.unity`.
8. Select `Assets/_Project/Data/PhaseOneMatchConfig.asset` to tune countdown, repair target, movement, rotation, and interaction range.

## Play test

1. Press Play.
2. Move with WASD or arrow keys; verify the angled camera follows smoothly.
3. Walk to Electrical Power, Cooling System, and Main Computer.
4. Hold E at each station and verify the prompt bar fills.
5. Verify shared `LAB REPAIR` progresses and completing all three displays `LAB STABILIZED — CREW SURVIVES`.
6. For a quick failure test, set the config countdown to 10 seconds, press Play, and wait without repairing.
7. Verify doors activate, cool lights switch off, red emergency lights switch on, and the HUD displays the sterilization state.
8. Run **Window > General > Test Runner > EditMode > Run All**.

## Deliberately deferred

- Infection roles and infection spread
- Emergency voting
- Shotgun and lethal-force authorization
- Vaccines
- Online multiplayer and proximity voice chat
- Bespoke animation, sound, and destruction effects

## Networking direction after local validation

Use Netcode for GameObjects with a server-authoritative match host for this 4–10 player scale. Infection state, repair contributions, votes, authorization windows, weapon hits, vaccine outcomes, countdown, and match state must be server-owned. Clients should submit requests and render replicated outcomes; hidden infection data should only be sent to the owning client.
