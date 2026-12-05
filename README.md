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

Layout, the Swift Package Index rules, and the Skip/Android constraints are in [Project.md](Project.md). License is [License.md](License.md) (MIT, Tabler Icons + the Avalonia wrapper + this repository).

The Avalonia projects under `Avalonia/src` are a renamed import of [Epacik/tabler-icons-avalonia](https://github.com/Epacik/tabler-icons-avalonia). The Swift target under `Swift/Sources/EnumeratedTablerIcons` is scaffolding; generation lands after the Avalonia build path is finished.
