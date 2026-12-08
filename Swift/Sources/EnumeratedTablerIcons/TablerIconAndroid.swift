#if os(Android)
import SkipSwiftUI
import SkipUI

/// Skip draws only views that conform to `SkipUIBridging`. Its build plugin normally adds this; it is written here so the package needs no plugin.
extension TablerIcon: SkipUIBridging {
    public nonisolated var Java_view: any SkipUI.View {
        MainActor.assumeIsolated { UncheckedView(view: body.Java_viewOrEmpty) }.view
    }
}

private struct UncheckedView: @unchecked Sendable {
    let view: any SkipUI.View
}
#endif
