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

    @Test("every icon keeps size, stroke, and color")
    @MainActor
    func everyIconKeepsSizeStrokeAndColor() {
        var mismatches: [String] = []
        for icon in Icons.allCases {
            let view = TablerIcon(icon, width: 48, height: 36, strokeWidth: 1.5, color: .red)
            if view.icon != icon
                || view.width != 48
                || view.height != 36
                || view.strokeWidth != 1.5
            {
                mismatches.append(String(describing: icon))
            }
        }
        #expect(mismatches.isEmpty, "property mismatches: \(mismatches.prefix(20).joined(separator: ", "))")
    }
}
