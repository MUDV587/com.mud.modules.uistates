# MUD UIStates

`MUD.Modules.UIStates` 通过声明式 Binding 把一个整数状态 id 映射到 UI 组件属性。
`UIStateView` 保存当前 id，并一次性应用所有命中的 Binding —— 运行时不查找层级，也不创建对象。

## 特性

- **一个 id 驱动多个属性**：同一个状态 id 作用于该 View 的所有 Binding
- **19 种内置 Binding**：`Image.color/sprite/alpha`、`Graphic.color/alpha`、
  `TMP_Text.color/alpha/text/fontSize/font/fontStyle`、`RectTransform.sizeDelta/anchoredPosition`、
  `CanvasGroup.alpha/interactable/blocksRaycasts`、`GameObject.activeSelf`、
  `Selectable.interactable`，另有两个可选的 `ProceduralImage` Binding
- **要么全生效，要么不写**：必需 Binding 缺该状态时，整次应用被拒绝
- **配置校验**：目标缺失、stateId 重复、两个 Binding 写同一属性、必需 Binding 缺少
  `Allowed States` 中的状态
- **每个 Binding 独立启用开关**：禁用的 Binding 在应用与校验中都被跳过
- **Features 风格 Inspector**：每个 Binding 一行标题（`Image.color`），含折叠、启用开关、菜单；
  搜索式添加菜单按组件分组
- **`StateChanged` 事件**，以及给 Toggle 用的 `UIToggleStateAdapter`

## 包信息

- **名称**：`com.mud.modules.uistates`
- **Unity**：2022.3 LTS+
- **依赖**：`com.unity.ugui`、`com.unity.textmeshpro`
- **命名空间**：`MUD.Modules.UIStates`

## 接下来

- [安装](installation.md)：Git URL、manifest 条目、环境要求
- [快速开始](quick-start.md)：配置一个 View 并切换状态
- [行为说明](behavior.md)：应用阶段、禁用、校验、事件
- [API 参考](api.md)：全部公开成员与 Binding 列表
- [示例](samples.md)：UIStates Demo 场景
