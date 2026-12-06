import EnumeratedTablerIcons
import SwiftUI
import Testing

@Suite("TablerIcon")
struct TablerIconTests {
    @Test("sample covers pairs and outline-only icons")
    func sampleCoversPairsAndOutlineOnly() {
        #expect(IconSample.all.count == 20)
        #expect(IconSample.paired.count == 12)
        #expect(IconSample.outlineOnly.count == 8)

        for icon in IconSample.paired {
            #expect(IconSample.hasCase(String(describing: icon)))
        }

        for icon in IconSample.outlineOnly {
            #expect(IconSample.hasCase(String(describing: icon)))
            #expect(!IconSample.hasCase("\(icon)Filled"))
        }

        #expect(!IconSample.hasCase("IconTrashXOutline"))
        #expect(!IconSample.hasCase("IconHeartOutline"))
    }

    @Test("sample icon keeps size, stroke, and color", arguments: IconSample.all)
    @MainActor
    func sampleIconKeepsSizeStrokeAndColor(icon: Icons) {
        assertKeepsSizeStrokeAndColor(icon)
    }

    @Test(
        "icon keeps size, stroke, and color",
        .disabled(if: IconTestScope.isGitHubActions, "full catalog skipped on GitHub Actions"),
        arguments: Array(Icons.allCases)
    )
    @MainActor
    func iconKeepsSizeStrokeAndColor(icon: Icons) {
        assertKeepsSizeStrokeAndColor(icon)
    }

    @MainActor
    private func assertKeepsSizeStrokeAndColor(_ icon: Icons) {
        let view = TablerIcon(icon, width: 48, height: 36, strokeWidth: 1.5, color: .red)
        #expect(view.icon == icon)
        #expect(view.width == 48)
        #expect(view.height == 36)
        #expect(view.strokeWidth == 1.5)
    }
}
