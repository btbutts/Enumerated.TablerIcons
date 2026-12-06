import Testing

@testable import EnumeratedTablerIcons

@Suite("Generated catalog")
struct CatalogTests {
    @Test("Icons.swift exposes a generated catalog")
    func catalogExists() {
        #expect(!Icons.allCases.isEmpty)
    }

    @Test("icon has parseable path figures", arguments: IconTestScope.icons)
    func iconHasParseableFigures(icon: Icons) {
        let figures = IconCatalog.definition(icon).figures
        #expect(!figures.isEmpty, "\(icon) has no figures")
        for figure in figures {
            #expect(!figure.commands.isEmpty, "\(icon) has an empty command string")
            #expect(
                !IconGeometry.commands(in: figure.commands).isEmpty,
                "\(icon) did not parse any path commands"
            )
        }
    }
}
