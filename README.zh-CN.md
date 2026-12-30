# MUD UIStates

[English](./README.md) | **简体中文** · [在线文档](https://mudv587.github.io/com.mud.modules.uistates/) · [API 参考](./Documentation~/docs/zh/api.md)

Unity uGUI 的声明式 UI 状态绑定。`UIStateView` 保存一个状态 id 和一串 Binding，
每个 Binding 把该 id 映射到一个组件属性。应用状态时一次性写入所有命中的 Binding，
运行时不查找层级，也不创建对象。

```csharp
stateView.SetState(1);        // 一个 id -> 颜色、精灵、文本、尺寸、透明度、可交互……
```

## 特性

- **一个 id 驱动多个属性**：同一个状态 id 作用于该 View 的所有 Binding。
- **19 种内置 Binding**：`Image.color/sprite/alpha`、`Graphic.color/alpha`（任意 Graphic）、
  `TMP_Text.color/alpha/text/fontSize/font/fontStyle`、`RectTransform.sizeDelta/anchoredPosition`、
  `CanvasGroup.alpha/interactable/blocksRaycasts`、`GameObject.activeSelf`、
  `Selectable.interactable`。
- **要么全生效，要么不写**：必需 Binding 缺少该状态时，不写入任何属性，`TrySetState` 返回 `false`。
- **配置校验**：目标缺失、stateId 重复、两个 Binding 写同一目标的同一属性、
  必需 Binding 缺少 `Allowed States` 中的状态，都会带 Binding 序号报错。
- **每个 Binding 独立启用开关**：关闭的 Binding 在应用与校验中都被跳过。
- **Features 风格 Inspector**：每个 Binding 一行标题显示为 `Image.color`（折叠、启用开关、
  菜单：重置/移除/上下移动/复制粘贴）；搜索式添加菜单按组件分组（`Image` > `color`）。
- **事件适配器**：`UIEventTriggerAdapter` 把悬停 / 按下 / 选中 / 禁用映射成状态 id，
  无需继承 `Button` 或 `Toggle`。
- **Toggle 适配器**：把 `Toggle.isOn` 映射成两个状态。
- **StateChanged 事件**：状态应用成功后回调，适合刷新文本、音效、埋点，无需轮询。

## 环境要求

- Unity **2022.3 LTS** 或更高版本。
- `com.unity.ugui`（uGUI）与 `com.unity.textmeshpro` 3.0.9+（都已写进依赖）。
- 可选：`com.joshh.proceduraluiimage` 2.2.0+，装了才会多出两个 `ProceduralImage` Binding。

## 安装

### Package Manager（Git URL）

1. 打开 **Window > Package Manager**。
2. 点击 **+**。
3. 选择 **Add package from git URL...**。
4. 输入：

```text
https://github.com/MUDV587/com.mud.modules.uistates.git#v0.1.0
```

### manifest.json

```json
"com.mud.modules.uistates": "https://github.com/MUDV587/com.mud.modules.uistates.git#v0.1.0"
```

### 本地嵌入

包就在 `Packages/com.mud.modules.uistates`，Unity 会自动识别，无需改 `manifest.json`。

## 快速开始

1. 在 UI 对象上添加 `UIStateView`，设置 **Initial State**（默认 `0`）。
2. 可选地在 **Allowed States** 里列出支持的状态 id（`0, 1, 2`）。
3. 点击 **Add Binding...** 选择属性（例如 **Image > color**），拖入目标 `Image`，
   填写状态列表：`0 = 灰色`、`1 = 蓝色`。
4. 在业务代码里切换：

```csharp
using MUD.Modules.UIStates;

public void SelectMoveMode() => stateView.SetState(1);
```

5. 完整说明见 [Documentation~/docs](Documentation~/docs/zh/index.md)。

## Inspector

每个 Binding 绘制为一行标题栏：

- 标题是目标属性（`Image.color`、`TMP_Text.fontSize`……）
- 折叠箭头展开它的字段
- 启用开关；关闭的 Binding 在应用与校验中都被跳过
- `pane options` 菜单：**Reset**、**Remove Binding**、**Move Up / Move Down**、
  **Copy Binding**、**Paste Binding As New**、**Paste Values**

`Bindings` 节标题菜单提供整组的 **Reset** 与 **Copy / Paste Settings**。
列表下方是 **Current State** 与 **Validate Bindings**，校验结果会以红框列在 Inspector 里。

## Binding 类型

| 显示名 | 类 | 值类型 |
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
| `GameObject.activeSelf` | `UIGameObjectActiveBinding` | `bool`（用 `SetActive` 应用） |
| `Selectable.interactable` | `UISelectableInteractableBinding` | `bool` |
| `ProceduralImage.color` | `UIProceduralImageColorBinding` | `Color`（可选包） |
| `ProceduralImage.color.a` | `UIProceduralImageAlphaBinding` | `float` 0..1（可选包） |

说明：

- `Graphic` 系列适用于任意 `Graphic`：`Image`、`RawImage`、`TMP_Text` 等。
- `*.color.a` 类 Binding 只改 alpha，保留已配置的 RGB。
- 两个 `ProceduralImage` Binding 在单独的可选程序集
  （`MUD.Modules.UIStates.ProceduralUIImage`）里，只有装了
  `com.joshh.proceduraluiimage` 才会编译；由于 `ProceduralImage` 继承 `Image`，
  `Image.*` / `Graphic.*` Binding 同样可以作用于它。
- 未安装 `com.joshh.proceduraluiimage` 时这两个类型不存在：**Add Binding...** 菜单里不会出现；
  别人项目里序列化好的 `ProceduralImage` Binding 会变成空条目 —— 校验会报
  `Binding index N is null.`，应用状态时跳过该条目，其余 Binding 仍正常工作。
- `Graphic.color.a` 保留已配置的 RGB，只改 alpha。
- `Graphic.canvasRenderer.alpha` 走 `CanvasRenderer.SetAlpha`，与 Unity `Toggle` 隐藏
  checkmark 的机制相同；序列化的 `color.a` 不变。
- `GameObject.activeSelf` 不要以 `UIStateView` 自身或其父节点为目标。

## 代码使用

```csharp
// UIStateView
stateView.SetState(id);
bool ok = stateView.TrySetState(id);
stateView.Refresh();
stateView.SetBindings(bindings);
stateView.Reinitialize();        // 运行时改过 Binding 后调用
stateView.SetAllowedStates(new[] { 0, 1, 2 });
bool valid = stateView.ValidateBindings();
List<string> errors = stateView.CollectValidationErrors();

// 事件
stateView.StateChanged += (view, id) => label.text = $"State: {id}";

// UIStateBinding
binding.Enabled = false;   // 临时把它移出这个 View
```

完整成员见 [Documentation~/docs/zh/api.md](Documentation~/docs/zh/api.md)。

## 示例

`Samples~/UIStatesDemo` 是一个完整场景：13 个 Binding 的 prefab、三状态控制器、
`UIToggleStateAdapter` 驱动的 Toggle、Apply 按钮的 View，以及挂 `UIEventTriggerAdapter` 的
悬停项（三个 View 合计 17 个 Binding）。
在 Package Manager 的 **Samples** 中导入即可。

## 包结构

```text
Runtime/           UIStateView、UIStateBinding、UIStateBindingUtility
Runtime/Bindings/  17 个具体 Binding
Runtime/Adapters/  UIEventTriggerAdapter、UIToggleStateAdapter
Editor/            UIStateViewEditor、UIStateBindingSearchDropdown
Tests/Editor/      EditMode 测试
Samples~/          UIStates Demo
Documentation~/    mkdocs 文档（中英）
```

## 许可证

MIT
