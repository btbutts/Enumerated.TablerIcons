# Contributing

Clone the repository, then the submodule:

```bash
git clone https://github.com/btbutts/Enumerated.TablerIcons.git
git submodule update --init --depth 1
```

## Prerequisites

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

## Avalonia

Build the solution:

```bash
dotnet build Avalonia/src/Enumerated.TablerIcons.Avalonia.slnx -c Release
```

That build runs `Enumerated.TablerIcons.Avalonia.Generator` first. The generator rewrites `Avalonia/src/Enumerated.TablerIcons.Avalonia/Generated/*.g.cs` and `Swift/Sources/EnumeratedTablerIcons/Generated/*.swift` from the `tabler-icons` submodule when those outputs are out of date.

> [!NOTE]
> You can skip to the **Swift** section below if you are not interested in the C# Avalonia package.

Open the desktop catalog to check that the icons render:

```bash
dotnet run --project Avalonia/src/Enumerated.TablerIcons.Avalonia.Preview.Desktop/Enumerated.TablerIcons.Avalonia.Preview.Desktop.csproj -c Release
```

Run the tests:

```bash
dotnet test Avalonia/src/Enumerated.TablerIcons.Avalonia.slnx -c Release
```

`Avalonia/tests/Enumerated.TablerIcons.Avalonia.Generator` checks the catalog and the generated files. `Avalonia/tests/Enumerated.TablerIcons.Avalonia` renders a fixed sample and checks width, height, stroke width, and brush.

## Swift

`Package.swift` is at the repository root. `EnumeratedTablerIcons` is the library. `IconPreview` is a macOS SwiftUI catalog and is not linked into the library.

Run the preview:

```bash
export MacSDK="$(xcrun --sdk macosx --show-sdk-path)"
env -u SDKROOT swift build -c release --build-system swiftbuild \
  --product IconPreview \
  --triple arm64-apple-macosx14.0 \
  --sdk "$MacSDK"
IconPreviewBin="$(env -u SDKROOT swift build -c release --build-system swiftbuild \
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
