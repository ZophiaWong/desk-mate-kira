# Implement Desktop Interaction Loop for Live2D Companion

## Context

The Unity POC already has:

- Basic project architecture
- Character state machine
- Focus countdown foundation
- Audio foundation
- Settings foundation
- DesktopNativeBridge abstraction
- Minimal Live2D integration

Next, implement the simplest desktop interaction loop.

The goal is to make the Live2D character feel interactive on the desktop:

```text
mouse hover → character reacts
mouse click → character reacts
drag start → character enters dragging state
dragging → character follows mouse
drag end → character returns to idle / previous state
```

This task should not implement the full native desktop plugin yet unless already available. It should make the Unity-side interaction system clean and testable first.

---

## Goal

Implement a minimal desktop interaction loop that supports:

```text
Detect mouse over character area
Detect mouse click on character
Detect drag start
Move character while dragging
Detect drag end
Send interaction events into BehaviorEngine / CharacterStateMachine
Trigger Live2DCharacterAdapter through state changes
Show short bubble text for hover / click / drag
Respect clickThroughEnabled setting where possible
```

The main success criterion:

> The user can hover, click, and drag the character, and these actions trigger state changes and Live2D reactions without bypassing the behavior architecture.

---

## Required Flow

Keep the architecture flow clean:

```text
Unity Input / Native Input
→ DesktopInteractionController
→ ActivityEvent
→ BehaviorEngine
→ CharacterStateMachine
→ Live2DCharacterAdapter
→ Live2DModelController
```

Do not let raw mouse input directly call Live2D motion playback.

---

## Required Files

Create or update:

```text
Assets/DeskMate/Scripts/Desktop/DesktopInteractionController.cs
Assets/DeskMate/Scripts/Desktop/CharacterHitArea.cs
Assets/DeskMate/Scripts/Behavior/ActivityEvent.cs
Assets/DeskMate/Scripts/Behavior/BehaviorEngine.cs
Assets/DeskMate/Scripts/Character/CharacterStateMachine.cs
Assets/DeskMate/Scripts/Character/Live2DCharacterAdapter.cs
Assets/DeskMate/Scripts/Dialogue/BubbleTextManager.cs
```

Use existing files if already present.

---

## 1. CharacterHitArea

Create a simple component for detecting whether the mouse is interacting with the character.

Suggested file:

```text
Assets/DeskMate/Scripts/Desktop/CharacterHitArea.cs
```

Responsibilities:

```text
Define the character's interactive area
Expose IsPointerInside(Vector2 screenPosition)
Support Collider2D if available
Support RectTransform if the character is UI-based
Support simple bounds fallback
```

Suggested API:

```csharp
public sealed class CharacterHitArea : MonoBehaviour
{
    public bool IsPointerInside(Vector2 screenPosition);
}
```

Implementation can be simple. Prefer a practical solution over a perfect one.

If the Live2D character is rendered in world space, use collider / camera raycast.

If the character is rendered in UI space, use RectTransformUtility.

---

## 2. DesktopInteractionController

Create:

```text
Assets/DeskMate/Scripts/Desktop/DesktopInteractionController.cs
```

Responsibilities:

```text
Read mouse position
Check if pointer is over CharacterHitArea
Detect hover enter
Detect hover exit
Detect click
Detect drag start
Move character while dragging
Detect drag end
Emit ActivityEvents
```

Suggested serialized references:

```csharp
[SerializeField] private CharacterHitArea hitArea;
[SerializeField] private Transform characterRoot;
[SerializeField] private Camera interactionCamera;
[SerializeField] private BehaviorEngine behaviorEngine;
[SerializeField] private BubbleTextManager bubbleTextManager;
[SerializeField] private SettingsManager settingsManager;
```

Suggested behavior:

```text
If mouse enters hit area:
  emit mouse_hover
  optionally show "嗯？"

If mouse clicks inside hit area:
  emit mouse_click
  optionally show "别戳太多次。"

If mouse is held and moved beyond a small threshold:
  emit drag_start
  move characterRoot with mouse
  keep state as dragging

When mouse is released:
  emit drag_end
```

Use a drag threshold so a normal click does not become a drag.

Example threshold:

```text
5-10 pixels
```

---

## 3. Activity Events

Ensure these events exist:

```text
mouse_hover
mouse_hover_end
mouse_click
drag_start
dragging
drag_end
```

If `ActivityEvent` is an enum, add these.

If `ActivityEvent` is a class / struct, support these event types cleanly.

Do not overload unrelated events.

---

## 4. Character State Mapping

Update behavior/state mapping:

```text
mouse_hover → hovered
mouse_hover_end → idle
mouse_click → clicked
drag_start → dragging
dragging → dragging
drag_end → idle
```

If a focus session is active, drag end should preferably return to:

```text
focus_countdown
```

rather than plain idle.

Suggested rule:

```text
If focus session is active:
  drag_end → focus_countdown
else:
  drag_end → idle
```

---

## 5. Live2D Reaction Mapping

Update `Live2DCharacterAdapter` if needed:

```text
hovered:
  PlayMotion("hover")
  PlayExpression("happy")

clicked:
  PlayMotion("click")
  PlayExpression("surprised")

dragging:
  PlayMotion("click")
  PlayExpression("surprised")

idle:
  PlayMotion("idle")
  PlayExpression("neutral")

focus_countdown:
  PlayMotion("idle")
  PlayExpression("neutral")
```

Fallback rule:

```text
If hover / click motion is missing, fall back to idle.
```

---

## 6. Dragging Behavior

For the first POC, dragging can simply move the character root in screen/world space.

Do not implement advanced physics.

Do not implement spring motion.

Do not implement inertia yet.

Basic behavior is enough:

```text
mouse down inside character
→ store offset
→ while dragging, update characterRoot position
→ mouse up, stop dragging
```

If using world-space transform:

```csharp
var mouseWorld = camera.ScreenToWorldPoint(Input.mousePosition);
characterRoot.position = new Vector3(mouseWorld.x + offset.x, mouseWorld.y + offset.y, characterRoot.position.z);
```

If using UI RectTransform:

```csharp
RectTransformUtility.ScreenPointToLocalPointInRectangle(...)
```

Choose the method that matches the current scene structure.

---

## 7. Click-Through Setting

For this task, do not fully solve native click-through yet unless native support already exists.

But respect the setting boundary.

If `clickThroughEnabled` exists:

```text
When true:
  DesktopInteractionController should avoid consuming unnecessary interactions where possible.
  Native bridge can be called if available.

When false:
  Character should remain directly interactive.
```

Suggested call:

```csharp
desktopNativeBridge.SetClickThrough(settings.clickThroughEnabled);
```

If not implemented, it may be a no-op.

Important:

> Do not make click-through logic leak into Live2D or BehaviorEngine. Keep it in Desktop / Native bridge layers.

---

## 8. Bubble Text

Add minimal bubble text triggers:

```text
hover:
  "嗯？"

click:
  "别戳太多次。"

drag_start:
  "等、等一下。"

drag_end:
  "好了。"
```

Keep them short and optional.

If `showBubbleText` is false, do not show bubbles.

---

## 9. Debug Mode

Add optional debug visualization if useful:

```text
show hit area bounds
show current interaction state
show pointer inside / outside
show dragging true / false
```

This can be behind a serialized bool:

```csharp
[SerializeField] private bool debugMode;
```

Do not leave noisy logs every frame.

---

## 10. Non-Goals

Do not implement these in this task:

```text
Full Windows native plugin
Perfect alpha-based hit testing
Per-pixel Live2D hit testing
Physics-based dragging
Spring / inertia dragging
Advanced Live2D eye tracking
Multi-monitor support
System tray
Settings UI polish
Random prompt engine
Three-phase focus logic
AI dialogue
```

The goal is a simple but clean interaction loop.

---

## Acceptance Criteria

This task is complete when:

```text
The project compiles.
The character has a defined interactive area.
Hovering the character emits a hover event.
Clicking the character emits a click event.
Dragging the character moves it.
Drag start and drag end update character state.
Character state changes trigger Live2D reactions through Live2DCharacterAdapter.
Bubble text appears for hover / click / drag if enabled.
The implementation does not bypass BehaviorEngine / CharacterStateMachine.
Click-through remains isolated behind DesktopNativeBridge / settings.
Missing Live2D motions do not crash the app.
```
