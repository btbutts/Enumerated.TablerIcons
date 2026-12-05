# Enumerated.TablerIcons — handoff for a CLI session

Public repo: https://github.com/btbutts/Enumerated.TablerIcons.git
Local solution: `Avalonia/src/Enumerated.TablerIcons.Avalonia.slnx`
Owner: Brian Butts (`btbutts`). Package id `Enumerated.TablerIcons.Avalonia`, version `0.1.0`. Icon namespace stays `TablerIcons`.

This file is the context to continue the Avalonia work. Read `Project.md` and `resources/planning/TablerAvaloniaRefactor.md` before changing the pipeline. Do not revive the Roslyn source generator, SkiaSharp drawing, `Avalonia.Diagnostics`, or `MyToolkit`.

## What the repo is

One monorepo for native Tabler icon wrappers. The only upstream input is the git submodule of SVG files:

- `resources/submodules/tabler-icons` at tag `v3.55.0`, commit `61253b1946364dd4bb187b423eb43ff5b52ed8fd`
- `icons/outline/*.svg` and `icons/filled/*.svg`

Tabler's own framework packages are not used. Community wrappers (`Epacik/tabler-icons-avalonia` and the Swift ports) were the starting point for the control, then diverged. Do not merge or rebase those repos. The Avalonia control started from Epacik's MIT code. Artwork is Paweł Kuna's, MIT. Wrapper copyright is Brian Butts. License text is `License.md`.

Swift is scaffolding only (`Package.swift` at the repo root, sources under `Swift/Sources/EnumeratedTablerIcons`). It is not generated yet. When it is, names must match Avalonia: `IconTrashX` and `IconTrashXFilled`. Swift Package Index needs the root manifest. Skip Fuse (Android) may `import SwiftUI` and `import Foundation` only. No non-Skip dependency. AppKit stays behind `#if canImport(AppKit)`.

## Settled Avalonia design

Consumers must not parse SVG. The published nupkg is a normal library. Native AOT and WASM were the reason.

`Enumerated.TablerIcons.Avalonia.Generator` is a `net10.0` console executable. It is not an analyzer and it is not packed. `dotnet build` of the library project:

1. Builds the generator, unless `DesignTimeBuild` is true.
2. Runs it when `Generated/.generate-stamp` is older than the SVGs or the generator sources. The stamp is gitignored. `.g.cs` files are committed. The tool rewrites a `.g.cs` file only when the bytes change, and it always uses `\n` (not `Environment.NewLine`).
3. Compiles the library and, because `GeneratePackageOnBuild` is true, packs the nupkg.

Generated files, under `Avalonia/src/Enumerated.TablerIcons.Avalonia/Generated/`:

| File | Role |
| --- | --- |
| `Icons.g.cs` | `public enum Icons` plus internal `IconCatalog.Get` |
| `Outline.g.cs` | One method per outline SVG. Returns path strings. |
| `Filled.g.cs` | One method per filled SVG. Returns path strings. |

Those methods return `IconDefinition` / `IconFigure` values. They do not construct `StreamGeometry`. Strings sit in metadata. `IconPainter` calls `StreamGeometry.Parse` the first time that icon is drawn and caches the geometry on that icon. Unused icons stay text.

v3.55.0 contains only `<path>` elements. The generator throws if it sees another shape, a `transform`, or a `stroke-width` other than `2`. One path in `brand-parsinta.svg` has `opacity=".5"`; that opacity is stored and applied with `PushOpacity`.

Paint is per path, after inheritance from the root `<svg>`:

- Outline roots are `fill="none"` and `stroke="currentColor"`. Most figures are `IconPaint.Stroke`.
- A path with `fill="currentColor"` and the inherited stroke is `StrokeAndFill` (`focus-2`).
- A path with `stroke="none"` and a fill is `Fill` (`percentage-20`).
- Filled files are `IconPaint.Fill`.
- Consecutive paths with the same paint and opacity are concatenated into one `d`.

`currentColor` is not stored. The control's `Brush` is the fill and the stroke.

## Names

Kebab-case stem, lowercased, then the character after the start or after `-`/`_` is uppercased, separators removed, prefixed with `Icon`. Filled files get `Filled` appended. Outline files do not get an `Outline` suffix.

| SVG | Member |
| --- | --- |
| `icons/outline/trash-x.svg` | `IconTrashX` |
| `icons/filled/trash-x.svg` | `IconTrashXFilled` |
| `icons/outline/heart.svg` | `IconHeart` |

`IconTrashXOutline` does not exist. Some real Tabler stems already contain the word outline, so `scale-outline.svg` is `IconScaleOutline`. Do not treat the substring `Outline` as a bug.

4,152 outline stems have no filled file. Every filled stem also exists as an outline. A missing filled file means there is no `Filled` enum member. Not a filter that drops icons.

## Public control

Namespace `TablerIcons`. Class `TablerIcon`. Markup extension `TablerIconExtension`.

```xml
xmlns:ti="using:TablerIcons"
<ti:TablerIcon Icon="IconHeart" Width="24" Height="24" StrokeWidth="1"/>
<ti:TablerIcon Icon="IconHeart" Brush="Crimson" Width="24" Height="24" StrokeWidth="1"/>
<ContentControl Content="{ti:TablerIcon IconHeart, Brush=Crimson, Width=24, Height=24, StrokeWidth=1}"/>
```

- `Width` and `Height` are the control size. Default 30. The icon is uniformly scaled into the largest square that fits, then centered.
- Path data stays in the 24×24 grid.
- `StrokeWidth` defaults to `2`, matching Tabler. The pen is created in that grid. Avalonia's matrix is row-vector: `CreateScale * CreateTranslation` applies scale first. The transform scales the pen, so `StrokeWidth="1"` at 24px is a 1px stroke and the same value at 48px is 2px.
- Round cap and round join.
- Filled figures use the brush and a null pen. Stroked figures use a null brush and the pen. Drawing is `DrawingContext.DrawGeometry` only.
- The nupkg references Avalonia 12.2.1. It does not reference SkiaSharp. Verified by reading the packed assembly.

## Projects

```
Avalonia/src/Enumerated.TablerIcons.Avalonia/                  packed library, net10.0
Avalonia/src/Enumerated.TablerIcons.Avalonia.Generator/        build tool, not packed
Avalonia/src/Enumerated.TablerIcons.Avalonia.Preview/          unpackaged icon browser
Avalonia/src/Enumerated.TablerIcons.Avalonia.Preview.Desktop/  desktop host for the browser
Avalonia/tests/Enumerated.TablerIcons.Avalonia/                headless render tests, xUnit v3
Avalonia/tests/Enumerated.TablerIcons.Avalonia.Generator/      catalog tests, xUnit v2
```

Preview is the UI that lists icons and edits stroke, width, and height. Preview.Desktop is only `Program.cs` plus `Avalonia.Desktop`; it failed restore earlier only because it references Preview. Neither project is packed.

Avalonia 12 deleted the `Avalonia.Diagnostics` package (last nuget version is 11.3.23). The preview never called dev tools, so the reference was removed rather than replaced with `AvaloniaUI.DiagnosticsSupport`. `MyToolkit` 2.5.16 was a Silverlight-era `ObservableCollectionView` used only for the icon filter. Search now refills an `ObservableCollection`. The commented pager was deleted.

`global.json` asks for SDK `10.0.100` with `latestMajor` roll-forward. `Directory.Build.props` pins `AvaloniaVersion` to `12.2.1`.

## Tests

```bash
dotnet test Avalonia/src/Enumerated.TablerIcons.Avalonia.slnx -c Release
```

Generator tests (`Avalonia/tests/Enumerated.TablerIcons.Avalonia.Generator`):

- Load every SVG through `SvgCatalog`.
- Paired stems `trash-x`, `heart`, `star`, `home`, `user`, `brand-github` have both members.
- Outline-only stems `abacus`, `activity`, `arrow-narrow-up`, `focus-2`, `percentage-20`, `brand-parsinta`, `acorn`, `abc` have no filled member.
- `IconTrashX` is stroke, `IconTrashXFilled` is fill, `IconFocus2` is mixed, `IconPercentage20` is mixed, `IconBrandParsinta` keeps opacity `0.5`.
- `Program.Main` against the submodule matches the committed `Generated/*.g.cs` bytes, aside from newline normalization.

Library tests (`Avalonia/tests/Enumerated.TablerIcons.Avalonia`):

- The same 20 icons (12 paired members + 8 outline-only).
- Each icon can be assigned, and `Width`, `Height`, `StrokeWidth`, and `Brush` round-trip.
- `TablerIconExtension` builds the control used by the markup sample.
- Headless Skia (`UseHeadlessDrawing = false`) draws each icon.
- Red vs blue brushes change pixel color. `StrokeWidth` 1 vs 8 changes outline coverage. 24×24 vs 80×48 changes the ink bounds.

The library test project is an xUnit v3 executable (`OutputType` Exe, `UseMicrosoftTestingPlatformRunner`, `TestingPlatformDotnetTestSupport`) because `Avalonia.Headless.XUnit` 12.2.1 depends on `xunit.v3` 3.2.2. The generator tests stay on xUnit 2.9.3. Do not add an `xunit` 2.x package next to `Avalonia.Headless.XUnit`; `FactAttribute` then exists twice.

Inside `Enumerated.TablerIcons.Avalonia.Tests` and `...Preview`, the namespace contains a segment named `Avalonia`, so `Avalonia.Threading` and `Avalonia.Thickness` bind to this repo. Use `global::Avalonia`.

`InternalsVisibleTo` on the generator is `Enumerated.TablerIcons.Avalonia.Generator.Tests`.

## Commands

```bash
git clone --recurse-submodules https://github.com/btbutts/Enumerated.TablerIcons.git
dotnet build Avalonia/src/Enumerated.TablerIcons.Avalonia.slnx -c Debug
dotnet test Avalonia/src/Enumerated.TablerIcons.Avalonia.slnx -c Release
```

Bump icons by moving the submodule pin, then `dotnet build`. Commit the regenerated `.g.cs` files if they changed. Package version stays independent of the Tabler tag.

## Do not

- Parse SVG in a consuming project or ship the generator as an analyzer.
- Eagerly construct thousands of `StreamGeometry` objects in static field initializers.
- Put `<circle>` / `<rect>` support back unless a future pin actually contains them. The generator should keep failing on unexpected elements.
- Reference SkiaSharp from the packed library.
- Reference `Avalonia.Diagnostics` at the Avalonia 12 version. It is not on nuget.
- Bring back `MyToolkit`.
- Rename outline icons to `IconHeartOutline`. The sample and the tests use `IconHeart`.
- Pack Preview, Preview.Desktop, or the generator.

## Not done

- Swift generator and asset catalog. Same names, Skip-friendly, `Package.swift` stays at the repo root.
- A NuGet push. The nupkg is produced locally by `GeneratePackageOnBuild`.
- Replacing the preview's full-catalog `Enum.GetValues` reflection. That is fine for the dev app. The packed library does not reflect.
