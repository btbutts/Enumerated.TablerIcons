#if os(macOS)
import AppKit
import CoreText
import EnumeratedTablerIcons
import SwiftUI

@main
struct IconPreviewApp: App {
    init() {
        // A bare executable is an accessory process: clicks work, keystrokes do not.
        // SwiftUI has no equivalent of the application activation policy.
        NSApplication.shared.setActivationPolicy(.regular)
        NotificationCenter.default.addObserver(
            forName: NSWindow.didBecomeKeyNotification,
            object: nil,
            queue: .main
        ) { notification in
            // Delivered on the main queue. The notification is not Sendable, and it never leaves this thread.
            nonisolated(unsafe) let notification = notification
            MainActor.assumeIsolated {
                guard let window = notification.object as? NSWindow else { return }
                WindowChrome.makeResizable(window)
            }
        }
    }

    var body: some Scene {
        WindowGroup {
            IconPreviewView()
                .onAppear {
                    NSApplication.shared.activate()
                    Task { @MainActor in
                        NSApplication.shared.windows.forEach(WindowChrome.makeResizable)
                    }
                }
        }
        .defaultSize(width: 1210, height: 670)
    }
}

@MainActor
private enum WindowChrome {
    static func makeResizable(_ window: NSWindow) {
        window.styleMask.insert(.resizable)
        window.minSize = NSSize(width: IconColumns.nameWidth + 32, height: 320)
        window.maxSize = NSSize(width: 10_000, height: 10_000)
        if let frameView = window.contentView?.superview {
            window.invalidateCursorRects(for: frameView)
        }
    }
}

struct IconPreviewView: View {
    @State private var searchText = ""
    @State private var strokeWidth = 2.0
    @State private var iconWidth = 90.0
    @State private var iconHeight = 90.0

    private static let strokeWidths: [Double] = (2...16).map { Double($0) / 4 }
    private static let controlHeight: CGFloat = 32
    private static let arrowSide: CGFloat = 26
    private static let valueColumnWidth: CGFloat = 52

    private static func strokeLabel(_ width: Double) -> String {
        width.formatted(.number.precision(.fractionLength(2)))
    }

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
                        IconTile(
                            entry: entry,
                            iconWidth: iconWidth,
                            iconHeight: iconHeight,
                            strokeWidth: strokeWidth,
                            cellWidth: cellWidth
                        )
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
            .frame(maxWidth: .infinity)
            .frame(height: Self.controlHeight)
            .background(.quaternary.opacity(0.45), in: RoundedRectangle(cornerRadius: 8, style: .continuous))

            labeledControl("Stroke Width") {
                strokeMenu
            }

            labeledControl("Width") {
                numericBox(value: $iconWidth)
            }

            labeledControl("Height") {
                numericBox(value: $iconHeight)
            }
        }
        .padding(.horizontal, 12)
        .padding(.vertical, 8)
        .background(.bar)
    }

    private func labeledControl<Control: View>(_ title: String, @ViewBuilder control: () -> Control) -> some View {
        HStack(alignment: .center, spacing: 6) {
            Text(title)
                .foregroundStyle(.secondary)
                .lineLimit(1)
                .fixedSize()
            control()
                .frame(height: Self.controlHeight)
        }
    }

    private var strokeMenu: some View {
        HStack(spacing: 0) {
            Text(Self.strokeLabel(strokeWidth))
                .font(.body.monospacedDigit())
                .frame(width: Self.valueColumnWidth)
                .contentShape(Rectangle())
                .onTapGesture { strokeMenuPresented = true }
            ArrowButton(systemName: "chevron.down", side: Self.arrowSide) {
                strokeMenuPresented = true
            }
            .padding(.trailing, 3)
        }
        .frame(height: Self.controlHeight)
        .background(.quaternary.opacity(0.45), in: RoundedRectangle(cornerRadius: 6, style: .continuous))
        .popover(isPresented: $strokeMenuPresented, arrowEdge: .bottom) {
            VStack(alignment: .center, spacing: 1) {
                ForEach(Self.strokeWidths, id: \.self) { width in
                    StrokeOptionRow(title: Self.strokeLabel(width)) {
                        strokeWidth = width
                        strokeMenuPresented = false
                    }
                }
            }
            .padding(4)
            .frame(width: 96)
        }
    }

    @State private var strokeMenuPresented = false

    private func numericBox(value: Binding<Double>) -> some View {
        HStack(spacing: 0) {
            TextField("", value: value, format: .number.precision(.fractionLength(0)))
                .textFieldStyle(.plain)
                .multilineTextAlignment(.center)
                .frame(width: Self.valueColumnWidth)
            HStack(spacing: 2) {
                ArrowButton(systemName: "chevron.up", side: Self.arrowSide) {
                    value.wrappedValue = min(200, value.wrappedValue + 5)
                }
                ArrowButton(systemName: "chevron.down", side: Self.arrowSide) {
                    value.wrappedValue = max(10, value.wrappedValue - 5)
                }
            }
            .padding(.trailing, 3)
        }
        .frame(height: Self.controlHeight)
        .background(.quaternary.opacity(0.45), in: RoundedRectangle(cornerRadius: 6, style: .continuous))
    }
}

private struct StrokeOptionRow: View {
    let title: String
    let action: () -> Void

    @State private var hovering = false

    var body: some View {
        Button(action: action) {
            Text(title)
                .font(.body.monospacedDigit())
                .frame(maxWidth: .infinity, alignment: .center)
                .padding(.vertical, 3)
                .foregroundStyle(hovering ? Color(nsColor: .selectedMenuItemTextColor) : Color.primary)
                .background(
                    RoundedRectangle(cornerRadius: 4, style: .continuous)
                        .fill(hovering ? Color.accentColor : Color.clear)
                )
        }
        .buttonStyle(.plain)
        .onHover { hovering = $0 }
    }
}

private struct ArrowButton: View {
    let systemName: String
    let side: CGFloat
    let action: () -> Void

    @State private var hovering = false

    var body: some View {
        Button(action: action) {
            Image(systemName: systemName)
                .font(.system(size: 11, weight: .semibold))
                .frame(width: side, height: side)
                .contentShape(Rectangle())
                .background(
                    RoundedRectangle(cornerRadius: 4, style: .continuous)
                        .fill(hovering ? Color(nsColor: .unemphasizedSelectedContentBackgroundColor) : Color.clear)
                )
        }
        .buttonStyle(.plain)
        .onHover { hovering = $0 }
    }
}

private struct IconTile: View {
    let entry: IconEntry
    let iconWidth: Double
    let iconHeight: Double
    let strokeWidth: Double
    let cellWidth: CGFloat

    @State private var hovering = false

    var body: some View {
        VStack(spacing: 8) {
            TablerIcon(
                entry.icon,
                width: iconWidth,
                height: iconHeight,
                strokeWidth: strokeWidth,
                color: .accentColor
            )
            VStack(spacing: 0) {
                nameLine(entry.firstLine)
                nameLine(entry.secondLine ?? " ")
                    .opacity(entry.secondLine == nil ? 0 : 1)
            }
            .frame(width: cellWidth, height: IconColumns.nameBlockHeight, alignment: .top)
        }
        .frame(width: cellWidth, alignment: .top)
        .padding(6)
        .background(
            RoundedRectangle(cornerRadius: 8, style: .continuous)
                .fill(hovering ? Color(nsColor: .unemphasizedSelectedContentBackgroundColor) : Color.clear)
        )
        .onHover { hovering = $0 }
    }

    private func nameLine(_ text: String) -> some View {
        Text(text)
            .font(.system(size: IconColumns.fontSize))
            .foregroundStyle(.primary)
            .lineLimit(1)
            .frame(height: IconColumns.lineHeight, alignment: .center)
    }
}

private struct IconEntry: Identifiable {
    let icon: Icons
    let name: String
    let firstLine: String
    let secondLine: String?
    var id: Icons { icon }
}

private enum IconColumns {
    static let fontSize: CGFloat = 11
    static let lineHeight: CGFloat = 14
    static let nameBlockHeight = (lineHeight * 2)

    static let entries: [IconEntry] = Icons.allCases.map { icon in
        let name = String(describing: icon)
        let lines = split(name)
        return IconEntry(icon: icon, name: name, firstLine: lines.0, secondLine: lines.1)
    }

    /// Width of the longest displayed line, plus room so neighboring names do not touch.
    static let nameWidth: CGFloat = {
        let font = CTFontCreateUIFontForLanguage(.system, fontSize, nil)
            ?? CTFontCreateWithName(".AppleSystemUIFont" as CFString, fontSize, nil)
        let attributes = [kCTFontAttributeName: font] as CFDictionary
        var widest: CGFloat = 0
        for entry in entries {
            widest = max(widest, lineWidth(entry.firstLine, attributes: attributes))
            if let secondLine = entry.secondLine {
                widest = max(widest, lineWidth(secondLine, attributes: attributes))
            }
        }
        return ceil(widest) + 16
    }()

    /// Names longer than 20 characters break just before the capital closest to the midpoint.
    static func split(_ name: String) -> (String, String?) {
        let characters = Array(name)
        guard characters.count > 20 else { return (name, nil) }
        let midpoint = (characters.count - 1) / 2
        var breakIndex: Int?
        var bestDistance = Int.max
        for index in 1..<characters.count where characters[index].isUppercase {
            let distance = abs(index - midpoint)
            if distance < bestDistance {
                bestDistance = distance
                breakIndex = index
            }
        }
        guard let breakIndex else { return (name, nil) }
        return (String(characters[..<breakIndex]), String(characters[breakIndex...]))
    }

    private static func lineWidth(_ text: String, attributes: CFDictionary) -> CGFloat {
        let attributed = CFAttributedStringCreate(nil, text as CFString, attributes)!
        return CGFloat(CTLineGetTypographicBounds(CTLineCreateWithAttributedString(attributed), nil, nil, nil))
    }
}
#else
@main
enum IconPreviewMain {
    static func main() {}
}
#endif
