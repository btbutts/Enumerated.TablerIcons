#if canImport(AppKit)
import AppKit
import EnumeratedTablerIcons
import Testing

@Suite("TablerIcon drawing")
@MainActor
struct IconDrawingTests {
    @Test("each sample icon draws", arguments: IconSample.all)
    func eachSampleIconDraws(icon: Icons) {
        let pixels = inspect(render(icon, width: 48, height: 48, strokeWidth: 2, color: .black))
        #expect(pixels.opaque > 10, "\(icon) did not draw")
    }

    @Test("color changes the drawn pixels")
    func colorChangesTheDrawnPixels() {
        let red = inspect(render(.IconHeart, width: 64, height: 64, strokeWidth: 2, color: .red))
        let blue = inspect(render(.IconHeart, width: 64, height: 64, strokeWidth: 2, color: .blue))
        #expect(red.red > red.blue, "red color should produce red pixels")
        #expect(blue.blue > blue.red, "blue color should produce blue pixels")
    }

    @Test("strokeWidth changes outline coverage")
    func strokeWidthChangesOutlineCoverage() {
        let thin = inspect(render(.IconHeart, width: 64, height: 64, strokeWidth: 1, color: .black))
        let thick = inspect(render(.IconHeart, width: 64, height: 64, strokeWidth: 8, color: .black))
        #expect(thick.opaque > thin.opaque, "thick \(thick.opaque) should cover more than thin \(thin.opaque)")
    }

    @Test("width and height change the drawn bounds")
    func widthAndHeightChangeTheDrawnBounds() {
        let small = inspect(render(.IconHome, width: 24, height: 24, strokeWidth: 2, color: .black))
        let large = inspect(render(.IconHome, width: 80, height: 48, strokeWidth: 2, color: .black))
        #expect(large.inkWidth > small.inkWidth, "large ink \(large.inkWidth) should be wider than small ink \(small.inkWidth)")
        #expect(large.inkHeight > small.inkHeight, "large ink \(large.inkHeight) should be taller than small ink \(small.inkHeight)")
    }

    private func render(
        _ icon: Icons,
        width: CGFloat,
        height: CGFloat,
        strokeWidth: CGFloat,
        color: NSColor
    ) -> NSBitmapImageRep {
        let image = TablerIcon.nsImage(
            icon,
            width: width,
            height: height,
            strokeWidth: strokeWidth,
            color: color
        )
        let rep = NSBitmapImageRep(
            bitmapDataPlanes: nil,
            pixelsWide: Int(width),
            pixelsHigh: Int(height),
            bitsPerSample: 8,
            samplesPerPixel: 4,
            hasAlpha: true,
            isPlanar: false,
            colorSpaceName: .deviceRGB,
            bytesPerRow: 0,
            bitsPerPixel: 32
        )!
        let context = NSGraphicsContext(bitmapImageRep: rep)!
        NSGraphicsContext.saveGraphicsState()
        NSGraphicsContext.current = context
        image.draw(
            in: NSRect(x: 0, y: 0, width: width, height: height),
            from: .zero,
            operation: .copy,
            fraction: 1
        )
        NSGraphicsContext.restoreGraphicsState()
        return rep
    }

    private func inspect(_ bitmap: NSBitmapImageRep) -> PixelScan {
        guard let data = bitmap.bitmapData else {
            return PixelScan(opaque: 0, red: 0, blue: 0, inkWidth: 0, inkHeight: 0)
        }
        let width = bitmap.pixelsWide
        let height = bitmap.pixelsHigh
        let stride = bitmap.bytesPerRow
        let samples = bitmap.samplesPerPixel
        var opaque = 0
        var red = 0
        var blue = 0
        var minX = width
        var minY = height
        var maxX = -1
        var maxY = -1
        for y in 0..<height {
            let row = y * stride
            for x in 0..<width {
                let i = row + (x * samples)
                let r = Int(data[i])
                let g = Int(data[i + 1])
                let b = Int(data[i + 2])
                let alpha = samples >= 4 ? Int(data[i + 3]) : 255
                if alpha < 16 {
                    continue
                }
                opaque += 1
                if r > b + 40 && r > g {
                    red += 1
                }
                if b > r + 40 && b > g {
                    blue += 1
                }
                if x < minX { minX = x }
                if y < minY { minY = y }
                if x > maxX { maxX = x }
                if y > maxY { maxY = y }
            }
        }
        return PixelScan(
            opaque: opaque,
            red: red,
            blue: blue,
            inkWidth: maxX < 0 ? 0 : maxX - minX + 1,
            inkHeight: maxY < 0 ? 0 : maxY - minY + 1
        )
    }

    private struct PixelScan {
        var opaque: Int
        var red: Int
        var blue: Int
        var inkWidth: Int
        var inkHeight: Int
    }
}
#endif
