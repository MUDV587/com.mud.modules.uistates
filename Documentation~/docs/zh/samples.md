# 示例

## UIStates Demo

`Samples~/UIStatesDemo` 是一个可直接运行的场景：

```text
Scenes/UIStatesDemo.unity          Canvas、标题、按钮、Toggle、Apply 按钮与状态文本
Prefabs/ToggleItem.prefab          被状态驱动的列表项（13 个 Binding）
Scripts/UIStatesDemoController.cs  按钮 -> TrySetState，状态文本 <- StateChanged
```

在 **Package Manager > MUD.Modules.UIStates > Samples** 导入，打开场景进入 Play。
三个状态（`0 = Normal`、`1 = Selected`、`2 = Disabled`）由按钮以及经过
`UIToggleStateAdapter` 的 Toggle 切换。

演示内容：

- 一个 `UIStateView` 上的 13 个 Binding（颜色、精灵、文本、字号/字重、透明度、射线阻挡、
  RectTransform 尺寸与位置），并设置 `Allowed States = 0,1,2`
- 用 `UIToggleStateAdapter` 把 Toggle 映射到两个状态
- 第二个 `UIStateView`（Apply 按钮）带 2 个 Binding：`Selectable.interactable`
  在状态 2 禁用按钮，`Graphic.color` 把文字调暗
- `Current state` 文本跟随 `UIStateView.StateChanged`
- 一个挂着 `UIEventTriggerAdapter` 的普通 `Button`（`HoverItem`）：悬停 / 按下 / 选中 /
  `interactable = false` 分别映射到状态 0..4，文字直接显示状态名

三个 `UIStateView`（prefab 行、Apply 按钮、HoverItem）合计 17 个 Binding。
每个 Binding 在各状态下的取值见示例内的 README。
