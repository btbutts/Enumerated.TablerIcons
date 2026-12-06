# Contributing

Clone the repository, then the submodule:

```bash
git clone https://github.com/btbutts/Enumerated.TablerIcons.git
git submodule update --init --depth 1
```

## Prerequisites

<a id="install-dotnet"></a>
### .NET

Install the [.NET 10 SDK](https://dotnet.microsoft.com/en-us/download). `global.json` rolls forward to a newer installed SDK. The Avalonia projects target `net10.0`.

### Swift on Windows

Install Visual Studio Community 2022 or 2026, including the Windows 11 SDK and the x64 and ARM64 C++ toolchains, then install the Swift toolchain.

```pwsh
winget install -e --id Microsoft.VisualStudio.Community --force --custom `
"--add Microsoft.VisualStudio.Component.Windows11SDK.22621 `
--add Microsoft.VisualStudio.Component.VC.Tools.x86.x64 `
--add Microsoft.VisualStudio.Component.VC.Tools.ARM64" --source winget

winget install --id Swift.Toolchain -e --source winget
```

The Apple device and simulator commands further down use `xcrun` and only run on macOS.

### Swift on macOS

Install Xcode `xcode-select --install`. It supplies the Swift toolchain and the platform SDKs. Install the .NET 10 SDK from [dotnet.microsoft.com/download](https://dotnet.microsoft.com/en-us/download) when you also build the Avalonia projects or regenerate icons.

## C#

<a id="build-solution"></a>
### Build the solution

```bash
dotnet build Avalonia/src/Enumerated.TablerIcons.Avalonia.slnx -c Release
```

That C# build runs `Enumerated.TablerIcons.Avalonia.Generator` first. The generator rewrites `Avalonia/src/Enumerated.TablerIcons.Avalonia/Generated/*.g.cs` and `Swift/Sources/EnumeratedTablerIcons/Generated/*.swift` from the `tabler-icons` submodule when those outputs are out of date.

> [!IMPORTANT]
> The Generator's output C# paths remain _relative_ like their SVG sources.
>
> Its swift paths were converted to _absolute_ because the `EnumeratedTablerIcons` library aims to be compatible for both AppKit and SwiftUI projects, including for Android via [`skip`](https://github.com/skiptools/skip).

## Avalonia

> [!NOTE]
> You can skip to the **Swift** section below if you are not interested in the C# Avalonia package.

### Run the tests:
All 6,898 Icons (as of Tabler's release 3.55.0) are tested, which on a M4 Max, takes about 20 seconds to complete.

```bash
dotnet test Avalonia/src/Enumerated.TablerIcons.Avalonia.slnx -c Release
```

`Avalonia/tests/Enumerated.TablerIcons.Avalonia.Generator` checks the catalog and the generated files. `Avalonia/tests/Enumerated.TablerIcons.Avalonia` renders a fixed sample and checks width, height, stroke width, and brush.

### Open the desktop catalog to check that the icons render:

```bash
dotnet run --project Avalonia/src/Enumerated.TablerIcons.Avalonia.Preview.Desktop/Enumerated.TablerIcons.Avalonia.Preview.Desktop.csproj -c Release
```

## Swift

`EnumeratedTablerIcons` is the library.<br>
`IconPreview` is a macOS SwiftUI catalog and is not linked into the library.

>[!IMPORTANT]
>If you move the tabler-icons pin, you must run the C# project to regenerate the absolute path converted `Swift/Sources/EnumeratedTablerIcons/Generated/*.swift` files.
>
>You must have `.NET` 10 or 11 installed (see: [.NET](#install-dotnet) above).<br>
>Then see the [Build C# Solution](#build-solution) section above.

### Run the tests:
All 6,898 Icons (as of Tabler's release 3.55.0) are tested, which on a M4 Max, takes about 25 seconds to complete.

```bash
swift test --filter EnumeratedTablerIconsTests
```

### Open the desktop catalog to check that the icons render (runtime optimized):

```bash
export MacSDK="$(xcrun --sdk macosx --show-sdk-path)"
env -u SDKROOT swift build \
  -c release --build-system swiftbuild \
  --product IconPreview \
  --triple arm64-apple-macosx14.0 \
  --sdk "$MacSDK"
IconPreviewBin="$(env -u SDKROOT swift build \
  -c release --build-system swiftbuild \
  --show-bin-path \
  --product IconPreview \
  --triple arm64-apple-macosx14.0 \
  --sdk "$MacSDK")/IconPreview"

"$IconPreviewBin"
```

`env -u SDKROOT` keeps the iOS or other selected SDK from leaking into the package manifest. Add `--product EnumeratedTablerIcons` to any command below when you want only the static library.

<details>
<summary>macOS</summary>

```bash
env -u SDKROOT swift build -c release \
  --triple arm64-apple-macosx14.0 \
  --sdk $(xcrun --sdk macosx --show-sdk-path)
```

</details>

<details>
<summary>iOS / iPadOS (device)</summary>

```bash
env -u SDKROOT swift build -c release \
  --triple arm64-apple-ios17.0 \
  --sdk $(xcrun --sdk iphoneos --show-sdk-path)
```

</details>

<details>
<summary>iOS / iPadOS (simulator)</summary>

```bash
env -u SDKROOT swift build -c release \
  --triple arm64-apple-ios17.0-simulator \
  --sdk $(xcrun --sdk iphonesimulator --show-sdk-path)
```

</details>

<details>
<summary>tvOS (device)</summary>

```bash
env -u SDKROOT swift build -c release \
  --triple arm64-apple-tvos17.0 \
  --sdk $(xcrun --sdk appletvos --show-sdk-path)
```

</details>

<details>
<summary>tvOS (simulator)</summary>

```bash
env -u SDKROOT swift build -c release \
  --triple arm64-apple-tvos17.0-simulator \
  --sdk $(xcrun --sdk appletvsimulator --show-sdk-path)
```

</details>

<details>
<summary>watchOS (device)</summary>

```bash
env -u SDKROOT swift build -c release \
  --triple arm64-apple-watchos10.0 \
  --sdk $(xcrun --sdk watchos --show-sdk-path)
```

</details>

<details>
<summary>watchOS (simulator)</summary>

```bash
env -u SDKROOT swift build -c release \
  --triple arm64-apple-watchos10.0-simulator \
  --sdk $(xcrun --sdk watchsimulator --show-sdk-path)
```

</details>

<details>
<summary>visionOS (device)</summary>

```bash
env -u SDKROOT swift build -c release \
  --triple arm64-apple-xros1.0 \
  --sdk $(xcrun --sdk xros --show-sdk-path)
```

</details>

<details>
<summary>visionOS (simulator)</summary>

```bash
env -u SDKROOT swift build -c release \
  --triple arm64-apple-xros1.0-simulator \
  --sdk $(xcrun --sdk xrsimulator --show-sdk-path)
```

</details>
