namespace Enumerated.TablerIcons.Avalonia.Generator.Tests;

public class CatalogTests
{
    static readonly IReadOnlyList<IconRecord> Icons = SvgCatalog.Load(Repo.IconsDirectory);

    static readonly string[] PairedStems = ["trash-x", "heart", "star", "home", "user", "brand-github"];

    static readonly string[] OutlineOnlyStems = ["abacus", "activity", "arrow-narrow-up", "focus-2", "percentage-20", "brand-parsinta", "acorn", "abc"];

    [Fact]
    public void Every_svg_becomes_one_icon_and_filled_names_are_suffixed()
    {
        var outlineFiles = Directory.GetFiles(Path.Combine(Repo.IconsDirectory, "outline"), "*.svg");
        var filledFiles = Directory.GetFiles(Path.Combine(Repo.IconsDirectory, "filled"), "*.svg");

        Assert.Equal(outlineFiles.Length, Icons.Count(icon => !icon.Filled));
        Assert.Equal(filledFiles.Length, Icons.Count(icon => icon.Filled));
        Assert.DoesNotContain(Icons, icon => icon.Name is "IconTrashXOutline" or "IconHeartOutline");
        Assert.Equal(Icons.Count, Icons.Select(icon => icon.Name).Distinct(StringComparer.Ordinal).Count());
    }

    [Fact]
    public void Paired_stems_have_outline_and_filled_icons()
    {
        foreach (var stem in PairedStems)
        {
            var outline = SvgCatalog.ToIconName(stem, filled: false);
            var filled = SvgCatalog.ToIconName(stem, filled: true);
            Assert.Contains(Icons, icon => icon.Name == outline && !icon.Filled);
            Assert.Contains(Icons, icon => icon.Name == filled && icon.Filled);
        }
    }

    [Fact]
    public void Outline_only_stems_have_no_filled_icon()
    {
        foreach (var stem in OutlineOnlyStems)
        {
            Assert.False(File.Exists(Path.Combine(Repo.IconsDirectory, "filled", stem + ".svg")));
            var outline = SvgCatalog.ToIconName(stem, filled: false);
            var filled = SvgCatalog.ToIconName(stem, filled: true);
            Assert.Contains(Icons, icon => icon.Name == outline && !icon.Filled);
            Assert.DoesNotContain(Icons, icon => icon.Name == filled);
        }
    }

    [Fact]
    public void Paint_matches_the_svg_kind()
    {
        var trash = One(SvgCatalog.ToIconName("trash-x", false));
        var trashFilled = One(SvgCatalog.ToIconName("trash-x", true));
        Assert.Equal(IconPaint.Stroke, trash.Figures[0].Paint);
        Assert.Equal(IconPaint.Fill, trashFilled.Figures[0].Paint);

        var focus = One(SvgCatalog.ToIconName("focus-2", false));
        Assert.True(focus.Figures.Count > 1);
        Assert.Contains(focus.Figures, figure => figure.Paint == IconPaint.StrokeAndFill);
        Assert.Contains(focus.Figures, figure => figure.Paint == IconPaint.Stroke);

        var percentage = One(SvgCatalog.ToIconName("percentage-20", false));
        Assert.Contains(percentage.Figures, figure => figure.Paint == IconPaint.Fill);
        Assert.Contains(percentage.Figures, figure => figure.Paint == IconPaint.Stroke);

        var parsinta = One(SvgCatalog.ToIconName("brand-parsinta", false));
        Assert.Contains(parsinta.Figures, figure => figure.Opacity == 0.5f);
    }

    [Fact]
    public void Names_are_sorted_and_paths_are_not_empty()
    {
        var names = Icons.Select(icon => icon.Name).ToArray();
        var sorted = names.OrderBy(name => name, StringComparer.Ordinal).ToArray();
        Assert.Equal(sorted, names);
        Assert.All(Icons, icon => Assert.All(icon.Figures, figure => Assert.False(string.IsNullOrWhiteSpace(figure.Data))));
    }

    static IconRecord One(string name) => Icons.Single(icon => icon.Name == name);
}
