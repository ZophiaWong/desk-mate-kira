# Compile-Safe Live2D Vertical Slice Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Build the compile-safe Live2D bridge described in `docs/specs/Implement-Simplest-Live2D-Vertical-Slice.md` without requiring Cubism SDK or real model assets.

**Architecture:** Keep the generated placeholder as the runtime fallback. Add a semantic registry, extend `Live2DModelController` with optional asset playback hooks, and add a `Live2DCharacterAdapter` that maps `CharacterState` values to semantic motion/expression calls while keeping input and focus logic behind the existing state machine.

**Tech Stack:** Unity 6, Unity Test Framework, C#, `ScriptableObject`, runtime bootstrap through `DesktopCompanionApp`.

---

### Task 1: Semantic Asset Registry

**Files:**
- Create: `Assets/DeskMate/Scripts/Live2D/Live2DAssetRegistry.cs`
- Create: `Assets/DeskMate/Scripts/Live2D/Live2DAssetRegistry.cs.meta`
- Create: `Assets/DeskMate/Tests/EditMode/Live2DAssetRegistryTests.cs`
- Create: `Assets/DeskMate/Tests/EditMode/Live2DAssetRegistryTests.cs.meta`

- [ ] **Step 1: Write failing registry tests**

Cover configured clip lookup, missing motion fallback to `idle`, missing expression fallback to `neutral`, blank key fallback, and null-safe lookup.

- [ ] **Step 2: Run EditMode tests and verify RED**

Run:

```bash
"/mnt/c/Program Files/Unity/Hub/Editor/6000.0.0f1/Editor/Unity.exe" -batchmode -projectPath "/mnt/d/programming/Projects/Github/desk-mate-kira" -runTests -testPlatform EditMode -testResults "/tmp/desk-mate-editmode-results.xml" -quit
```

Expected: compile/test failure because `Live2DAssetRegistry` does not exist.

- [ ] **Step 3: Implement registry**

Create a Cubism-free `ScriptableObject` with serializable motion/expression entries, `GetMotion`, `GetExpression`, `HasMotion`, `HasExpression`, `ResolveMotionKey`, and `ResolveExpressionKey`.

- [ ] **Step 4: Run EditMode tests and verify GREEN**

Run the same EditMode command. Expected: registry tests pass.

---

### Task 2: Safe Model Controller Hooks

**Files:**
- Modify: `Assets/DeskMate/Scripts/Live2D/Live2DModelController.cs`
- Create: `Assets/DeskMate/Tests/EditMode/Live2DModelControllerTests.cs`
- Create: `Assets/DeskMate/Tests/EditMode/Live2DModelControllerTests.cs.meta`

- [ ] **Step 1: Write failing model controller tests**

Cover `PlayExpression` aliasing `SetExpression`, placeholder `VisualRoot` existence, `SetVisible`, missing registry/model/clip safety, and legacy `Animation` clip playback path.

- [ ] **Step 2: Run EditMode tests and verify RED**

Expected: compile/test failure because `PlayExpression`, `SetVisible`, `IsReady`, and registry-backed behavior do not exist.

- [ ] **Step 3: Extend model controller**

Preserve all existing API. Add serialized optional `modelRoot`, `animator`, `legacyAnimation`, and `assetRegistry` fields. Use legacy `Animation` playback when a clip exists; otherwise update `CurrentMotion` and keep placeholder behavior. Add warning-once helpers.

- [ ] **Step 4: Run EditMode tests and verify GREEN**

Expected: model controller tests pass.

---

### Task 3: Character State Adapter and Wiring

**Files:**
- Create: `Assets/DeskMate/Scripts/Character/Live2DCharacterAdapter.cs`
- Create: `Assets/DeskMate/Scripts/Character/Live2DCharacterAdapter.cs.meta`
- Modify: `Assets/DeskMate/Scripts/Character/DeskMateCharacterController.cs`
- Modify: `Assets/DeskMate/Scripts/Bootstrap/DesktopCompanionApp.cs`
- Create: `Assets/DeskMate/Tests/EditMode/Live2DCharacterAdapterTests.cs`
- Create: `Assets/DeskMate/Tests/EditMode/Live2DCharacterAdapterTests.cs.meta`

- [ ] **Step 1: Write failing adapter tests**

Cover `Hovered -> hover/happy`, `Clicked -> click/surprised`, `FocusCountdown -> focus_start/focus`, `SessionComplete -> focus_end/complete`, missing controller no-op, and state-machine subscription through `DeskMateCharacterController`.

- [ ] **Step 2: Run EditMode tests and verify RED**

Expected: compile/test failure because `Live2DCharacterAdapter` and wiring do not exist.

- [ ] **Step 3: Implement adapter and wire it**

Add adapter initialization and state mapping. Keep `DeskMateCharacterController` placeholder-safe and let it call the adapter on state changes. Ensure `DesktopCompanionApp.CreateCharacter` creates and initializes the adapter without bypassing the state machine.

- [ ] **Step 4: Run EditMode tests and verify GREEN**

Expected: adapter and existing behavior tests pass.

---

### Task 4: Debug Tester, Docs, and PlayMode Safety

**Files:**
- Create: `Assets/DeskMate/Scripts/Live2D/Live2DDebugTester.cs`
- Create: `Assets/DeskMate/Scripts/Live2D/Live2DDebugTester.cs.meta`
- Add: `Assets/DeskMate/Live2D/README.md`
- Add: `Assets/DeskMate/Live2D/README.md.meta`
- Modify: `Assets/DeskMate/Tests/PlayMode/DesktopCompanionFlowTests.cs`

- [ ] **Step 1: Write or update PlayMode test expectations**

Confirm runtime bootstrap still creates the placeholder, debug controls, and Live2D adapter without real assets.

- [ ] **Step 2: Implement debug tester**

Map keys `1` through `6` to semantic motion/expression calls. It must compile and no-op safely when the controller is absent.

- [ ] **Step 3: Write Live2D README**

Document that this task does not import Cubism SDK or real model assets, where future assets go, semantic key mapping, registry assignment, debug testing, placeholder fallback, and non-goals.

- [ ] **Step 4: Run EditMode and PlayMode tests**

Run:

```bash
"/mnt/c/Program Files/Unity/Hub/Editor/6000.0.0f1/Editor/Unity.exe" -batchmode -projectPath "/mnt/d/programming/Projects/Github/desk-mate-kira" -runTests -testPlatform EditMode -testResults "/tmp/desk-mate-editmode-results.xml" -quit
"/mnt/c/Program Files/Unity/Hub/Editor/6000.0.0f1/Editor/Unity.exe" -batchmode -projectPath "/mnt/d/programming/Projects/Github/desk-mate-kira" -runTests -testPlatform PlayMode -testResults "/tmp/desk-mate-playmode-results.xml" -quit
```

Expected: tests pass without Cubism SDK or real Live2D model assets.

---

### Self-Review Checklist

- [ ] No direct `Live2D.Cubism.*` references are introduced.
- [ ] Existing public members used by current code remain available.
- [ ] Missing assets are safe no-ops.
- [ ] Placeholder remains visible when no real model is assigned.
- [ ] Tests prove registry fallback, adapter mapping, model-controller safety, and runtime bootstrap.
- [ ] README documents the manual follow-up path for Cubism SDK and Epsilon.
