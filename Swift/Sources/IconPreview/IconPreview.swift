#if os(macOS)
import CoreText
import EnumeratedTablerIcons
import SwiftUI

@main
struct IconPreviewApp: App {
    var body: some Scene {
        WindowGroup {
            IconPreviewView()
        }
        .defaultSize(width: 1210, height: 670)
    }
}

struct IconPreviewView: View {
    @State private var searchText = ""
    @State private var strokeWidth = 2.0
    @State private var iconWidth = 90.0
    @State private var iconHeight = 90.0

    private static let strokeWidths: [Double] = (2...16).map { Double($0) / 4 }

    private var cellWidth: CGFloat {
        max(IconColumns.nameWidth, iconWidth + 16)
    }

    private var visibleIcons: [IconEntry] {
        let query = searchText.trimmingCharacters(in: .whitespacesAndNewlines)
        guard !query.isEmpty else { return IconColumns.entries }
        return IconColumns.entries.filter { $0.name.localizedStandardContains(query) }
    }

    var body: some View {
        VStack(spacing: 0) {
            toolbar
            Divider()
            ScrollView {
                LazyVGrid(
                    columns: [GridItem(.adaptive(minimum: cellWidth, maximum: cellWidth), spacing: 12, alignment: .top)],
                    spacing: 16
                ) {
                    ForEach(visibleIcons) { entry in
                        VStack(spacing: 8) {
                            TablerIcon(
                                entry.icon,
                                width: iconWidth,
                                height: iconHeight,
                                strokeWidth: strokeWidth,
                                color: .accentColor
                            )
                            Text(entry.name)
                                .font(.caption)
                                .foregroundStyle(.primary)
                                .lineLimit(1)
                                .fixedSize(horizontal: true, vertical: false)
                        }
                        .frame(width: cellWidth)
                    }
                }
                .padding(12)
            }
        }
        .frame(minWidth: IconColumns.nameWidth + 32, minHeight: 320)
    }

    private var toolbar: some View {
        HStack(alignment: .center, spacing: 12) {
            HStack(spacing: 6) {
                TablerIcon(.IconSearch, width: 16, height: 16, strokeWidth: 2, color: .secondary)
                TextField("Search icons", text: $searchText)
                    .textFieldStyle(.plain)
            }
            .padding(.horizontal, 8)
            .padding(.vertical, 6)
            .background(.quaternary.opacity(0.45), in: RoundedRectangle(cornerRadius: 8, style: .continuous))

            compactMenu("Stroke Width") {
                Picker("Stroke Width", selection: $strokeWidth) {
                    ForEach(Self.strokeWidths, id: \.self) { width in
                        Text(width.formatted(.number.precision(.fractionLength(2)))).tag(width)
                    }
                }
                .labelsHidden()
                .frame(width: 76)
            }

            compactMenu("Width") {
                numericBox(value: $iconWidth)
            }

            compactMenu("Height") {
                numericBox(value: $iconHeight)
            }
        }
        .padding(.horizontal, 12)
        .padding(.vertical, 8)
        .background(.bar)
    }

    private func compactMenu<Control: View>(_ title: String, @ViewBuilder control: () -> Control) -> some View {
        VStack(alignment: .leading, spacing: 2) {
            Text(title)
                .font(.caption2)
                .foregroundStyle(.secondary)
                .lineLimit(1)
            control()
        }
        .fixedSize()
    }

    private func numericBox(value: Binding<Double>) -> some View {
        HStack(spacing: 2) {
            TextField("", value: value, format: .number.precision(.fractionLength(0)))
                .textFieldStyle(.plain)
                .multilineTextAlignment(.trailing)
                .frame(width: 36)
            Stepper("", value: value, in: 10...200, step: 5)
                .labelsHidden()
                .controlSize(.small)
        }
        .padding(.leading, 6)
        .padding(.trailing, 2)
        .padding(.vertical, 2)
        .background(.quaternary.opacity(0.45), in: RoundedRectangle(cornerRadius: 6, style: .continuous))
    }
}

private struct IconEntry: Identifiable {
    let icon: Icons
    let name: String
    var id: Icons { icon }
}

private enum IconColumns {
    static let entries: [IconEntry] = Icons.allCases.map { IconEntry(icon: $0, name: String(describing: $0)) }

    /// Width of the longest icon name at caption size, plus room so neighbors do not touch.
    static let nameWidth: CGFloat = {
        let font = CTFontCreateUIFontForLanguage(.system, 12, nil)
            ?? CTFontCreateWithName(".AppleSystemUIFont" as CFString, 12, nil)
        let attributes = [kCTFontAttributeName: font] as CFDictionary
        var widest: CGFloat = 0
        for entry in entries {
            let attributed = CFAttributedStringCreate(nil, entry.name as CFString, attributes)!
            let line = CTLineCreateWithAttributedString(attributed)
            widest = max(widest, CGFloat(CTLineGetTypographicBounds(line, nil, nil, nil)))
        }
        return ceil(widest) + 24
    }()
}
#else
@main
enum IconPreviewMain {
    static func main() {}
}
#endif
