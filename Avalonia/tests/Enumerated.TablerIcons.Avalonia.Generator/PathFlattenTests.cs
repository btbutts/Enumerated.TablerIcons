namespace Enumerated.TablerIcons.Avalonia.Generator.Tests;

public class PathFlattenTests
{
    [Fact]
    public void Relative_lines_become_absolute_without_moving()
    {
        Assert.Equal("M 10 10L 14 10L 14 8", PathFlatten.ToAbsoluteCubics("m10 10h4v-2"));
    }

    [Fact]
    public void Quadratic_becomes_the_exact_cubic()
    {
        Assert.Equal("M 0 0C 6.666667 13.333333 16.666667 13.333333 30 0", PathFlatten.ToAbsoluteCubics("M0 0Q10 20 30 0"));
    }

    [Fact]
    public void Quarter_circle_ends_on_the_requested_point_and_stays_near_the_arc()
    {
        var flattened = PathFlatten.ToAbsoluteCubics("M10 0A10 10 0 0 1 0 10");
        Assert.StartsWith("M 10 0C", flattened);
        Assert.EndsWith(" 0 10", flattened);
        Assert.DoesNotContain("A", flattened);
        Assert.Equal(1, flattened.Count(character => character == 'C'));
        var midpoint = CubicMidpoint(flattened);
        Assert.InRange(midpoint.X, 6.9, 7.3);
        Assert.InRange(midpoint.Y, 6.9, 7.3);
    }

    [Fact]
    public void Exact_quarter_and_three_quarter_arcs_do_not_gain_a_segment()
    {
        var wheels = PathFlatten.ToAbsoluteCubics("M7 14a3 3 0 1 1 -3 3m11 0a3 3 0 1 1 -3 3");
        Assert.Equal(6, wheels.Count(character => character == 'C'));

        var corner = PathFlatten.ToAbsoluteCubics("M2 8v-1.778a3.222 3.222 0 0 1 3.222 -3.222");
        Assert.Equal(1, corner.Count(character => character == 'C'));
        Assert.Contains("C 2 4.442539 3.442539 3 5.222 3", corner);
    }

    [Fact]
    public void Every_tabler_path_flattens_to_move_line_cubic_and_close()
    {
        var icons = SvgCatalog.Load(Repo.IconsDirectory);
        Assert.Equal(6898, icons.Count);
        foreach (var icon in icons)
        {
            foreach (var figure in icon.Figures)
            {
                var flattened = PathFlatten.ToAbsoluteCubics(figure.Data);
                foreach (var command in flattened.Where(char.IsLetter))
                    Assert.Contains(command, "MLCZ");
            }
        }
    }

    static (double X, double Y) CubicMidpoint(string flattened)
    {
        var numbers = flattened
            .Split([' ', 'M', 'C', 'L', 'Z'], StringSplitOptions.RemoveEmptyEntries)
            .Select(value => double.Parse(value, System.Globalization.CultureInfo.InvariantCulture))
            .ToArray();
        Assert.Equal(8, numbers.Length);
        double Sample(int offset) =>
            (0.125 * numbers[offset])
            + (0.375 * numbers[offset + 2])
            + (0.375 * numbers[offset + 4])
            + (0.125 * numbers[offset + 6]);
        return (Sample(0), Sample(1));
    }
}
