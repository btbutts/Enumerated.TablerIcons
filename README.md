[[# Tabler Icons

Native Tabler icon wrappers for Avalonia (`net10.0` and newer) and Swift. SVG files are not copied into this repository. They come from the [`tabler-icons`](https://github.com/tabler/tabler-icons) submodule.

Icon names match across both languages: the Tabler icon `trash-x` is `IconTrashX`, and the filled variant is `IconTrashXFilled`.

| Package | Identifier |
| --- | --- |
| NuGet | `Enumerated.TablerIcons.Avalonia` |
| Swift Lib | `EnumeratedTablerIcons` |

License is [License.md](License.md) (MIT, Tabler Icons + the Avalonia wrapper + this repository).

The Avalonia projects under `Avalonia/src` started from [Epacik/tabler-icons-avalonia](https://github.com/Epacik/tabler-icons-avalonia) but has now significantly diverged in that this Solution vendors the Tabler Icon SVG paths into native C#.

The Swift library is `Swift/Sources/EnumeratedTablerIcons`. Both are generated from the submodule when the Avalonia solution builds. When `Enumerated.TablerIcons.Avalonia.Generator` writes the SVG paths into `Swift/Sources/EnumeratedTablerIcons/Generated/Catalog*.swift` it converts the Tabler relative paths to Absolute. This ensures that his library can be easier implemented in cross-platform applications, such as for Android using [`skip`](https://github.com/skiptools/skip) (Native Swift Compilation leveraging Android SDK).

The paths `Enumerated.TablerIcons.Avalonia.Generator` writes to `Avalonia/src/Enumerated.TablerIcons.Avalonia/Generated/{Filled,Outline}.md` are still relative, but the performance gain is not having to rely on `Avalonia.Skia` which can be beneficial for WASM and Native AOT applications.

## Usage

Outline icons keep the Tabler stem with no suffix. A filled twin adds `Filled`. An icon with neither word, such as `IconActivity`, exists only as an outline. `Width` and `Height` apply to every icon. `StrokeWidth` applies to outline strokes. The default stroke is `2`, in Tabler's 24×24 grid, and it scales with the icon unless you change it.

### Avalonia Usage

```xml
<StackPanel xmlns:ti="using:TablerIcons">
  <ti:TablerIcon Icon="IconHeart" Width="24" Height="24" StrokeWidth="2"/>
  <ti:TablerIcon Icon="IconHeartFilled" Width="32" Height="32"/>
  <ti:TablerIcon Icon="IconActivity" Width="24" Height="24" StrokeWidth="1.5"/>
</StackPanel>
```

### Swift Usage

```swift
import EnumeratedTablerIcons
import SwiftUI

TablerIcon(.IconHeart, width: 24, height: 24, strokeWidth: 2)
TablerIcon(.IconHeartFilled, width: 32, height: 32)
TablerIcon(.IconActivity, width: 24, height: 24, strokeWidth: 1.5)
```

](https://github.com/btbutts/Enumerated.TablerIcons/edit/main/README.md)](https://github.com/btbutts/Enumerated.TablerIcons/edit/main/README.md)
