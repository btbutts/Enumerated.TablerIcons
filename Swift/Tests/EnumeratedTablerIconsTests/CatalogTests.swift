import Testing

@testable import EnumeratedTablerIcons

@Suite("Generated catalog")
struct CatalogTests {
    @Test("Icons.swift exposes a generated catalog")
    func catalogExists() {
        #expect(!Icons.allCases.isEmpty)
    }

    @Test("every icon has parseable path figures")
    func everyIconHasParseableFigures() {
        var missing: [String] = []
        for icon in Icons.allCases {
            let figures = IconCatalog.definition(icon).figures
            if figures.isEmpty {
                missing.append(String(describing: icon))
                continue
            }
            for figure in figures {
                if figure.commands.isEmpty || IconGeometry.commands(in: figure.commands).isEmpty {
                    missing.append(String(describing: icon))
                    break
                }
            }
        }
        #expect(missing.isEmpty, "icons without geometry: \(missing.prefix(20).joined(separator: ", "))")
    }
}
