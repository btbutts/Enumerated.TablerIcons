import SwiftUI

/// One Tabler icon, drawn from the absolute path commands generated into this package.
///
/// `width` and `height` are the view size. The path stays in Tabler's 24×24 grid and is
/// uniformly scaled into the largest square that fits, then centered. `strokeWidth` is
/// in that same grid, so a value of 2 at 24 pt is a 2 pt stroke and at 30 pt is 2.5 pt.
/// Pass 1, 1.5, 2.5, or 3 to change the stroke without changing the stored path.
public struct TablerIcon: View {
    public var icon: Icons
    public var width: CGFloat
    public var height: CGFloat
    public var strokeWidth: CGFloat
    public var color: Color

    public init(
        _ icon: Icons,
        width: CGFloat = 24,
        height: CGFloat = 24,
        strokeWidth: CGFloat = 2,
        color: Color = .primary
    ) {
        self.icon = icon
        self.width = width
        self.height = height
        self.strokeWidth = strokeWidth
        self.color = color
    }

    public var body: some View {
        let figures = IconCatalog.definition(icon).figures
        let side = min(width, height)
        let scale = side / 24
        ZStack {
            ForEach(Array(figures.enumerated()), id: \.offset) { _, figure in
                let shape = IconShape(commands: figure.commands)
                let tint = color.opacity(figure.opacity)
                switch figure.paint {
                case .fill:
                    shape.fill(tint)
                case .stroke:
                    shape.stroke(tint, style: stroke(scale))
                case .strokeAndFill:
                    shape.fill(tint)
                    shape.stroke(tint, style: stroke(scale))
                }
            }
        }
        .frame(width: width, height: height)
        .accessibilityLabel(Text(String(describing: icon)))
    }

    private func stroke(_ scale: CGFloat) -> StrokeStyle {
        StrokeStyle(lineWidth: strokeWidth * scale, lineCap: .round, lineJoin: .round)
    }
}

private struct IconShape: Shape {
    var commands: String

    func path(in rect: CGRect) -> Path {
        IconGeometry.path(commands: commands, in: rect)
    }
}
