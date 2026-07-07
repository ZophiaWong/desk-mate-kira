# desk-mate-kira

Windows-first Unity POC for a refined Live2D desktop companion/classmate.

## Unity Setup

- Unity: Unity 6 LTS `6000.0.0f1`
- Render pipeline: URP package dependency is included in `Packages/manifest.json`
- Input: Unity Input System
- Entry scene: `Assets/DeskMate/Scenes/DesktopCompanion.unity`

The scene is intentionally empty. `DesktopCompanionBootstrap` creates the runtime app
when the scene loads, including:

- transparent camera
- generated placeholder character
- bubble text
- countdown text
- debug controls
- audio source
- Windows desktop bridge wrapper

## Current POC Features

- Placeholder character appears as a desktop companion.
- Character reacts to hover, click, drag, mouse-near, typing rhythm, focus start, and focus completion events.
- Focus countdown plays `focus_start` and `focus_end` events.
- Short bubble text comes from `Assets/DeskMate/Dialogue/default_dialogue.json`.
- Settings are seeded from `Assets/DeskMate/Settings/default_settings.json` into Unity persistent data.
- Desktop behavior is isolated behind `IDesktopNativeBridge`.
- Windows builds use UniWindowController for transparent desktop-window behavior, always-on-top, automatic hit testing, and click-through behavior, with a C# `DllImport` bridge kept as fallback for low-level window/input calls.
- Editor and non-Windows runs use `StubDesktopNativeBridge`.

## Privacy Boundary

Keyboard activity stores timing/count rhythm only. The app detects that typing is
happening, but it does not collect typed characters, clipboard data, document text,
webpage content, chat content, or application content.

## Debug Controls

When the scene is running, the top-left debug panel provides:

- `Start 25m`
- `Start 10s`
- `Auto Hit Test`
- `Always On Top`
- current character state

## Live2D Assets

Real Cubism assets are expected later under:

`Assets/DeskMate/Live2D/PlaceholderCharacter/`

The runtime currently uses `Live2DModelController` as a placeholder wrapper so the
rest of the app does not depend directly on Cubism SDK calls.
