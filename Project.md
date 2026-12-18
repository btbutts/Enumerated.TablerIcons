# Enumerated.TablerIcons

One repository for native Tabler icon wrappers. The SVG files stay in the upstream [tabler-icons](https://github.com/tabler/tabler-icons) submodule. This repo only owns the Avalonia and Swift projections of those files.

## Why this layout

Community wrappers (`TablerIcons.Avalonia`, the various Swift ports) copy icons into their own trees and then fall behind. Their histories have diverged far enough that rebasing onto `tabler/tabler-icons` is not practical, and none of Tabler's framework packages are useful here. The only input that matters is the SVG paths:

- `resources/submodules/tabler-icons/icons/outline/*.svg`
- `resources/submodules/tabler-icons/icons/filled/*.svg`

Updating icons is `git submodule update` (or a pin bump) followed by a rebuild. Nothing in Tabler's own source has to merge into this repo.

## Names

Published identifiers are prefixed so they do not collide with the upstream Tabler name or with `TablerIcons.Avalonia` on NuGet.

| Surface | Name |
| --- | --- |
| GitHub repository | `Enumerated.TablerIcons` |
| NuGet package / Avalonia assembly | `Enumerated.TablerIcons.Avalonia` |
| Solution | `Avalonia/src/Enumerated.TablerIcons.Avalonia.slnx` |
| Swift package (Swift Package Index product) | `EnumeratedTablerIcons` |
| C# icon namespace | `TablerIcons` (kept so generated members stay `IconTrashX`) |

Projects, all under `Avalonia/src/`:

- `Enumerated.TablerIcons.Avalonia`
- `Enumerated.TablerIcons.Avalonia.Generator`
- `Enumerated.TablerIcons.Avalonia.Preview`
- `Enumerated.TablerIcons.Avalonia.Preview.Desktop`
- `Enumerated.TablerIcons.Avalonia.Visual`

The public icon namespace stays `TablerIcons` on purpose. Renaming the assembly does not rename `IconTrashX`.

## Icon identifiers

Official Tabler names are kebab-case (`trash-x`). Both languages expose the same identifier the existing Avalonia generator already produces:

1. Split the file stem on `-` and `_`.
2. Pascal-case each segment.
3. Prefix `Icon`.
4. Filled variants get a `Filled` suffix.

| SVG | Identifier |
| --- | --- |
| `icons/outline/trash-x.svg` | `IconTrashX` |
| `icons/filled/trash-x.svg` | `IconTrashXFilled` |

The Avalonia library emits that identifier from the SVG stem. Filled variants are a separate enum member with a `Filled` suffix, not a renamed file. The Swift sources come from the same generator and use the same names, so a call site can use one name in both codebases.

## Submodule pin

| | |
| --- | --- |
| Path | `resources/submodules/tabler-icons` |
| URL | `https://github.com/tabler/tabler-icons.git` |
| Release | `v3.59.0` |
| Commit | `c703485ba549bed90bbaae32d87b74f794f97f9f` |

The gitlink is pinned to that commit. `.gitmodules` does not track a moving branch. Bump the pin on purpose when a newer Tabler release should ship.

Clone with the icons present:

```bash
git clone --recurse-submodules https://github.com/btbutts/Enumerated.TablerIcons.git
```

If the repo is already cloned:

```bash
git submodule update --init --recursive
```

## Repository layout

```
/
├── License.md
├── README.md
├── Contributing.md                        # build, test, and preview commands
├── Project.md
├── Package.swift                          # Swift package manifest (repository root; see below)
├── global.json                            # .NET SDK 10 or newer
├── resources/submodules/tabler-icons/     # git submodule, SVG source of truth
├── Avalonia/
│   ├── src/
│   │   ├── Directory.Build.props                          # Avalonia versions, icon paths
│   │   ├── Enumerated.TablerIcons.Avalonia.slnx
│   │   ├── Enumerated.TablerIcons.Avalonia/               # packed library; Generated/*.g.cs committed
│   │   ├── Enumerated.TablerIcons.Avalonia.Generator/     # net10.0 console tool, not packed
│   │   ├── Enumerated.TablerIcons.Avalonia.Preview/       # icon catalog UI, not packed
│   │   ├── Enumerated.TablerIcons.Avalonia.Preview.Desktop/ # desktop host for Preview
│   │   └── Enumerated.TablerIcons.Avalonia.Visual/        # visual check window, not packed
│   └── tests/                                             # generator and library tests
└── Swift/
    ├── Sources/EnumeratedTablerIcons/     # Swift library (not a second package root)
    ├── Sources/IconPreview/               # macOS icon catalog
    └── Tests/EnumeratedTablerIconsTests/
```

## Avalonia / .NET

- The library, preview, desktop, and visual projects target `net10.0`. `global.json` rolls forward to a newer installed SDK. The library, and so the NuGet package, requires Avalonia `12.0.1` or newer (`AvaloniaVersion` in `Avalonia/src/Directory.Build.props`). The preview apps and library tests run on `12.2.2` (`AvaloniaPreviewVersion`).
- `Enumerated.TablerIcons.Avalonia.Generator` is a `net10.0` console tool. It is not a Roslyn analyzer, it is not a runtime dependency, and it is not packed into the nupkg.
- `dotnet build` of the library (and `dotnet pack`, which builds first) runs that tool before `CoreCompile`, unless `DesignTimeBuild` is set. The tool reads the submodule and overwrites `Avalonia/src/Enumerated.TablerIcons.Avalonia/Generated/Icons.g.cs`, `Outline.g.cs`, and `Filled.g.cs` when their contents change. A gitignored `Generated/.generate-stamp` makes the next unchanged build skip the tool.
- Those files hold SVG path `d` strings and a stroke/fill flag. They do not construct `StreamGeometry`. The control parses a geometry the first time that icon is drawn and caches it. `StrokeWidth`, `Width`, `Height`, and `Brush` are applied at draw time through `Avalonia.Media`, not SkiaSharp.
- Outline stems keep the unsuffixed name (`icons/outline/heart.svg` is `IconHeart`). Filled stems are `IconHeartFilled`. There is no `IconHeartOutline`.
- The public control is `TablerIcons.TablerIcon`. `Width` and `Height` size the control. The path stays in the 24×24 grid and is scaled uniformly into that rect. `StrokeWidth` defaults to `2`. The pen thickness is in that same grid, so it scales with the icon.
- NuGet metadata: package id `Enumerated.TablerIcons.Avalonia`, license file `License.md`, repository `https://github.com/btbutts/Enumerated.TablerIcons`. Package version starts at `0.1.0` and is independent from the Tabler release pin (`v3.59.0` is the icon catalog, not the wrapper version).
- Preview and Preview.Desktop stay in the solution for browsing icons, and Visual for checking rendering by eye. All three are `IsPackable=false`. Preview and Preview.Desktop do not reference `Avalonia.Diagnostics` (removed in Avalonia 12) or `MyToolkit`.

Tests:

```bash
dotnet test Avalonia/src/Enumerated.TablerIcons.Avalonia.slnx -c Release
```

- `Avalonia/tests/Enumerated.TablerIcons.Avalonia.Generator` checks the catalog rules and that the generated C# and Swift files match a fresh generator run.
- `Avalonia/tests/Enumerated.TablerIcons.Avalonia` renders icons headlessly and checks `Width`, `Height`, `StrokeWidth`, and `Brush`. Locally it covers every icon. On GitHub Actions (`GITHUB_ACTIONS=true`) it covers a fixed sample of 20 (pairs plus outline-only).

The build contract and the file list live in [resources/planning/TablerAvaloniaRefactor.md](resources/planning/TablerAvaloniaRefactor.md). A CLI handoff is in [resources/planning/GrokCliHandoff.md](resources/planning/GrokCliHandoff.md).

The Avalonia control code started from [Epacik/tabler-icons-avalonia](https://github.com/Epacik/tabler-icons-avalonia) (Damian 'Epat' Kuśmierz). Icon artwork is Paweł Kuna's Tabler Icons. Both are MIT; see [License.md](License.md).

## Swift

The Swift package reads the same submodule through the Avalonia generator. `dotnet build Avalonia/src/Enumerated.TablerIcons.Avalonia.Generator` rewrites both `Avalonia/src/Enumerated.TablerIcons.Avalonia/Generated/*.g.cs` and `Swift/Sources/EnumeratedTablerIcons/Generated/*.swift`. The C# files keep the original SVG `d` strings. The Swift files store those paths as absolute `M`/`L`/`C`/`Z` commands in the 24×24 grid. Quadratics are exact cubics. Arcs are cubics of at most 90 degrees. Stroke width is not stored.

`public enum Icons` has one case per icon, with the same names as the Avalonia enum: `IconTrashX` and `IconTrashXFilled`. `TablerIcon` is the SwiftUI view. Its `width`, `height`, and `strokeWidth` are independent. `strokeWidth` is in the 24-unit grid, so it scales with the icon unless the caller changes it. AppKit drawing is `TablerIcon.nsImage`, compiled only with `#if canImport(AppKit)`.

`IconPreview` is a second target in the same root `Package.swift`, not part of the library. It depends on `EnumeratedTablerIcons`. The library does not depend on it. Run it on macOS with `swift run IconPreview`. It is a SwiftUI window for scrolling the whole catalog, with search, stroke width, and icon width and height. A name longer than 20 characters breaks onto a second line just before the capital letter closest to its midpoint, so `IconLayoutDistributeHorizontalFilled` shows `HorizontalFilled` under `IconLayoutDistribute`. Every cell reserves two lines, and the first line stays on the same row as names that do not wrap. The package declares macOS 14, and also iOS 17, tvOS 17, watchOS 10, and visionOS 1 so the library can be built for those platforms. The preview executable only opens a window on macOS.

After the generator has written the Swift files, compile the package with the Swift toolchain. `Package.swift` stays at the repository root and has no dependencies outside an Android build (see Skip below). The generator does not have to run again until the submodule pin or the generator changes.

Swift tests:

```bash
swift test --filter EnumeratedTablerIconsTests
```

They follow the same rule as the library tests: every icon locally, the sample of 20 on GitHub Actions.

### Swift Package Index

The package has to be indexable later. Requirements applied here:

- The repository is public.
- `Package.swift` is in the **repository root**, not under `Swift/`. Swift Package Manager and Swift Package Index both resolve a remote git URL from the root manifest. Sources still live under `Swift/Sources/EnumeratedTablerIcons` via the target `path`.
- Tools version is Swift 6.0 (built with the Swift 6.x toolchain, including Swift 6.3).
- The product name is `EnumeratedTablerIcons`.
- A semantic-version tag is required before the index will list it. Do not tag until `swift package dump-package` prints valid JSON and the package compiles.
- Package URLs used by the index include the `https://` scheme and the `.git` suffix: `https://github.com/btbutts/Enumerated.TablerIcons.git`.
- No dependencies for Apple platforms. Keep it that way unless a dependency is known to compile for every platform this package claims.

### Skip (Android)

The first consumer is a Swift mobile app built with [Skip](https://github.com/skiptools/skip) (Skip Fuse / Swift SDK for Android), which transpiles Swift into Kotlin and Jetpack Compose. Constraints for this library:

- Shared code may `import SwiftUI` and `import Foundation`.
- Do not take a dependency that is not Skip-friendly. If a dependency cannot cross to Android, it has to be split into two graphs; that split is what this package is trying to avoid.
- AppKit-only API (`TablerIcon.nsImage`) stays behind `#if canImport(AppKit)` so the Android build does not see it.
- The one dependency is [skip-fuse-ui](https://github.com/skiptools/skip-fuse-ui), and only for Android. `Package.swift` adds it when `TARGET_OS_ANDROID` is set, which Skip does for its Android compile, so Apple-only users download nothing from Skip.
- `TablerIconAndroid.swift` (`#if os(Android)`) conforms `TablerIcon` to `SkipUIBridging` so Skip can draw it. The package does not use Skip's build plugin.

## License

[License.md](License.md) is the MIT license used by `tabler/tabler-icons` and by `Epacik/tabler-icons-avalonia` (the Avalonia license already included the Tabler copyright). Brian Butts is added as a copyright holder for this repository's wrapper code. The icon SVGs remain Paweł Kuna's work under the same MIT terms and travel with the submodule; do not relicense them.
