# Samples

## UIStates Demo

`Samples~/UIStatesDemo` is a full working scene:

```text
Scenes/UIStatesDemo.unity           Canvas, header, buttons, toggle, Apply button, state label
Prefabs/ToggleItem.prefab           the state-bound row (13 bindings)
Scripts/UIStatesDemoController.cs   buttons -> TrySetState, label <- StateChanged
```

Import it from **Package Manager > MUD.Modules.UIStates > Samples**, open the scene and press
Play. Three states (`0 = Normal`, `1 = Selected`, `2 = Disabled`) are switched by the buttons
and by the toggle, which goes through `UIToggleStateAdapter`.

What it demonstrates:

- 13 bindings on one `UIStateView` (colors, sprite, text, font size/style, alpha, raycast
  blocking, RectTransform size and position) with `Allowed States = 0,1,2`
- `UIToggleStateAdapter` mapping a `Toggle` onto two states
- a second `UIStateView` (the Apply button) with 2 bindings: `Selectable.interactable`
  disables the button in state 2 and `Graphic.color` dims its label
- the `Current state` label following `UIStateView.StateChanged`
- a `HoverItem` with `UIEventTriggerAdapter` on a plain `Button`: pointer enter / press /
  selection / `interactable = false` map to states 0..4 and the label shows the state name

17 bindings in total over three `UIStateView`s (the prefab row, the Apply button and the
HoverItem). The sample README lists every binding and its value per state.
