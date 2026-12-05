#if canImport(AppKit)
import AppKit

extension TablerIcon {
    /// AppKit image of one icon. The Android and iOS builds do not compile this method.
    public static func nsImage(
        _ icon: Icons,
        width: CGFloat = 24,
        height: CGFloat = 24,
        strokeWidth: CGFloat = 2,
        color: NSColor = .labelColor
    ) -> NSImage {
        let image = NSImage(size: NSSize(width: width, height: height))
        image.lockFocus()
        let flip = NSAffineTransform()
        flip.translateX(by: 0, yBy: height)
        flip.scaleX(by: 1, yBy: -1)
        flip.concat()

        let placement = IconPlacement(width: width, height: height)
        let lineWidth = strokeWidth * placement.scale
        for figure in IconCatalog.definition(icon).figures {
            let path = NSBezierPath()
            for command in IconGeometry.commands(in: figure.commands) {
                switch command {
                case let .move(x, y):
                    path.move(to: placement.point(x, y))
                case let .line(x, y):
                    path.line(to: placement.point(x, y))
                case let .cubic(c1x, c1y, c2x, c2y, x, y):
                    path.curve(
                        to: placement.point(x, y),
                        controlPoint1: placement.point(c1x, c1y),
                        controlPoint2: placement.point(c2x, c2y))
                case .close:
                    path.close()
                }
            }

            let painted = color.withAlphaComponent(color.alphaComponent * CGFloat(figure.opacity))
            painted.set()
            path.lineWidth = lineWidth
            path.lineCapStyle = .round
            path.lineJoinStyle = .round
            switch figure.paint {
            case .fill:
                path.fill()
            case .stroke:
                path.stroke()
            case .strokeAndFill:
                path.fill()
                path.stroke()
            }
        }
        image.unlockFocus()
        return image
    }
}
#endif
