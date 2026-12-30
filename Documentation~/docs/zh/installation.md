# 安装

## 环境要求

- Unity **2022.3 LTS** 或更高版本
- `com.unity.ugui`（uGUI）
- `com.unity.textmeshpro` 3.0.9 或更高版本（TMP 系列 Binding 需要）

这两个包已写进本包的依赖，Package Manager 会一并安装。

可选：`com.joshh.proceduraluiimage` 2.2.0 或更高版本会启用两个 `ProceduralImage` Binding
（程序集 `MUD.Modules.UIStates.ProceduralUIImage`，仅在检测到该包时编译，宏
`PROCEDURAL_UI_IMAGE_ENABLED`）。没有它时这两个类型不存在：添加菜单里不会出现，
已序列化的这类 Binding 会变成空条目，校验会报出来、应用状态时跳过。

## Package Manager（Git URL）

1. 打开 **Window > Package Manager**。
2. 点击 **+**。
3. 选择 **Add package from git URL...**。
4. 输入：

```text
https://github.com/MUDV587/com.mud.modules.uistates.git#v0.1.0
```

## manifest.json

```json
"com.mud.modules.uistates": "https://github.com/MUDV587/com.mud.modules.uistates.git#v0.1.0"
```

## 本地嵌入

把包文件夹复制到 `Packages/com.mud.modules.uistates`，Unity 会自动识别，无需写 manifest
条目 —— 本项目就是这种方式。

## 程序集

| 程序集 | 平台 | 内容 |
|---|---|---|
| `MUD.Modules.UIStates` | 全部 | 运行时：`UIStateView`、Binding、适配器 |
| `MUD.Modules.UIStates.Editor` | Editor | 自定义 Inspector、添加菜单 |
| `MUD.Modules.UIStates.Editor.Tests` | Editor | EditMode 测试（`UNITY_INCLUDE_TESTS`） |

## 示例

在 Package Manager 的 **Samples** 中安装 **UIStates Demo**。详见 [示例](samples.md)。
