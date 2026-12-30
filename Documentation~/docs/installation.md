# Installation

## Requirements

- Unity **2022.3 LTS** or newer
- `com.unity.ugui` (uGUI)
- `com.unity.textmeshpro` 3.0.9 or newer (for the TMP bindings)

Both packages are listed as package dependencies, so Package Manager installs them with this
package.

Optional: `com.joshh.proceduraluiimage` 2.2.0 or newer enables the two `ProceduralImage`
bindings (assembly `MUD.Modules.UIStates.ProceduralUIImage`, compiled only when the package is
present, define `PROCEDURAL_UI_IMAGE_ENABLED`). Without it those binding types do not exist:
they are not shown in the Add Binding menu, and a serialized binding of that type becomes an
empty entry that validation reports and apply skips.

## Package Manager (Git URL)

1. Open **Window > Package Manager**.
2. Click **+**.
3. Choose **Add package from git URL...**.
4. Enter:

```text
https://github.com/MUDV587/com.mud.modules.uistates.git#v0.1.0
```

## manifest.json

```json
"com.mud.modules.uistates": "https://github.com/MUDV587/com.mud.modules.uistates.git#v0.1.0"
```

## Local (embedded)

Copy the package folder to `Packages/com.mud.modules.uistates`; Unity picks it up without a
manifest entry, as this project does.

## Assemblies

| Assembly | Platforms | Content |
|---|---|---|
| `MUD.Modules.UIStates` | all | runtime: `UIStateView`, bindings, adapter |
| `MUD.Modules.UIStates.Editor` | Editor | custom inspector, add-binding dropdown |
| `MUD.Modules.UIStates.Editor.Tests` | Editor | EditMode tests (`UNITY_INCLUDE_TESTS`) |

## Samples

Install the **UIStates Demo** sample from the Package Manager's **Samples** section. See
[Samples](samples.md).
