# API 参考

命名空间：`MUD.Modules.UIStates`（运行时程序集 `MUD.Modules.UIStates`）。

## UIStateView（`MonoBehaviour`）

保存当前状态 id 与 Binding 列表。每个拥有一组视觉状态的对象挂一个即可。

### 属性

| 成员 | 类型 | 说明 |
|---|---|---|
| `InitialState` | `int` | `Initialize()` 应用的状态，序列化为 **Initial State**。 |
| `AllowedStates` | `IReadOnlyList<int>` | 可选的支持状态集合，序列化为 **Allowed States**；为空表示不检查。 |
| `CurrentState` | `int` | 最近一次成功应用的状态 id（应用前为 0）。 |
| `Bindings` | `IReadOnlyList<UIStateBinding>` | 已配置的 Binding，按应用顺序。 |
| `IsConfigured` | `bool` | `Initialize()` 时校验是否通过。 |

### 方法

| 方法 | 说明 |
|---|---|
| `void Initialize()` | 校验 Binding、构建缓存并应用 `InitialState`。`Awake()` 会调用；可重复调用。 |
| `void SetState(int stateId)` | 应用状态，失败时输出警告。 |
| `bool TrySetState(int stateId)` | 应用状态；必需 Binding 缺该状态或配置无效时返回 `false` 且不写入任何属性。 |
| `void Refresh()` | 重新应用 `CurrentState`。 |
| `bool ValidateBindings()` | 逐条记录配置问题，并返回是否全部通过。 |
| `List<string> CollectValidationErrors()` | 以消息列表返回同样的配置问题。 |
| `void SetBindings(IEnumerable<UIStateBinding>)` | 替换 Binding 列表；缓存与校验在下次应用时重建。 |
| `void Reinitialize()` | 清掉缓存的校验结果与 Binding 缓存后重新初始化，并重新应用初始状态。运行时改了 Binding（例如切换 `Enabled`）后调用。 |
| `void SetAllowedStates(IEnumerable<int>)` | 替换允许的状态集合（自动去重）。 |

### 事件

| 事件 | 签名 | 说明 |
|---|---|---|
| `StateChanged` | `(UIStateView view, int stateId)` | 状态成功应用后触发（含初始状态）；预检查失败不触发。 |

```csharp
void OnEnable() => stateView.StateChanged += HandleStateChanged;
void OnDisable() => stateView.StateChanged -= HandleStateChanged;

void HandleStateChanged(UIStateView view, int stateId) => label.text = $"State: {stateId}";
```

## UIStateBinding（抽象）

一个 Binding 把某个组件属性按 stateId 映射到一组值。具体类型见下文 Binding 列表。
它们都继承自 `UIStateBinding<TTarget, TEntry>`，由它提供目标字段、状态列表、查表缓存与校验；
子类只需要提供属性名、缺少目标的报错信息、`GetStateId` 与 `Write`。

| 成员 | 类型 | 说明 |
|---|---|---|
| `Enabled` | `bool`（可读写） | 为 false 时：必需预检查、应用、校验都会跳过它。 |
| `Required` | `bool`（可读写） | 为 true 时该 Binding 必须覆盖被应用的状态 id。 |
| `TargetObject` | `UnityEngine.Object` | 写入的目标对象，用于检测同一属性被重复写入。 |
| `TargetProperty` | `string` | 写入的属性名，如 `Image.color`。 |
| `DisplayName` | `string` | Inspector 与添加菜单中显示的名字，默认取 `TargetProperty`，可重写。 |
| `void Initialize()` | | 构建状态查表缓存，首次使用时自动调用。 |
| `bool HasState(int stateId)` | | 是否配置了该状态。 |
| `void Apply(int stateId)` | | 写入该状态的值。 |
| `bool Validate(out string error)` | | 检查目标引用与状态列表。 |

### 自定义 Binding

内置 Binding 都继承自 `UIStateBinding<TTarget, TEntry>`，目标字段、状态列表、查表缓存与校验都由它负责。
新增一种 Binding 只需要声明条目类型和写入方式：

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

`value` 上的特性（`[Range]`、`[Min]`、`[TextArea]`）会按原样在 Inspector 中生效。

如果不符合这个模式（多个目标、计算值等），可以直接继承 `UIStateBinding`，自行实现
`BuildCache` / `ApplyInternal` / `HasStateInternal` / `Validate` / `TargetObject` /
`TargetProperty`。

Inspector 会自动发现该类型，在 **Add Binding...** 菜单里显示为 `MyComponent > value`。

## UIStateBindingUtility

| 方法 | 说明 |
|---|---|
| `bool BuildLookup<T>(List<T> states, Func<T,int> getStateId, out Dictionary<int,T> lookup, out string error)` | 把状态列表转为查表，拒绝 null 条目和重复 stateId。 |

## UIToggleStateAdapter（`MonoBehaviour`）

把 `Toggle` 映射到 View 的两个状态。

| 字段 | 说明 |
|---|---|
| `toggle` | 被监听的 `Toggle`。 |
| `stateView` | 被驱动的 View。 |
| `offState` / `onState` | 未勾选 / 勾选对应的状态 id，默认 0 / 1。 |

它是单向的：代码改状态不会回写 Toggle 的勾选。

## UIEventTriggerAdapter（`MonoBehaviour`）

根据 uGUI 发给该对象的指针与选中事件驱动 `UIStateView`，
这样普通的 `Button`、`Toggle` 或其他 Selectable 不需要替换、也不需要继承。
把它挂在 Selectable 所在的同一个对象上即可；如果该对象上本来就有 `EventTrigger`，
两者都会收到事件，你自己的回调不受影响。

解析出的状态顺序与 Unity 的 `Selectable.currentSelectionState` 一致：
Disabled、Pressed、Selected、Highlighted、Normal。

| 字段 | 说明 |
|---|---|
| `stateView` | 被驱动的 View。 |
| `selectable` | 可选；赋值后，不可交互时使用 disabled 状态。 |
| `normalState` / `highlightedState` / `pressedState` / `selectedState` / `disabledState` | 状态 id，默认 0..4。 |

| 成员 | 说明 |
|---|---|
| `CurrentSelection` | 根据已收到的事件解析出的 `UIStateSelection`。 |
| `StateView` / `Selectable` | 两个引用的运行时读写入口。 |

```csharp
// 悬停 / 按下 / 选中交给 Adapter，业务状态交给点击回调：
button.onClick.AddListener(() => stateView.SetState(5));
```

行为细节：

- 只有鼠标左键会触发按下 / 抬起，右键、中键会被忽略。
- 按下后把指针拖出仍然保持 Pressed，直到抬起才清除，与 Unity 的 `Selectable` 一致。
- 解析结果与上次已应用的状态相同时会跳过，指针移动不会反复重写 Binding 或重复触发
  `StateChanged`。
- 通过 `TrySetState` 应用，因此 View 没覆盖某状态时不会刷警告；缺哪些状态用
  **Validate Bindings** 看。
- 组件被禁用时会清空交互标志并写回 Normal（或 Disabled），隐藏中的元素不会保留悬停状态。

由于 Adapter 是往同一个 View 写状态 id，如果该 View 上还有 Binding 改 `interactable`
（或其他被同一 View 写入的状态），两者会互相覆盖；同时使用时给交互状态单独的 View 或 id 区间。

## Binding 列表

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

- `Graphic` 系列绑定适用于任意 `Graphic`：`Image`、`RawImage`、`TMP_Text` 等。
- `Graphic.color.a`、`Image.color.a`、`TMP_Text.color.a` 保留已配置的 RGB，只改 alpha。
- 两个 `ProceduralImage` Binding 在可选程序集 `MUD.Modules.UIStates.ProceduralUIImage`
  中，只有安装了 `com.joshh.proceduraluiimage` 2.2.0+ 才会编译（宏 `PROCEDURAL_UI_IMAGE_ENABLED`）；
  `ProceduralImage` 继承自 `Image`，所以 `Image.*` / `Graphic.*` Binding 对它同样有效。
- 没装该包时这两个类型不存在：**Add Binding...** 菜单里不会出现；已序列化的这类 Binding
  会变成空条目 —— 校验报 `Binding index N is null.`，应用状态时跳过它。
- `Graphic.canvasRenderer.alpha` 走 `CanvasRenderer.SetAlpha`，与 Unity `Toggle` 隐藏 checkmark
  的方式一致；序列化的 `color.a` 不变。
- `GameObject.activeSelf` 不要以 `UIStateView` 自身或其父节点为目标。
