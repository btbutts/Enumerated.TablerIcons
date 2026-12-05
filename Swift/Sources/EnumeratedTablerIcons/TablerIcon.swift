import SwiftUI

/// SwiftUI view for one enumerated Tabler icon.
///
/// Rendering is not implemented yet. The Avalonia generator is the template:
/// index the submodule SVGs at build time and project each one to `Icons`.
/// AppKit helpers, when added, stay behind `#if canImport(AppKit)` so a
/// Skip / Android build of this package does not take an AppKit dependency.
public struct TablerIcon: View {
    public var icon: Icons

    public init(icon: Icons) {
        self.icon = icon
    }

    public var body: some View {
        EmptyView()
            .accessibilityLabel(Text(icon.rawValue))
    }
}
