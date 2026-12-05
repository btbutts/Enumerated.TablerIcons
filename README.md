# Enumerated.TablerIcons

Native Tabler icon wrappers for Avalonia (`net10.0`) and Swift. SVG files are not copied into this repository. They come from the `tabler-icons` submodule pinned at **v3.55.0**.

Icon names match across both languages: the Tabler icon `trash-x` is `IconTrashX`, and the filled variant is `IconTrashXFilled`.

| Package | Identifier |
| --- | --- |
| NuGet | `Enumerated.TablerIcons.Avalonia` |
| Swift product | `EnumeratedTablerIcons` |

```bash
git clone --recurse-submodules https://github.com/btbutts/Enumerated.TablerIcons.git
```

Layout, the Swift Package Index rules, and the Skip/Android constraints are in [Project.md](Project.md). Build and preview commands are in [Contributing.md](Contributing.md). License is [License.md](License.md) (MIT, Tabler Icons + the Avalonia wrapper + this repository).

The Avalonia projects under `Avalonia/src` started from [Epacik/tabler-icons-avalonia](https://github.com/Epacik/tabler-icons-avalonia). The Swift library is `Swift/Sources/EnumeratedTablerIcons`. Both are generated from the submodule when the Avalonia solution builds.

## Usage

Outline icons keep the Tabler stem with no suffix. A filled twin adds `Filled`. An icon with neither word, such as `IconActivity`, exists only as an outline. `Width` and `Height` apply to every icon. `StrokeWidth` applies to outline strokes. The default stroke is `2`, in Tabler's 24×24 grid, and it scales with the icon unless you change it.

```xml
<StackPanel xmlns:ti="using:TablerIcons">
  <ti:TablerIcon Icon="IconHeart" Width="24" Height="24" StrokeWidth="2"/>
  <ti:TablerIcon Icon="IconHeartFilled" Width="32" Height="32"/>
  <ti:TablerIcon Icon="IconActivity" Width="24" Height="24" StrokeWidth="1.5"/>
</StackPanel>
```

```swift
import EnumeratedTablerIcons
import SwiftUI

TablerIcon(.IconHeart, width: 24, height: 24, strokeWidth: 2)
TablerIcon(.IconHeartFilled, width: 32, height: 32)
TablerIcon(.IconActivity, width: 24, height: 24, strokeWidth: 1.5)
```

