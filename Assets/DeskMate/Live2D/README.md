# Live2D Integration Notes

This project currently implements a compile-safe Live2D bridge without importing
the Cubism SDK or a real model asset. The generated placeholder remains the default
runtime character so the desktop companion can compile, run, and be tested before
art assets are ready.

## Future Asset Location

Place future Cubism model assets under:

```text
Assets/DeskMate/Live2D/PlaceholderCharacter/
```

Expected imported files may include:

```text
*.model3.json
*.moc3
textures/
motions/*.motion3.json
expressions/*.exp3.json
*.physics3.json
```

Use only assets with a license that allows your intended use. The official Epsilon
sample model is a good later manual test candidate because it includes motions,
expressions, and physics data.

## Semantic Keys

DeskMate code talks in product-level semantic keys instead of model-specific file
names.

Motion keys:

```text
idle
hover
click
drag
typing
focus_start
focus_end
```

Expression keys:

```text
neutral
happy
surprised
focus
complete
```

`Live2DCharacterAdapter` maps `CharacterState` values to these keys. Input and
focus events should continue to flow through `BehaviorEngine` and
`CharacterStateMachine`; raw mouse or keyboard input should not drive model assets
directly.

## Registry Setup

Create a `Live2DAssetRegistry` asset from:

```text
Assets > Create > DeskMate > Live2D Asset Registry
```

Assign Unity `AnimationClip` assets to motion keys and future Cubism expression
assets to expression keys. Expression slots use `UnityEngine.Object` so a later
Cubism-specific driver can consume SDK assets without changing the behavior layer.

If a registry, model, clip, or expression is missing, `Live2DModelController` keeps
the placeholder alive and treats the call as a safe no-op or fallback.

## Manual Debug Testing

Add `Live2DDebugTester` to the same GameObject as `Live2DModelController`.

Runtime keys:

```text
1 -> PlayMotion("idle")
2 -> PlayMotion("hover")
3 -> PlayMotion("click")
4 -> PlayExpression("neutral")
5 -> PlayExpression("happy")
6 -> PlayExpression("surprised")
```

The component is optional and safe to remove later.

## Not Implemented Yet

This bridge intentionally does not implement:

```text
Cubism SDK package import
Live2D sample model download
Direct Cubism SDK references from DeskMate.Runtime
Runtime model importing from arbitrary folders
Full motion graph
Complex AnimatorController generation
Lip sync
Physics customization
Eye tracking polish
Multiple characters
```

Future Cubism-specific playback should be added behind the current
`Live2DModelController` / `Live2DCharacterAdapter` boundary.
