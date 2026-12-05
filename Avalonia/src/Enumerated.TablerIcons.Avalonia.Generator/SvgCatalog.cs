using System.Globalization;
using System.Xml.Linq;

namespace Enumerated.TablerIcons.Avalonia.Generator;

internal enum IconPaint
{
    Stroke = 1,
    Fill = 2,
    StrokeAndFill = 3,
}

internal sealed record Figure(IconPaint Paint, string Data, float Opacity);

internal sealed record IconRecord(string Name, bool Filled, IReadOnlyList<Figure> Figures);

internal static class SvgCatalog
{
    public static IReadOnlyList<IconRecord> Load(string iconsDirectory)
    {
        var outlineDir = Path.Combine(iconsDirectory, "outline");
        var filledDir = Path.Combine(iconsDirectory, "filled");
        if (!Directory.Exists(outlineDir) || !Directory.Exists(filledDir))
            throw new DirectoryNotFoundException($"Expected outline/ and filled/ under {iconsDirectory}.");

        var icons = new List<IconRecord>();
        var seen = new Dictionary<string, string>(StringComparer.Ordinal);
        LoadDirectory(outlineDir, filled: false, icons, seen);
        LoadDirectory(filledDir, filled: true, icons, seen);
        icons.Sort(static (a, b) => string.CompareOrdinal(a.Name, b.Name));
        return icons;
    }

    static void LoadDirectory(string directory, bool filled, List<IconRecord> icons, Dictionary<string, string> seen)
    {
        foreach (var file in Directory.EnumerateFiles(directory, "*.svg").OrderBy(static f => Path.GetFileName(f), StringComparer.Ordinal))
        {
            var stem = Path.GetFileNameWithoutExtension(file);
            var name = ToIconName(stem, filled);
            if (!seen.TryAdd(name, file))
                throw new InvalidOperationException($"Icon name {name} is produced by both {seen[name]} and {file}.");

            icons.Add(new IconRecord(name, filled, ReadFigures(file)));
        }
    }

    public static string ToIconName(string stem, bool filled)
    {
        var builder = new System.Text.StringBuilder("Icon");
        var upperNext = true;
        foreach (var c in stem.ToLowerInvariant())
        {
            if (c is '-' or '_')
            {
                upperNext = true;
                continue;
            }

            builder.Append(upperNext ? char.ToUpperInvariant(c) : c);
            upperNext = false;
        }

        if (filled)
            builder.Append("Filled");
        return builder.ToString();
    }

    static List<Figure> ReadFigures(string file)
    {
        var document = XDocument.Load(file, LoadOptions.PreserveWhitespace);
        var svg = document.Root ?? throw new InvalidOperationException($"{file} has no root element.");
        if (svg.Name.LocalName != "svg")
            throw new InvalidOperationException($"{file} root is <{svg.Name.LocalName}>, expected <svg>.");

        RejectUnsupported(file, svg);
        var rootOpacity = ReadOpacity(file, svg);

        var figures = new List<Figure>();
        foreach (var element in svg.Descendants())
        {
            var tag = element.Name.LocalName;
            if (tag is "g" or "title" or "desc" or "metadata" or "defs")
            {
                RejectUnsupported(file, element);
                continue;
            }

            if (tag != "path")
                throw new InvalidOperationException($"{file} contains <{tag}>. This catalog only stores <path> data.");

            RejectUnsupported(file, element);
            var data = element.Attribute("d")?.Value;
            if (string.IsNullOrWhiteSpace(data))
                throw new InvalidOperationException($"{file} has a <path> without d.");

            var paint = Classify(file, svg, element);
            var opacity = rootOpacity * ReadOpacity(file, element);
            figures.Add(new Figure(paint, data, opacity));
        }

        if (figures.Count == 0)
            throw new InvalidOperationException($"{file} has no <path> elements.");

        return Merge(figures);
    }

    static void RejectUnsupported(string file, XElement element)
    {
        if (element.Attribute("transform") is not null)
            throw new InvalidOperationException($"{file} uses transform on <{element.Name.LocalName}>.");

        var strokeWidth = element.Attribute("stroke-width")?.Value;
        if (strokeWidth is not null && strokeWidth != "2")
            throw new InvalidOperationException($"{file} has stroke-width=\"{strokeWidth}\" on <{element.Name.LocalName}>. Only 2 is supported.");
    }

    static float ReadOpacity(string file, XElement element)
    {
        var value = element.Attribute("opacity")?.Value;
        if (value is null)
            return 1f;

        if (!float.TryParse(value, NumberStyles.Float, CultureInfo.InvariantCulture, out var opacity) || opacity < 0f || opacity > 1f)
            throw new InvalidOperationException($"{file} has opacity=\"{value}\" on <{element.Name.LocalName}>.");

        return opacity;
    }

    static IconPaint Classify(string file, XElement svg, XElement path)
    {
        var fill = path.Attribute("fill")?.Value ?? svg.Attribute("fill")?.Value ?? "black";
        var stroke = path.Attribute("stroke")?.Value ?? svg.Attribute("stroke")?.Value;
        var isFill = fill.Length > 0 && !fill.Equals("none", StringComparison.OrdinalIgnoreCase);
        var isStroke = stroke is not null && stroke.Length > 0 && !stroke.Equals("none", StringComparison.OrdinalIgnoreCase);
        if (isFill && isStroke)
            return IconPaint.StrokeAndFill;
        if (isFill)
            return IconPaint.Fill;
        if (isStroke)
            return IconPaint.Stroke;

        throw new InvalidOperationException($"{file} has a path with neither fill nor stroke.");
    }

    static List<Figure> Merge(List<Figure> figures)
    {
        var merged = new List<Figure>(figures.Count);
        foreach (var figure in figures)
        {
            if (merged.Count > 0)
            {
                var last = merged[^1];
                if (last.Paint == figure.Paint && last.Opacity == figure.Opacity)
                {
                    merged[^1] = last with { Data = last.Data + " " + figure.Data };
                    continue;
                }
            }

            merged.Add(figure);
        }

        return merged;
    }
}
