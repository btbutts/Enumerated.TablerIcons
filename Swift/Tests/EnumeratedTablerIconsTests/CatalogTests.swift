import Testing

@testable import EnumeratedTablerIcons

@Suite("Generated catalog")
struct CatalogTests {
    @Test("Icons.swift exposes a generated catalog")
    func catalogExists() {
        #expect(!Icons.allCases.isEmpty)
    }

    @Test("sample icon has parseable path figures", arguments: IconSample.all)
    func sampleIconHasParseableFigures(icon: Icons) {
        assertParseableFigures(icon)
    }

    @Test(
        "icon has parseable path figures",
        .disabled(if: IconTestScope.isGitHubActions, "full catalog skipped on GitHub Actions"),
        arguments: Array(Icons.allCases)
    )
    func iconHasParseableFigures(icon: Icons) {
        assertParseableFigures(icon)
    }

    private func assertParseableFigures(_ icon: Icons) {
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
