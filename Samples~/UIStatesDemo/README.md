# UIStates Demo

Three `UIStateView`s in one scene: a 13-binding list row with three states
(`0 = Normal`, `1 = Selected`, `2 = Disabled`), an Apply button and a hover item driven by a
plain `Button` + `UIEventTriggerAdapter` (17 bindings in total).

## Contents

```text
Scenes/UIStatesDemo.unity           Canvas, header, buttons, toggle, Apply button, state label
Prefabs/ToggleItem.prefab           the state-bound row (13 bindings)
Scripts/UIStatesDemoController.cs   buttons -> TrySetState, label <- StateChanged
```

## Open it

1. Import the sample from **Package Manager > MUD.Modules.UIStates > Samples**.
2. Open `UIStatesDemo.unity` and press Play.
3. Press **Normal / Selected / Disabled**, or the **Selected (toggle)** checkbox.

## What each piece shows

| Piece | What it demonstrates |
|---|---|
| `ToggleItem` prefab | 13 bindings on one `UIStateView`, `Allowed States = 0,1,2` |
| `Selected (toggle)` | `UIToggleStateAdapter` (`offState = 0`, `onState = 1`) |
| `Apply` button | a second `UIStateView` with `UISelectableInteractableBinding` + `UIGraphicColorBinding` |
| `Current state` label | `UIStateView.StateChanged` event |
| `Normal / Selected / Disabled` | plain `button.onClick -> TrySetState(id)` |
| `HoverItem` | `UIEventTriggerAdapter` on a plain `Button`: hover, press, select and disabled mapped to states 0..4 |

The row, the Apply button and the hover item are three separate `UIStateView`s; only the row
and the Apply button share the three business states above.

## Bindings on the ToggleItem prefab

State id                          | 0 (Normal)  | 1 (Selected) | 2 (Disabled)
----------------------------------|-------------|--------------|-------------
`Image.color` (Background)        | dark gray   | blue         | darker gray
`GameObject` active (Border)      | off         | on           | off
`Image.color` (Icon)              | gray        | white        | dim gray
`Image.sprite` (Swatch)           | circle      | checkmark    | rounded box
`TMP_Text.color` (Label)          | light gray  | white        | gray
`TMP_Text.text` (Label)           | "Normal"    | "Selected"   | "Disabled"
`TMP_Text.fontSize` (Label)       | 20          | 22           | 18
`TMP_Text.fontStyle` (Label)      | Normal      | Bold         | Normal
`CanvasGroup.alpha`               | 1           | 1            | 0.5
`CanvasGroup.interactable`        | true        | true         | false
`CanvasGroup.blocksRaycasts`      | true        | true         | false
`RectTransform.sizeDelta`         | 260x56      | 260x56       | 260x48
`RectTransform.anchoredPosition`  | (40,-110)   | (40,-110)    | (46,-110)

The Apply view adds two more bindings: `Selectable.interactable` is `true, true, false`, so the
button stops answering clicks in the Disabled state, and `UIGraphicColorBinding` dims its label
in state 2. The second view uses one state id on any number of components, just like the row.

## HoverItem (UIEventTriggerAdapter)

A plain `Button` (no subclass) with `UIStateView` + `UIEventTriggerAdapter`:

| State id | Interaction | Look |
|---|---|---|
| 0 | Normal | dark gray |
| 1 | Highlighted (pointer inside) | lighter gray |
| 2 | Pressed (pointer down) | blue |
| 3 | Selected (EventSystem selection) | teal |
| 4 | Disabled (`Button.interactable = false`) | darker gray |

The label shows the state name. The adapter follows Unity's own selection order
(Disabled, Pressed, Selected, Highlighted, Normal), so clicking the item leaves it Selected
until the EventSystem selection is cleared.

Run **Validate Bindings** in the inspector on any view: all report no errors.
