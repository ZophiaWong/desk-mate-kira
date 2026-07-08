# Codex Task Brief: Implement a Compile-Safe Live2D Vertical Slice

## Context

The Unity desktop companion POC already has the first runtime architecture in place:

```text
Input / Focus Event
-> Behavior Engine
-> Character State Machine
-> Character Controller
-> Placeholder Live2D Model Controller
```

The current `Live2DModelController` is a placeholder wrapper. It generates a simple
2D character at runtime, exposes `VisualRoot`, and accepts semantic motion and
expression calls such as `PlayMotion("idle")` and `SetExpression("neutral")`.

This task should make that placeholder wrapper ready for a future real Live2D
model without requiring the Live2D Cubism SDK or a real model asset to be imported
first.

The goal is not to build a full Live2D animation system yet. The goal is to prove
that the app has a clean, compile-safe bridge where existing character behavior can
trigger semantic Live2D reactions, while the app remains usable with the current
placeholder character.

---

## Codex-Friendly Goal

Implement a compile-safe Live2D vertical slice bridge layer:

```text
Keep the current placeholder character working
Add a semantic motion/expression registry
Add a character-state-to-Live2D adapter
Add safe no-op and fallback behavior for missing model assets
Add tests for registry lookup, adapter mapping, and missing-asset safety
Add documentation for later manual Cubism SDK/model import
Avoid any hard dependency on Cubism SDK types in this task
```

The first success criterion is:

> The Unity project still compiles with no Cubism SDK and no real Live2D model
> imported, and character state changes can call semantic Live2D reactions without
> throwing.

The later manual success path is:

> After a developer imports Cubism SDK and a legally usable model, the same
> semantic registry and controller interface can be wired to real model assets
> without changing the behavior/state-machine layer.

---

## Assumptions

Do not download assets automatically.

Do not require the developer to import anything before this task can compile and
pass tests.

Later, the developer may manually import:

```text
Live2D Cubism SDK for Unity
A legally usable Live2D model, such as an official Live2D sample model
The model's .model3.json / .moc3 / textures / motions / expressions
```

The recommended later test model is Epsilon from the official Live2D sample data
collection because it includes motion, expression, and physics data.

Future model assets should live under:

```text
Assets/DeskMate/Live2D/PlaceholderCharacter/
```

Until those assets exist, the current generated placeholder must remain the runtime
fallback.

---

## Non-Goals

Do not implement:

```text
Cubism SDK package import
Live2D sample model download
Direct references to Cubism SDK classes from DeskMate.Runtime
Full motion graph
Complex AnimatorController generation
Runtime model importing from arbitrary folders
Random prompt system
Warmup / deep / final focus phase logic
Lip sync
Physics customization
Eye tracking polish
Multiple characters
Character marketplace
Sound-pack marketplace
Dialogue-pack marketplace
Asset downloading
AI conversation
```

This task is only for the simplest compile-safe semantic bridge.

---

## Required Implementation

### 1. Keep Existing Placeholder Compatibility

Update, rather than replace, the existing file:

```text
Assets/DeskMate/Scripts/Live2D/Live2DModelController.cs
```

Preserve existing consumers by keeping these members available:

```csharp
public Transform VisualRoot { get; }
public string CurrentMotion { get; }
public string CurrentExpression { get; }
public void PlayMotion(string motionId);
public void SetExpression(string expressionId);
public void SetParameter(string parameterId, float value);
public float GetParameter(string parameterId);
```

It is acceptable to add aliases or new APIs:

```csharp
public void PlayExpression(string expressionKey); // should delegate to SetExpression
public void SetVisible(bool visible);
public bool IsReady { get; }
```

Do not remove or rename APIs used by:

```text
DesktopCompanionApp
DeskMateCharacterController
Live2DMotionController
CharacterInteractionController
Existing tests
```

---

### 2. Create a Semantic Live2D Asset Registry

Create:

```text
Assets/DeskMate/Scripts/Live2D/Live2DAssetRegistry.cs
```

The registry maps product-level semantic keys to optional Unity assets. It should
compile without Cubism SDK.

Suggested shape:

```csharp
public sealed class Live2DAssetRegistry : ScriptableObject
{
    public AnimationClip GetMotion(string key);
    public UnityEngine.Object GetExpression(string key);
    public string ResolveMotionKey(string key, string fallbackKey = "idle");
    public string ResolveExpressionKey(string key, string fallbackKey = "neutral");
}
```

Expected semantic motion keys:

```text
idle
hover
click
drag
typing
focus_start
focus_end
```

Expected semantic expression keys:

```text
neutral
happy
surprised
focus
complete
```

Rules:

```text
Missing or blank keys should resolve to the fallback key.
Missing assets should not throw.
The registry must not reference Cubism SDK types.
Expressions should use UnityEngine.Object so future Cubism expression assets can be assigned later.
```

---

### 3. Add Safe Playback Hooks to Live2DModelController

Extend `Live2DModelController` so it can optionally use:

```text
modelRoot
animator
legacy Animation component
assetRegistry
```

These fields may be serialized for later Unity Inspector wiring, but the runtime
must also work when they are all null.

Required behavior:

```text
If no real model is assigned, keep using the generated placeholder.
If a motion key exists in the registry and an AnimationClip is present, try to play it through the simplest available Unity playback path.
If no clip exists, update CurrentMotion and let the placeholder behavior continue.
If an expression key exists, update CurrentExpression and keep placeholder expression behavior working.
If a future real expression asset is present but no SDK-specific applier exists, treat it as recognized but do not throw.
Warn once for repeated missing model, missing motion, or missing expression cases.
```

Playback priority for this task:

```text
1. If a legacy Animation component is present, add/play the clip by semantic key.
2. Else if an Animator is present, do not generate a complex controller; keep a safe no-op unless a simple project-local path already exists.
3. Else keep a safe no-op and update CurrentMotion.
```

Do not add direct Cubism SDK calls in this task. A future `CubismLive2DModelDriver`
can be introduced later behind the same controller/adapter boundary.

---

### 4. Add a Live2D Character Adapter

Create:

```text
Assets/DeskMate/Scripts/Character/Live2DCharacterAdapter.cs
```

This class connects `CharacterState` values to semantic Live2D calls.

Suggested API:

```csharp
public sealed class Live2DCharacterAdapter : MonoBehaviour
{
    public void Initialize(Live2DModelController modelController);
    public void OnCharacterStateChanged(CharacterState state);
    public void PlayIdle();
    public void PlayHover();
    public void PlayClick();
    public void PlayDrag();
    public void PlayTyping();
    public void PlayFocusStart();
    public void PlayFocusComplete();
}
```

Suggested mapping:

```text
Idle -> idle, neutral
WatchingMouse -> idle, neutral
Hovered -> hover, happy
Clicked -> click, surprised
Dragging -> drag, surprised
Working -> typing, focus
TypingWithUser -> typing, focus
FocusCountdown -> focus_start, focus
SessionComplete -> focus_end, complete
```

Fallback rule:

```text
If a specific motion is missing, fall back to idle.
If a specific expression is missing, fall back to neutral.
If the model controller is missing, no-op with a warning once.
```

---

### 5. Wire Through the Existing State Flow

Keep the product flow:

```text
Input / Focus Event
-> Behavior Engine
-> Character State Machine
-> Character Controller / Live2D Character Adapter
-> Live2D Model Controller
```

Do not bypass the state machine.

Do not let raw mouse or keyboard input directly control Live2D motions.

Recommended wiring:

```text
DesktopCompanionApp.CreateCharacter creates/gets:
- Live2DModelController
- Live2DCharacterAdapter
- DeskMateCharacterController

DeskMateCharacterController keeps its current placeholder-safe behavior.
Live2DCharacterAdapter subscribes to the same CharacterStateMachine or is called by the character controller when state changes.
```

The exact wiring can follow the existing code shape, but it must preserve current
runtime bootstrap behavior. The app should still run from the intentionally empty
scene.

---

### 6. Add a Debug Test Component

Create:

```text
Assets/DeskMate/Scripts/Live2D/Live2DDebugTester.cs
```

Purpose:

```text
Allow manual testing without the full app flow.
Remain optional and safe to remove later.
Compile and no-op safely when no real model/registry exists.
```

Suggested behavior:

```text
Press 1 -> PlayMotion("idle")
Press 2 -> PlayMotion("hover")
Press 3 -> PlayMotion("click")
Press 4 -> PlayExpression("neutral")
Press 5 -> PlayExpression("happy")
Press 6 -> PlayExpression("surprised")
```

Use the input style already present in the project. If the debug component cannot
read key input in tests, keep it as a manual runtime helper and cover the behavior
through direct method calls in tests.

---

### 7. Logging Rules

Use clean, non-spammy logging.

Good:

```text
[Live2DModelController] Missing motion: click. Falling back to idle.
```

Bad:

```text
Logging the same missing motion warning every frame.
```

Implement warning-once behavior for repeated missing keys.

Warnings should be helpful during manual setup but should not make missing optional
assets look like fatal errors.

---

### 8. Tests

Add focused EditMode tests for:

```text
Live2DAssetRegistry returns configured clips by semantic key.
Live2DAssetRegistry resolves missing motion keys to idle.
Live2DAssetRegistry resolves missing expression keys to neutral.
Live2DCharacterAdapter maps CharacterState.Hovered to hover + happy.
Live2DCharacterAdapter maps CharacterState.Clicked to click + surprised.
Live2DCharacterAdapter maps focus/session states to focus_start/focus_end.
Live2DCharacterAdapter does not throw when no model controller is assigned.
Live2DModelController does not throw when registry, modelRoot, Animator, Animation, clips, or expressions are missing.
Existing DesktopCompanionApp PlayMode tests still pass with the placeholder.
```

Prefer testing through public APIs and observable state:

```text
CurrentMotion
CurrentExpression
IsReady
Generated placeholder existence
No thrown exceptions
```

Do not require a real Cubism SDK import or real model asset for automated tests.

---

## Expected Deliverables

Implement or update these files:

```text
Assets/DeskMate/Scripts/Live2D/Live2DAssetRegistry.cs
Assets/DeskMate/Scripts/Live2D/Live2DModelController.cs
Assets/DeskMate/Scripts/Live2D/Live2DDebugTester.cs
Assets/DeskMate/Scripts/Character/Live2DCharacterAdapter.cs
Assets/DeskMate/Scripts/Character/DeskMateCharacterController.cs
Assets/DeskMate/Scripts/Bootstrap/DesktopCompanionApp.cs
```

Add or update tests under:

```text
Assets/DeskMate/Tests/EditMode/
Assets/DeskMate/Tests/PlayMode/
```

Add:

```text
Assets/DeskMate/Live2D/README.md
```

The README should briefly explain:

```text
This task does not import Cubism SDK or real model assets.
Where future Live2D model assets should be placed.
How semantic keys map to motions and expressions.
How to assign clips/expressions through Live2DAssetRegistry.
How to use Live2DDebugTester.
How the placeholder fallback works.
What is intentionally not implemented yet.
```

---

## Acceptance Criteria

The task is complete when:

```text
The Unity project compiles without Cubism SDK installed.
The app still boots from the empty scene and shows the generated placeholder.
Existing character interactions still work with the placeholder.
Live2DAssetRegistry supports semantic motion/expression lookup and fallback.
Live2DCharacterAdapter maps CharacterState values to semantic Live2D calls.
Live2DModelController accepts PlayMotion("idle"), PlayMotion("click"), and PlayExpression("happy") without throwing.
Missing registry, model, clip, and expression assets are safe no-ops.
Repeated missing-asset warnings are warning-once, not per-frame spam.
Automated tests cover the bridge behavior without real Cubism assets.
README documents the later manual Cubism/model import path.
```

Manual follow-up after this task:

```text
Import Cubism SDK for Unity.
Import a legally usable model, such as the official Epsilon sample.
Create a Live2DAssetRegistry asset.
Assign real AnimationClips and expression assets to semantic keys.
Wire the imported model root/animation components to Live2DModelController.
Use Live2DDebugTester and normal DeskMate interactions to validate real model playback.
```

---

## Important Design Constraint

Keep this as a thin integration layer.

The rest of the app should talk to:

```text
Live2DCharacterAdapter
Live2DModelController
Live2DAssetRegistry
```

not directly to low-level Cubism SDK components.

This keeps the product architecture flexible if the motion system changes later.

Any future Cubism-specific implementation should be added behind this boundary,
not spread into behavior, focus, input, or dialogue code.
