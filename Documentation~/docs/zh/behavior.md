# 行为说明

## 生命周期

1. `Awake()` 调用 `Initialize()`。
2. `Initialize()` 校验 Binding、构建各自的状态查表，并应用 `InitialState`。
3. `SetState(id)` / `TrySetState(id)` 应用状态。
4. `Refresh()` 重新应用 `CurrentState`。

## 应用状态

分两个阶段，失败时不会出现半更新：

1. **预检查**：所有 `required = true` 的 Binding 都必须包含该 stateId，否则返回 `false`
   且不写入任何属性。
2. **应用**：包含该 stateId 的 Binding 各自写入自己的值。

`required = false` 的 Binding 若缺少该状态则跳过，目标保持原值。

## 被禁用的 Binding

每个 Binding 有一个 `Enabled` 开关（Inspector 标题栏上的勾选框）。关闭后它会被完全忽略：

- 必需状态预检查跳过它
- 应用状态时不写入它的目标
- `ValidateBindings()` / `CollectValidationErrors()` 跳过它

适合保留配置的同时临时停用某个 Binding。

## 校验

`ValidateBindings()` 会记录每一条问题，存在问题时返回 false。
`CollectValidationErrors()` 以列表形式返回同样的消息。

检查项：

- 列表中没有 null 条目
- 每个 Binding 的目标引用已赋值
- 同一 Binding 的状态列表内没有重复 `stateId`
- 没有两个 Binding 写同一目标的同一属性
  （`TargetObject` + `TargetProperty`，例如 `Image` + `Image.color`）
- `Allowed States` 非空时：每个 `required = true` 的 Binding 都覆盖它的全部状态，
  且 `Initial State` 在列表内

错误日志带 Binding 序号。未填写 `Allowed States` 时，某个具体 stateId 是否完整
只在该状态被应用时检查。

## 注意事项

- `UIGameObjectActiveBinding` 不要以 `UIStateView` 自身或其父节点为目标。
- Binding 配置在运行时视为只读；修改后需要调用 `Reinitialize()`（或 `SetBindings`），
  它会重建缓存与校验。
- 若 `Initialize()` 时校验失败，`TrySetState` 会一直返回 `false`，直到修好配置并再次调用
  `Reinitialize()` / `Initialize()`。
- 多个 Binding 写同一目标的同一属性会被校验报出；运行时以靠后的 Binding 为准。

## 事件

状态成功应用后触发 `StateChanged`（包括 `Initialize()` 里的初始状态应用），参数为
`(UIStateView view, int stateId)`。预检查失败的状态不会触发。事件在所有 Binding
写入完成后才触发，处理函数里读到的是新值。
