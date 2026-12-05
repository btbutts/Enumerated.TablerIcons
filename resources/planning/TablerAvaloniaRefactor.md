# Avalonia catalog refactor

Blueprint for `Enumerated.TablerIcons.Avalonia`. The package compiles path data into the assembly. Consuming projects, including Native AOT and WASM, do not parse SVG and do not run a generator.

`Project.md` stays on the previous generator description until the last milestone. Update it only after `dotnet build` of this layout has succeeded.

## Why

The Roslyn generator parsed every SVG while this library compiled, and the control redrew icons by calling `SKPath.ParseSvgPathData` on every frame through a Skia lease. That costs IDE and build time here, costs CPU in WASM, and pulls SkiaSharp into a library that should stay on `Avalonia.Media` so it trims for Native AOT.

Tabler icons are `currentColor` paths in a 24×24 grid. v3.55.0 has no `<circle>`, `<rect>`, or other shape elements. One outline file (`brand-parsinta.svg`) sets `opacity=".5"` on a single path. A few outline files mix stroke and fill inside one SVG (`focus-2`, `percentage-20`). Filled files are fill only. 4,152 outline stems have no filled file. Every filled stem also exists as an outline.

## Build

One `dotnet build` of `Enumerated.TablerIcons.Avalonia` (or `dotnet pack`, which builds first):

1. Build `Enumerated.TablerIcons.Avalonia.Generator` as a `net10.0` executable. It is not a Roslyn analyzer and it is not packed.
2. Run it. It reads `resources/submodules/tabler-icons/icons/{outline,filled}` and overwrites the generated sources if their contents changed.
3. Compile those sources plus the control into `Enumerated.TablerIcons.Avalonia.dll`, and pack the nupkg when packing is enabled.

Design-time builds skip step 2 (`DesignTimeBuild`). A normal build skips step 2 when `Generated/.generate-stamp` is newer than the SVGs and the generator sources. The stamp is gitignored. The `.g.cs` files are committed. The tool does not rewrite a `.g.cs` file whose bytes did not change, so an unchanged pin does not dirty git.

Bumping the submodule and running `dotnet build` is the whole update procedure.

## Generated sources

Written to `Avalonia/src/Enumerated.TablerIcons.Avalonia/Generated/`.

| File | Contents |
| --- | --- |
| `Icons.g.cs` | `public enum Icons` plus `IconCatalog.Get`. |
| `Outline.g.cs` | One method per outline icon. Returns path strings. |
| `Filled.g.cs` | One method per filled icon. Returns path strings. |

Names match the existing convention, which is also what the preview and the usage sample call:

| SVG | Member |
| --- | --- |
| `icons/outline/trash-x.svg` | `IconTrashX` |
| `icons/filled/trash-x.svg` | `IconTrashXFilled` |
| `icons/outline/heart.svg` | `IconHeart` |

There is no `IconHeartOutline`. A stem with no filled file has no `Filled` member.

The methods return `IconDefinition` values that hold SVG path `d` text and a paint flag (`Stroke`, `Fill`, or `StrokeAndFill`). They do not construct `StreamGeometry`. Strings live in metadata and allocate nothing until that icon is drawn. Consecutive paths with the same paint and opacity are concatenated into one `d`. Mixed paint stays an ordered figure list. Opacity other than 1 is stored on that figure.

`StreamGeometry.Parse` runs once, inside `IconPainter`, the first time that icon is drawn, and the geometry is cached on that icon alone.

## Draw contract

`TablerIcon` keeps the sample surface:

```xml
xmlns:ti="using:TablerIcons"

<ti:TablerIcon Icon="IconHeart" Width="24" Height="24" StrokeWidth="1"/>
<ti:TablerIcon Icon="IconHeart" Brush="Crimson" Width="24" Height="24" StrokeWidth="1"/>
<ContentControl Content="{ti:TablerIcon IconHeart, Width=24, Height=24, StrokeWidth=1}"/>
<ContentControl Content="{ti:TablerIcon IconHeart, Brush=Crimson, Width=24, Height=24, StrokeWidth=1}"/>
```

- `Width` and `Height` are the control's layout size. The icon is uniformly scaled into the largest square that fits, centered.
- Path data stays in the 24×24 grid.
- `StrokeWidth` is the stroke in that grid. Default is `2`, which matches Tabler's `stroke-width`. At 24×24, `StrokeWidth="1"` is a 1px stroke. At 48×48 the same value is 2px, so the stroke stays in proportion.
- `Brush` is both the fill and the stroke. `currentColor` is not stored.
- Filled figures pass the brush and a null pen. Stroked figures pass a null brush and a round `Pen`. `DrawingContext.DrawGeometry` is the only renderer. No Skia lease.

## Projects under `Avalonia/src/`

```
Avalonia/src/
  Directory.Build.props
  Enumerated.TablerIcons.Avalonia.slnx
  Enumerated.TablerIcons.Avalonia/                  packed library, net10.0
    TablerIcon.cs
    TablerIconExtension.cs
    IconDefinition.cs
    IconPainter.cs
    Generated/{Icons,Outline,Filled}.g.cs
  Enumerated.TablerIcons.Avalonia.Generator/        net10.0 console tool, not packed
  Enumerated.TablerIcons.Avalonia.Preview/          dev browser, not packed
  Enumerated.TablerIcons.Avalonia.Preview.Desktop/  desktop host, not packed
```

Removed from the library: `SvgData.cs`, `TablerIconDrawOperation.cs`, `TablerIconSource.cs`, `TablerIconSourceExtension.cs`, `Extensions.cs`, `TablerIcon.axaml`, `copyIcons.ps1`, `copyIcons.bat`, and the analyzer `.props`. The generator project is repurposed in place. Its Roslyn `IIncrementalGenerator` is deleted.

The generator fails the build if a future pin adds a non-path shape or a `stroke-width` other than `2`. Those are not representable by this catalog without a deliberate model change.

## Milestones

- [x] Planning blueprint (this file)
- [x] Generator is a `net10.0` console app and writes `Icons.g.cs`, `Outline.g.cs`, and `Filled.g.cs`
- [x] Library draws from path strings through a lazy `StreamGeometry` cache, with `Icon`, `StrokeWidth`, `Width`, `Height`, and `Brush`
- [x] `dotnet build` runs the tool before compile; the nupkg does not contain the tool, the analyzer, or SkiaSharp
- [x] Obsolete SVG and Skia files are gone; Preview and Preview.Desktop stay unpackable
- [x] `dotnet build` succeeds, `IconTrashX` / `IconTrashXFilled` / `IconHeart` exist, and a mixed-paint icon keeps more than one figure
- [x] `Project.md` describes this pipeline instead of the Roslyn generator and the `obj/` SVG staging copy

Verified with `dotnet build` of the solution in Release. The nupkg contains the library assembly, `License.md`, and `README.md` only. The assembly references `StreamGeometry` and does not reference SkiaSharp. A headless pass parsed all 6,959 generated path strings. A second build skips `GenerateTablerIcons` while the stamp is current.
