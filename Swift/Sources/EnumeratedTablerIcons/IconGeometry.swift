import Foundation
import SwiftUI
#if os(Android)
// Foundation and SkipSwiftUI both declare these; Path and Shape take SkipSwiftUI's.
import typealias SkipSwiftUI.CGFloat
import struct SkipSwiftUI.CGPoint
import struct SkipSwiftUI.CGRect
#endif

struct IconFigure: Sendable {
    enum Paint: Sendable {
        case stroke
        case fill
        case strokeAndFill
    }

    var paint: Paint
    var commands: String
    var opacity: Double
}

struct IconDefinition: Sendable {
    var figures: [IconFigure]

    static let empty = IconDefinition(figures: [])
}

enum IconCommand: Sendable {
    case move(CGFloat, CGFloat)
    case line(CGFloat, CGFloat)
    case cubic(CGFloat, CGFloat, CGFloat, CGFloat, CGFloat, CGFloat)
    case close
}

enum IconGeometry {
    static func commands(in source: String) -> [IconCommand] {
        var parser = Parser(source)
        return parser.parse()
    }

    static func path(commands source: String, in rect: CGRect) -> Path {
        let placement = IconPlacement(rect: rect)
        var path = Path()
        for command in commands(in: source) {
            switch command {
            case let .move(x, y):
                path.move(to: placement.point(x, y))
            case let .line(x, y):
                path.addLine(to: placement.point(x, y))
            case let .cubic(c1x, c1y, c2x, c2y, x, y):
                path.addCurve(
                    to: placement.point(x, y),
                    control1: placement.point(c1x, c1y),
                    control2: placement.point(c2x, c2y))
            case .close:
                path.closeSubpath()
            }
        }
        return path
    }
}

struct IconPlacement: Sendable {
    var scale: CGFloat
    var originX: CGFloat
    var originY: CGFloat

    init(width: CGFloat, height: CGFloat) {
        self.init(rect: CGRect(x: 0, y: 0, width: width, height: height))
    }

    init(rect: CGRect) {
        let side = min(rect.width, rect.height)
        scale = side / 24
        originX = rect.minX + ((rect.width - side) / 2)
        originY = rect.minY + ((rect.height - side) / 2)
    }

    func point(_ x: CGFloat, _ y: CGFloat) -> CGPoint {
        CGPoint(x: originX + (x * scale), y: originY + (y * scale))
    }
}

private struct Parser {
    var source: String
    var index: String.Index
    var x: CGFloat = 0
    var y: CGFloat = 0

    init(_ source: String) {
        self.source = source
        index = source.startIndex
    }

    mutating func parse() -> [IconCommand] {
        var commands: [IconCommand] = []
        while index < source.endIndex {
            skipSeparators()
            guard index < source.endIndex else { break }
            let command = source[index]
            index = source.index(after: index)
            switch command {
            case "M":
                let point = readPoint()
                x = point.x
                y = point.y
                commands.append(.move(x, y))
            case "L":
                let point = readPoint()
                x = point.x
                y = point.y
                commands.append(.line(x, y))
            case "C":
                let c1 = readPoint()
                let c2 = readPoint()
                let end = readPoint()
                x = end.x
                y = end.y
                commands.append(.cubic(c1.x, c1.y, c2.x, c2.y, end.x, end.y))
            case "Z":
                commands.append(.close)
            default:
                break
            }
        }
        return commands
    }

    mutating func readPoint() -> (x: CGFloat, y: CGFloat) {
        (readNumber(), readNumber())
    }

    mutating func readNumber() -> CGFloat {
        skipSeparators()
        let start = index
        if index < source.endIndex, source[index] == "+" || source[index] == "-" {
            index = source.index(after: index)
        }
        var sawDigit = false
        var sawDot = false
        while index < source.endIndex {
            let character = source[index]
            if character >= "0" && character <= "9" {
                sawDigit = true
                index = source.index(after: index)
                continue
            }
            if character == ".", !sawDot {
                sawDot = true
                index = source.index(after: index)
                continue
            }
            break
        }
        guard sawDigit, let value = Double(source[start..<index]) else { return 0 }
        return CGFloat(value)
    }

    mutating func skipSeparators() {
        while index < source.endIndex {
            let character = source[index]
            if character == " " || character == "," || character == "\n" || character == "\t" {
                index = source.index(after: index)
                continue
            }
            break
        }
    }
}
