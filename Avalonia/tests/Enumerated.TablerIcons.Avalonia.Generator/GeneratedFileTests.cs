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

    static string Normalize(string text) => text.Replace("\r\n", "\n", StringComparison.Ordinal).Replace('\r', '\n');
}
