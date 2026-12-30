# MUD UIStates

**English** | [简体中文](./README.zh-CN.md) · [Documentation](https://mudv587.github.io/com.mud.modules.uistates/) · [API Reference](./Documentation~/docs/api.md)

Declarative UI state bindings for Unity uGUI. A `UIStateView` holds one state id and a list of
bindings; every binding maps that id to one component property. Applying a state writes all
matched bindings at once - no hierarchy lookups and no object creation at runtime.

```csharp
stateView.SetState(1);        // one id -> colors, sprite, text, size, alpha, interactable ...
```

## Features

- **One id, many properties** - the same state id drives every binding of the view.
- **19 built-in bindings** - `Image.color/sprite/alpha`, `Graphic.color/alpha` (any Graphic),
  `TMP_Text.color/alpha/text/fontSize/font/fontStyle`,
  `RectTransform.sizeDelta/anchoredPosition`,
  `CanvasGroup.alpha/interactable/blocksRaycasts`, `GameObject.activeSelf`,
  `Selectable.interactable`.
- **All-or-nothing apply** - if a required binding has no value for the state, nothing is
  written and `TrySetState` returns `false`.
- **Validation** - missing targets, duplicate state ids, two bindings writing the same property
  of the same target, and required bindings that miss an id from `Allowed States` are reported
  with the binding index.
- **Per-binding enable** - each binding has its own toggle; a disabled binding is skipped when
  a state is applied and ignored by validation.
- **Features-style inspector** - per-binding header shown as `Image.color` with foldout, enable
  toggle and menu (reset, remove, move, copy/paste); searchable add menu grouped by component
  (`Image` > `color`).
- **Event adapter** - `UIEventTriggerAdapter` maps hover / press / selection / disabled onto
  state ids without subclassing `Button` or `Toggle`.
- **Toggle adapter** - maps `Toggle.isOn` onto two states.
- **StateChanged event** - react to applied states (labels, sounds, analytics) without polling.

## Requirements

- Unity **2022.3 LTS** or newer.
- `com.unity.ugui` (uGUI) and `com.unity.textmeshpro` 3.0.9+ (both declared as dependencies).
- Optional: `com.joshh.proceduraluiimage` 2.2.0+ enables the two `ProceduralImage` bindings.

## Installation

### Package Manager (Git URL)

1. Open **Window > Package Manager**.
2. Click **+**.
3. Choose **Add package from git URL...**.
4. Enter:

```text
https://github.com/MUDV587/com.mud.modules.uistates.git#v0.1.0
```

### manifest.json

```json
"com.mud.modules.uistates": "https://github.com/MUDV587/com.mud.modules.uistates.git#v0.1.0"
```

### Embedded in this project

The package lives in `Packages/com.mud.modules.uistates` and is picked up automatically.
No `manifest.json` entry is needed.

## Quick start

1. Add `UIStateView` to a UI object and set **Initial State** (default `0`).
2. Optionally list the supported ids in **Allowed States** (`0, 1, 2`).
3. Press **Add Binding...**, pick a property - for example **Image > color** - then assign the
   target `Image` and fill the state list: `0 = gray`, `1 = blue`.
4. Drive it from code:

```csharp
using MUD.Modules.UIStates;

public void SelectMoveMode() => stateView.SetState(1);
```

5. See [Documentation~/docs](Documentation~/docs/index.md) for the full guide.

## Inspector

Each binding is drawn as a header row with:

- the target property as its title (`Image.color`, `TMP_Text.fontSize`, ...)
- a foldout arrow for its fields
- an enable toggle; disabled bindings are skipped by apply and validation
- a `pane options` menu: **Reset**, **Remove Binding**, **Move Up / Move Down**,
  **Copy Binding**, **Paste Binding As New**, **Paste Values**

The `Bindings` section header menu has **Reset** and **Copy / Paste Settings** for the whole
list. Below the list are **Current State** and **Validate Bindings**, which prints the problems
in an inline box.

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
- `*.color.a` bindings keep the configured RGB and only change alpha.
- The two `ProceduralImage` bindings live in their own optional assembly
  (`MUD.Modules.UIStates.ProceduralUIImage`) that only compiles when
  `com.joshh.proceduraluiimage` is installed; `ProceduralImage` extends `Image`, so the
  `Image.*` and `Graphic.*` bindings work on it as well.
- Without `com.joshh.proceduraluiimage` installed, those two binding types do not exist:
  they are not offered in the **Add Binding...** menu, and a `ProceduralImage` binding
  serialized in a prefab from another project becomes an empty entry - validation reports
  `Binding index N is null.` and the state still applies while skipping that entry.
- `Graphic.color.a` keeps the configured RGB and only changes alpha.
- `Graphic.canvasRenderer.alpha` uses `CanvasRenderer.SetAlpha`, the mechanism Unity's `Toggle`
  uses for its checkmark; the serialized `color.a` is untouched.
- `GameObject.activeSelf` must not target the `UIStateView` itself or one of its parents.

## Scripting

```csharp
// UIStateView
stateView.SetState(id);
bool ok = stateView.TrySetState(id);
stateView.Refresh();
stateView.SetBindings(bindings);
stateView.Reinitialize();        // after changing a binding at runtime
stateView.SetAllowedStates(new[] { 0, 1, 2 });
bool valid = stateView.ValidateBindings();
List<string> errors = stateView.CollectValidationErrors();

// events
stateView.StateChanged += (view, id) => label.text = $"State: {id}";

// UIStateBinding
binding.Enabled = false;   // temporarily take it out of the view
```

The full member list is in [Documentation~/docs/api.md](Documentation~/docs/api.md).

## Samples

`Samples~/UIStatesDemo` is a complete scene with a 13-binding prefab, a 3-state controller, a
`UIToggleStateAdapter` toggle, an Apply button view and a `UIEventTriggerAdapter` hover item
(17 bindings over three views in total).
Import it from the Package Manager's **Samples** section.

## Package layout

```text
Runtime/           UIStateView, UIStateBinding, UIStateBindingUtility
Runtime/Bindings/  the 17 concrete bindings
Runtime/Adapters/  UIEventTriggerAdapter, UIToggleStateAdapter
Editor/            UIStateViewEditor, UIStateBindingSearchDropdown
Tests/Editor/      EditMode tests
Samples~/          UIStates Demo
Documentation~/    mkdocs docs (en + zh)
```

## License

MIT
