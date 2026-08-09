# Containment Protocol

Containment Protocol is a local Unity prototype set in a damaged biological research laboratory. The current milestone focuses on a playable Phase 1 loop: explore the lab, repair three critical systems, and stabilize the facility before sterilization begins.

## Current prototype

- Third-person movement with a smooth angled follow camera
- Three repair stations contributing to shared laboratory progress
- Configurable sterilization countdown and urgency presentation
- Success, failure, lockdown, and emergency-lighting states
- Rigged scientist characters and laboratory props from credited CC0 packs
- Universal Render Pipeline lighting, fog, bloom, SMAA, and ACES tonemapping
- Pure C# countdown and repair-progress models covered by EditMode tests
- Composition-oriented runtime architecture prepared for future server authority

## Requirements

- Unity `6000.5.6f1`
- Universal Render Pipeline `17.5.0`
- macOS, Windows, or Linux development environment supported by that Unity release

The first import may take several minutes because Unity must process the included character, animation, texture, and laboratory assets.

## Open the project

1. Open Unity Hub.
2. Select **Add > Add project from disk**.
3. Choose this repository directory.
4. Open it with Unity `6000.5.6f1`.
5. Let package and asset imports complete.
6. Open `Assets/_Project/Scenes/PhaseOneLab.unity` and press Play.

If the generated scene needs to be refreshed, use **Tools > Containment Protocol > Apply URP Visual Upgrade**, followed by **Tools > Containment Protocol > Rebuild Phase 1 Scene**.

## Controls and objective

- Move with `WASD` or the arrow keys.
- Approach Electrical Power, Cooling System, and Main Computer.
- Hold `E` at each station until its repair completes.
- Finish all three stations before the global timer expires.

For a quick failure-path check, set the countdown to 10 seconds in `Assets/_Project/Data/PhaseOneMatchConfig.asset`, enter Play mode, and wait for sterilization.

## Run tests

Use **Window > General > Test Runner > EditMode > Run All**, or run the suite from macOS:

```bash
/Applications/Unity/Hub/Editor/6000.5.6f1/Unity.app/Contents/MacOS/Unity \
  -batchmode \
  -nographics \
  -projectPath "$PWD" \
  -runTests \
  -testPlatform EditMode \
  -testResults /tmp/containment-protocol-results.xml \
  -logFile -
```

The current suite covers countdown expiry/clamping and shared repair-progress rules.

## Project structure

```text
Assets/_Project/
  Art/        Materials, animation controller, and project shader
  Data/       Match configuration and volume profile
  Editor/     Scene builder and visual-upgrade tooling
  Scenes/     Generated Phase One laboratory scene
  Scripts/    Core, player, interaction, repair, presentation, and UI code
  Settings/   URP renderer and pipeline assets
  Tests/      EditMode tests
Assets/ThirdParty/  Included source assets and their licenses
Packages/           Unity package manifest and lockfile
ProjectSettings/    Versioned Unity project settings
```

`GameBootstrap` is the composition root. Gameplay state lives in focused systems such as `GameStateController`, `RepairSystem`, and `SterilizationTimer`; presentation scripts observe those systems without owning their rules.

## Scope

This repository currently contains the local Phase 1 prototype. Infection, voting, vaccines, weapon authorization, online multiplayer, voice chat, and dedicated-server deployment are deliberately deferred.

See [DEVELOPMENT.md](DEVELOPMENT.md) for architecture details, playtest steps, and the planned networking direction.

## Third-party assets

Included third-party assets are credited in [THIRD_PARTY_NOTICES.md](THIRD_PARTY_NOTICES.md) and in the license files stored beside each asset pack. Preserve those notices when redistributing the project or derived builds.
