# Quick Start

A view binds one integer state id to component properties through a list of bindings.

## 1. Add the view

Add `UIStateView` to the object that owns the visual states, and set **Initial State**
(`0` by default).

Optionally fill **Allowed States** with the ids the view supports, e.g. `0, 1, 2`. When it is
not empty, **Validate Bindings** checks that every required binding covers all of them.

## 2. Add bindings

Press **Add Binding...** and pick a property from the search menu. Entries are grouped by
component and named by property, e.g. **Image > color**:

| Menu entry | Writes |
|---|---|
| Image > color | `Image.color` |
| Image > sprite | `Image.sprite` |
| Graphic > color | `Graphic.color` (any Graphic: Image, RawImage, TMP_Text, ...) |
| Graphic > color.a | alpha of `Graphic.color` (RGB kept) |
| Graphic > canvasRenderer.alpha | `Graphic.canvasRenderer` alpha |
| TMP_Text > color / text / fontSize / font / fontStyle | the TMP property |
| RectTransform > sizeDelta / anchoredPosition | the RectTransform property |
| CanvasGroup > alpha / interactable / blocksRaycasts | the CanvasGroup property |
| GameObject > activeSelf | `GameObject.SetActive` |
| Selectable > interactable | `Selectable.interactable` |

Each binding stores the target component and a list of `stateId -> value` entries. For example
`Image > color` with `0 = gray`, `1 = blue`.

The header row of a binding shows its display name (`Image.color`) with:

- a foldout arrow to expand its fields
- an enable toggle - a disabled binding is skipped by apply and validation
- a `pane options` menu: **Reset**, **Remove Binding**, **Move Up / Move Down**,
  **Copy Binding**, **Paste Binding As New**, **Paste Values**

The `Bindings` section header menu offers **Reset** and **Copy / Paste Settings** for the whole
list.

## 3. Drive it

```csharp
using MUD.Modules.UIStates;

stateView.SetState(0);          // e.g. off
stateView.SetState(1);          // e.g. on

bool ok = stateView.TrySetState(2);   // no warning, check the result yourself
```

`SetState` logs a warning when the state cannot be applied. A state cannot be applied when the
configuration is invalid, or a required binding has no value for that id.

## 4. React to changes

```csharp
void OnEnable() => stateView.StateChanged += HandleStateChanged;
void OnDisable() => stateView.StateChanged -= HandleStateChanged;

void HandleStateChanged(UIStateView view, int stateId) => label.text = $"State: {stateId}";
```

## 5. Optional: Toggle

Add `UIToggleStateAdapter` to the toggle object, assign `Toggle` and `UIStateView`, and set
`offState` / `onState` (default `0` / `1`).
