namespace Enumerated.TablerIcons.Avalonia.Generator.Tests;

public class GeneratedFileTests
{
    [Fact]
    public void Committed_catalog_matches_a_fresh_generator_run()
    {
        var output = Directory.CreateTempSubdirectory("tabler-icons-generated");
        try
        {
            var exit = Program.Main(["--icons", Repo.IconsDirectory, "--out", output.FullName]);
            Assert.Equal(0, exit);

            foreach (var name in new[] { "Icons.g.cs", "Outline.g.cs", "Filled.g.cs" })
            {
                var expected = Normalize(File.ReadAllText(Path.Combine(Repo.GeneratedDirectory, name)));
                var actual = Normalize(File.ReadAllText(Path.Combine(output.FullName, name)));
                Assert.Equal(expected, actual);
            }
        }
        finally
        {
            output.Delete(recursive: true);
        }
    }

    [Fact]
    public void Enum_file_lists_pairs_and_omits_filled_names_for_outline_only_icons()
    {
        var source = File.ReadAllText(Path.Combine(Repo.GeneratedDirectory, "Icons.g.cs"));

        foreach (var stem in new[] { "trash-x", "heart", "star", "home", "user", "brand-github" })
        {
            Assert.Contains("    " + SvgCatalog.ToIconName(stem, false) + ",", source);
            Assert.Contains("    " + SvgCatalog.ToIconName(stem, true) + ",", source);
        }

        foreach (var stem in new[] { "abacus", "activity", "arrow-narrow-up", "focus-2", "percentage-20", "brand-parsinta", "acorn", "abc" })
        {
            Assert.Contains("    " + SvgCatalog.ToIconName(stem, false) + ",", source);
            Assert.DoesNotContain(SvgCatalog.ToIconName(stem, true), source);
        }

        Assert.DoesNotContain("IconTrashXOutline", source);
        Assert.DoesNotContain("IconHeartOutline", source);
    }

    [Fact]
    public void Swift_catalog_matches_a_fresh_generator_run()
    {
        var csharp = Directory.CreateTempSubdirectory("tabler-icons-csharp");
        var swift = Directory.CreateTempSubdirectory("tabler-icons-swift");
        try
        {
            var exit = Program.Main(["--icons", Repo.IconsDirectory, "--out", csharp.FullName, "--swift-out", swift.FullName]);
            Assert.Equal(0, exit);

            var committed = Directory.GetFiles(Repo.SwiftGeneratedDirectory, "*.swift")
                .Select(Path.GetFileName)
                .OrderBy(name => name, StringComparer.Ordinal)
                .ToArray();
            var generated = Directory.GetFiles(swift.FullName, "*.swift")
                .Select(Path.GetFileName)
                .OrderBy(name => name, StringComparer.Ordinal)
                .ToArray();
            Assert.Equal(committed, generated);
            foreach (var name in committed)
            {
                Assert.NotNull(name);
                var expected = Normalize(File.ReadAllText(Path.Combine(Repo.SwiftGeneratedDirectory, name!)));
                var actual = Normalize(File.ReadAllText(Path.Combine(swift.FullName, name!)));
                Assert.Equal(expected, actual);
            }
        }
        finally
        {
            csharp.Delete(recursive: true);
            swift.Delete(recursive: true);
        }
    }

    static string Normalize(string text) => text.Replace("\r\n", "\n", StringComparison.Ordinal).Replace('\r', '\n');
}
