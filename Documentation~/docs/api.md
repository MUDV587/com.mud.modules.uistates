# API Reference

Namespace: `MUD.Modules.UIStates` (runtime assembly `MUD.Modules.UIStates`).

## UIStateView (`MonoBehaviour`)

Holds the current state id and the binding list. Add it once per object that owns a set of
visual states.

### Properties

| Member | Type | Description |
|---|---|---|
| `InitialState` | `int` | State applied by `Initialize()`. Serialized as **Initial State**. |
| `AllowedStates` | `IReadOnlyList<int>` | Optional set of supported state ids. Serialized as **Allowed States**. Empty = not checked. |
| `CurrentState` | `int` | State id applied last (0 before any apply). |
| `Bindings` | `IReadOnlyList<UIStateBinding>` | Configured bindings, in apply order. |
| `IsConfigured` | `bool` | True when the bindings passed validation in `Initialize()`. |

### Methods

| Method | Description |
|---|---|
| `void Initialize()` | Validates bindings, builds each binding cache and applies `InitialState`. Called by `Awake()`; safe to call again. |
| `void SetState(int stateId)` | Applies the state, logging a warning when it cannot be applied. |
| `bool TrySetState(int stateId)` | Applies the state; returns `false` and writes nothing when a required binding misses it or the configuration is invalid. |
| `void Refresh()` | Re-applies `CurrentState`. |
| `bool ValidateBindings()` | Logs every configuration problem and returns whether there were none. |
| `List<string> CollectValidationErrors()` | Same problems as readable messages. |
| `void SetBindings(IEnumerable<UIStateBinding>)` | Replaces the binding list; caches and validation are rebuilt on the next apply. |
| `void Reinitialize()` | Forgets the cached validation and binding caches, then initializes again and re-applies the initial state. Use after changing bindings at runtime, e.g. toggling `Enabled`. |
| `void SetAllowedStates(IEnumerable<int>)` | Replaces the allowed state list (duplicates dropped). |

### Events

| Event | Signature | Description |
|---|---|---|
| `StateChanged` | `(UIStateView view, int stateId)` | Raised after a state was applied successfully, including the initial apply. Not raised when the pre-check fails. |

```csharp
void OnEnable() => stateView.StateChanged += HandleStateChanged;
void OnDisable() => stateView.StateChanged -= HandleStateChanged;

void HandleStateChanged(UIStateView view, int stateId) => label.text = $"State: {stateId}";
```

## UIStateBinding (abstract)

One binding maps a target component property to a value per state id. Concrete bindings are
listed in the [binding table](#binding-types). They derive from `UIStateBinding<TTarget, TEntry>`,
which adds the target field, the state list, the lookup cache and validation; the derived class
only supplies the property name, the missing-target message, `GetStateId` and `Write`.

| Member | Type | Description |
|---|---|---|
| `Enabled` | `bool` (get/set) | When false the binding is skipped by the required check, by apply and by validation. |
| `Required` | `bool` (get/set) | When true the binding must have a value for every applied state id. |
| `TargetObject` | `UnityEngine.Object` | The object written; used to detect two bindings writing the same property. |
| `TargetProperty` | `string` | Name of the property written, e.g. `Image.color`. |
| `DisplayName` | `string` | Name shown in the inspector and add menu. Defaults to `TargetProperty`; override to change it. |
| `void Initialize()` | | Builds the state lookup cache. Called automatically on first use. |
| `bool HasState(int stateId)` | | True when this binding has a value for the id. |
| `void Apply(int stateId)` | | Writes the configured value for the id. |
| `bool Validate(out string error)` | | Checks the target reference and the state list. |

### Writing a custom binding

The built-in bindings all derive from `UIStateBinding<TTarget, TEntry>`, which owns the target
field, the state list, the lookup cache and validation. A new binding only declares its entry
type and how the value is written:

```csharp
using System;
using UnityEngine;
using UnityEngine.UI;

namespace MUD.Modules.UIStates
{
    [Serializable]
    public class UIMyBinding : UIStateBinding<MyComponent, UIMyBinding.StateValue>
    {
        [Serializable]
        public class StateValue
        {
            public int stateId;

            [Range(0f, 1f)]
            public float value;
        }

        public override string TargetProperty => "MyComponent.value";

        protected override string MissingTargetError => "MyComponent target is missing.";

        protected override int GetStateId(StateValue entry) => entry.stateId;

        protected override void Write(MyComponent target, StateValue entry)
        {
            target.value = entry.value;
        }
    }
}
```

Attributes on the `value` field (`[Range]`, `[Min]`, `[TextArea]`) are drawn by the inspector
exactly as written.

Bindings that do not fit the pattern (two targets, computed values) can derive from
`UIStateBinding` directly and implement `BuildCache` / `ApplyInternal` / `HasStateInternal` /
`Validate` / `TargetObject` / `TargetProperty`.

The inspector picks the type up automatically: it appears in the **Add Binding...** menu as
`MyComponent > value`.

## UIStateBindingUtility

| Method | Description |
|---|---|
| `bool BuildLookup<T>(List<T> states, Func<T,int> getStateId, out Dictionary<int,T> lookup, out string error)` | Converts a state list to a lookup, rejecting null entries and duplicate state ids. |

## UIToggleStateAdapter (`MonoBehaviour`)

Maps a `Toggle` onto two states of a view.

| Field | Description |
|---|---|
| `toggle` | The `Toggle` whose `isOn` is followed. |
| `stateView` | The view to drive. |
| `offState` / `onState` | State ids for unchecked / checked. Default 0 / 1. |

It is one-way: changing the state from code does not move the toggle.

## UIEventTriggerAdapter (`MonoBehaviour`)

Drives a `UIStateView` from the pointer and selection events uGUI sends to its object, so a
plain `Button`, `Toggle` or any selectable does not have to be replaced or subclassed. Put it
on the same object as the selectable; if you also have an `EventTrigger` there, both receive
the events and yours keeps working.

The resolved state follows Unity own order
(`Selectable.currentSelectionState`): Disabled, Pressed, Selected, Highlighted, Normal.

| Field | Description |
|---|---|
| `stateView` | The view to drive. |
| `selectable` | Optional. When assigned and not interactable, the disabled state is used. |
| `normalState` / `highlightedState` / `pressedState` / `selectedState` / `disabledState` | State ids, default 0..4. |

| Member | Description |
|---|---|
| `CurrentSelection` | The `UIStateSelection` resolved from the events received so far. |
| `StateView` / `Selectable` | Runtime accessors for the two references. |

```csharp
// Hover / press / selection handled by the adapter, business state by the click handler:
button.onClick.AddListener(() => stateView.SetState(5));
```

Behaviour details:

- Only the left mouse button presses or releases; right/middle clicks are ignored.
- The pressed state survives dragging the pointer out of the element and clears on pointer up,
  matching Unity's `Selectable`.
- Events that resolve to the state that is already applied are skipped, so moving the pointer
  around does not rewrite every binding or raise `StateChanged` again.
- The adapter applies through `TrySetState`, so a state the view does not cover stays silent;
  run **Validate Bindings** to see missing states.
- When the component is disabled the interaction flags are cleared and the normal (or disabled)
  state is written, so a hidden element does not keep a hover state.

Because the adapter writes state ids into the view, a binding that changes `interactable` (or
any other state id written to the same view) competes with it; give the interaction states
their own view or their own id range when both are used.

## Binding types

| Display name | Class | Value type |
|---|---|---|
| `Image.color` | `UIImageColorBinding` | `Color` |
| `Image.sprite` | `UIImageSpriteBinding` | `Sprite` |
| `Graphic.color` | `UIGraphicColorBinding` | `Color` |
| `Graphic.color.a` | `UIGraphicAlphaBinding` | `float` 0..1 |
| `Graphic.canvasRenderer.alpha` | `UIGraphicCanvasRendererAlphaBinding` | `float` 0..1 |
| `Image.color.a` | `UIImageAlphaBinding` | `float` 0..1 |
| `TMP_Text.color` | `UITMPColorBinding` | `Color` |
| `TMP_Text.color.a` | `UITMPAlphaBinding` | `float` 0..1 |
| `TMP_Text.text` | `UITMPTextBinding` | `string` |
| `TMP_Text.fontSize` | `UITMPFontSizeBinding` | `float` |
| `TMP_Text.font` | `UITMPFontBinding` | `TMP_FontAsset` |
| `TMP_Text.fontStyle` | `UITMPFontStyleBinding` | `FontStyles` |
| `RectTransform.sizeDelta` | `UIRectTransformSizeDeltaBinding` | `Vector2` |
| `RectTransform.anchoredPosition` | `UIRectTransformAnchoredPositionBinding` | `Vector2` |
| `CanvasGroup.alpha` | `UICanvasGroupAlphaBinding` | `float` 0..1 |
| `CanvasGroup.interactable` | `UICanvasGroupInteractableBinding` | `bool` |
| `CanvasGroup.blocksRaycasts` | `UICanvasGroupBlocksRaycastsBinding` | `bool` |
| `GameObject.activeSelf` | `UIGameObjectActiveBinding` | `bool` (applied with `SetActive`) |
| `Selectable.interactable` | `UISelectableInteractableBinding` | `bool` |
| `ProceduralImage.color` | `UIProceduralImageColorBinding` | `Color` (optional package) |
| `ProceduralImage.color.a` | `UIProceduralImageAlphaBinding` | `float` 0..1 (optional package) |

Notes:

- `Graphic` bindings accept any `Graphic`: `Image`, `RawImage`, `TMP_Text`, ...
- `Graphic.color.a`, `Image.color.a` and `TMP_Text.color.a` keep the configured RGB and only
  change alpha.
- The two `ProceduralImage` bindings live in the optional assembly
  `MUD.Modules.UIStates.ProceduralUIImage`, which is only compiled when
  `com.joshh.proceduraluiimage` 2.2.0+ is installed (define `PROCEDURAL_UI_IMAGE_ENABLED`).
  `ProceduralImage` extends `Image`, so the `Image.*` and `Graphic.*` bindings work on it too.
- Without that package the two binding types do not exist: they are absent from the
  **Add Binding...** menu, and a serialized binding of those types becomes an empty entry -
  validation reports `Binding index N is null.` and applying a state skips it.
- `Graphic.canvasRenderer.alpha` uses `CanvasRenderer.SetAlpha`, the same mechanism Unity's
  `Toggle` uses for its checkmark; the serialized `color.a` is untouched.
- `GameObject.activeSelf` must not target the `UIStateView` itself or one of its parents.
