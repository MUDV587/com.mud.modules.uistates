# 快速开始

一个 View 通过一串 Binding 把一个整数状态 id 映射到组件属性。

## 1. 添加 View

在承载视觉状态的对象上添加 `UIStateView`，设置 **Initial State**（默认 `0`）。

可选地在 **Allowed States** 里填写这个 View 支持的状态 id，例如 `0, 1, 2`。非空时
**Validate Bindings** 会检查每个必需 Binding 是否覆盖了全部这些状态。

## 2. 添加 Binding

点击 **Add Binding...**，在搜索菜单里按属性选择。条目按组件分组、以属性命名，例如 **Image > color**：

| 菜单条目 | 写入 |
|---|---|
| Image > color | `Image.color` |
| Image > sprite | `Image.sprite` |
| Graphic > color | `Graphic.color`（任意 Graphic：Image、RawImage、TMP_Text…） |
| Graphic > color.a | `Graphic.color` 的 alpha（保留 RGB） |
| Graphic > canvasRenderer.alpha | `Graphic.canvasRenderer` 的 alpha |
| TMP_Text > color / text / fontSize / font / fontStyle | 对应的 TMP 属性 |
| RectTransform > sizeDelta / anchoredPosition | 对应的 RectTransform 属性 |
| CanvasGroup > alpha / interactable / blocksRaycasts | 对应的 CanvasGroup 属性 |
| GameObject > activeSelf | `GameObject.SetActive` |
| Selectable > interactable | `Selectable.interactable` |

每个 Binding 保存目标组件和一组 `stateId -> 值` 条目，例如 `Image > color` 配
`0 = 灰色`、`1 = 蓝色`。

Binding 的标题栏显示它的名字（`Image.color`），并包含：

- 折叠箭头，展开它的字段
- 启用开关 —— 关闭后该 Binding 在应用与校验中都被跳过
- `pane options` 菜单：**Reset**、**Remove Binding**、**Move Up / Move Down**、
  **Copy Binding**、**Paste Binding As New**、**Paste Values**

`Bindings` 节标题的菜单提供整组的 **Reset** 与 **Copy / Paste Settings**。

## 3. 驱动

```csharp
using MUD.Modules.UIStates;

stateView.SetState(0);          // 例如 关闭
stateView.SetState(1);          // 例如 开启

bool ok = stateView.TrySetState(2);   // 不输出警告，自行判断结果
```

无法应用时 `SetState` 输出警告。配置无效、或某个必需 Binding 没有该状态时，状态无法应用。

## 4. 监听变化

```csharp
void OnEnable() => stateView.StateChanged += HandleStateChanged;
void OnDisable() => stateView.StateChanged -= HandleStateChanged;

void HandleStateChanged(UIStateView view, int stateId) => label.text = $"State: {stateId}";
```

## 5. 可选：Toggle

在 Toggle 上添加 `UIToggleStateAdapter`，指定 `Toggle` 与 `UIStateView`，
设置 `offState` / `onState`（默认 `0` / `1`）。
