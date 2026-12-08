// swift-tools-version: 6.0
// Package.swift stays at the repository root so Swift Package Manager and
// Swift Package Index can resolve https://github.com/btbutts/Enumerated.TablerIcons.git.
// Swift sources live under Swift/Sources. See Project.md.

import PackageDescription

// Skip sets this for its Android compile only, so Apple-only users download nothing from Skip.
let android = Context.environment["TARGET_OS_ANDROID"] ?? "0" != "0"

let package = Package(
    name: "EnumeratedTablerIcons",
    platforms: [
        .macOS(.v14),
        .iOS(.v17),
        .tvOS(.v17),
        .watchOS(.v10),
        .visionOS(.v1),
    ],
    products: [
        .library(
            name: "EnumeratedTablerIcons",
            targets: ["EnumeratedTablerIcons"]
        ),
    ],
    dependencies: android
        ? [.package(url: "https://github.com/skiptools/skip-fuse-ui.git", from: "1.0.0")] : [],
    targets: [
        .target(
            name: "EnumeratedTablerIcons",
            dependencies: android
                ? [.product(name: "SkipFuseUI", package: "skip-fuse-ui", condition: .when(platforms: [.android]))] : [],
            path: "Swift/Sources/EnumeratedTablerIcons",
            swiftSettings: [
                .swiftLanguageMode(.v6),
            ]
        ),
        .executableTarget(
            name: "IconPreview",
            dependencies: ["EnumeratedTablerIcons"],
            path: "Swift/Sources/IconPreview",
            swiftSettings: [
                .swiftLanguageMode(.v6),
            ]
        ),
        .testTarget(
            name: "EnumeratedTablerIconsTests",
            dependencies: ["EnumeratedTablerIcons"],
            path: "Swift/Tests/EnumeratedTablerIconsTests",
            swiftSettings: [
                .swiftLanguageMode(.v6),
            ]
        ),
    ]
)
