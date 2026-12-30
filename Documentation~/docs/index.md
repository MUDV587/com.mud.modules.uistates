# MUD UIStates

`MUD.Modules.UIStates` maps one integer state id to UI component properties through
declarative bindings. A `UIStateView` keeps the current id and applies every matching binding
in one call - no hierarchy lookups and no object creation at runtime.

## Highlights

- **One id, many properties** - a single state id drives every binding of the view
- **19 built-in bindings** - `Image.color/sprite/alpha`, `Graphic.color/alpha`,
  `TMP_Text.color/alpha/text/fontSize/font/fontStyle`, `RectTransform.sizeDelta/anchoredPosition`,
  `CanvasGroup.alpha/interactable/blocksRaycasts`, `GameObject.activeSelf`,
  `Selectable.interactable`, plus two optional `ProceduralImage` bindings
- **All-or-nothing apply** - a required binding without a value blocks the whole apply
- **Validation** - missing targets, duplicate state ids, two bindings writing the same
  property, and required bindings that miss an `Allowed States` id
- **Per-binding enable** - disabled bindings are skipped by apply and validation
- **Features-style inspector** - header per binding (`Image.color`) with foldout, enable toggle
  and menu; searchable add menu grouped by component
- **`StateChanged` event** and a `UIToggleStateAdapter` for toggles

## Package

- **Name**: `com.mud.modules.uistates`
- **Unity**: 2022.3 LTS+
- **Dependencies**: `com.unity.ugui`, `com.unity.textmeshpro`
- **Namespace**: `MUD.Modules.UIStates`

## Where to go next

- [Installation](installation.md) - git URL, manifest entry, requirements
- [Quick Start](quick-start.md) - set up a view and switch a state
- [Behavior](behavior.md) - apply phases, disabled bindings, validation, events
- [API Reference](api.md) - every public member and the binding table
- [Samples](samples.md) - the UIStates Demo scene
