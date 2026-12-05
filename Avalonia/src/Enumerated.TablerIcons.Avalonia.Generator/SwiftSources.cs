using System.Globalization;
using System.Text;

namespace Enumerated.TablerIcons.Avalonia.Generator;

internal static class SwiftSources
{
    public const int BucketSize = 400;

    public static void Write(string directory, IReadOnlyList<IconRecord> records)
    {
        Directory.CreateDirectory(directory);
        var expected = new HashSet<string>(StringComparer.Ordinal) { "Icons.swift" };
        WriteIfChanged(Path.Combine(directory, "Icons.swift"), WriteIcons(records));

        var buckets = Math.Max(1, (records.Count + BucketSize - 1) / BucketSize);
        for (var bucket = 0; bucket < buckets; bucket++)
        {
            var name = FormattableString.Invariant($"Catalog{bucket:00}.swift");
            expected.Add(name);
            var start = bucket * BucketSize;
            var count = Math.Min(BucketSize, records.Count - start);
            var slice = new IconRecord[count];
            for (var i = 0; i < count; i++)
                slice[i] = records[start + i];
            WriteIfChanged(Path.Combine(directory, name), WriteCatalog(bucket, slice));
        }

        foreach (var file in Directory.EnumerateFiles(directory, "*.swift"))
        {
            if (!expected.Contains(Path.GetFileName(file)))
                File.Delete(file);
        }
    }

    static string WriteIcons(IReadOnlyList<IconRecord> records)
    {
        var builder = new StringBuilder();
        AppendHeader(builder);
        builder.AppendSwiftLine("public enum Icons: Int, CaseIterable, Sendable {");
        for (var i = 0; i < records.Count; i++)
        {
            builder.Append("    case ");
            builder.Append(records[i].Name);
            builder.Append(" = ");
            builder.Append(i.ToString(CultureInfo.InvariantCulture));
            builder.AppendSwiftLine();
        }

        builder.AppendSwiftLine("}");
        builder.AppendSwiftLine();
        builder.AppendSwiftLine("enum IconCatalog {");
        builder.AppendSwiftLine("    static func definition(_ icon: Icons) -> IconDefinition {");
        builder.AppendSwiftLine("        switch icon.rawValue / 400 {");
        var buckets = Math.Max(1, (records.Count + BucketSize - 1) / BucketSize);
        for (var bucket = 0; bucket < buckets; bucket++)
        {
            builder.Append("        case ");
            builder.Append(bucket.ToString(CultureInfo.InvariantCulture));
            builder.Append(": return Catalog");
            builder.Append(bucket.ToString("00", CultureInfo.InvariantCulture));
            builder.AppendSwiftLine(".definition(icon)");
        }

        builder.AppendSwiftLine("        default: return .empty");
        builder.AppendSwiftLine("        }");
        builder.AppendSwiftLine("    }");
        builder.AppendSwiftLine("}");
        return builder.ToString();
    }

    static string WriteCatalog(int bucket, IReadOnlyList<IconRecord> records)
    {
        var builder = new StringBuilder();
        AppendHeader(builder);
        builder.Append("enum Catalog");
        builder.Append(bucket.ToString("00", CultureInfo.InvariantCulture));
        builder.AppendSwiftLine(" {");
        builder.AppendSwiftLine("    static func definition(_ icon: Icons) -> IconDefinition {");
        builder.AppendSwiftLine("        switch icon {");
        foreach (var record in records)
        {
            builder.Append("        case .");
            builder.Append(record.Name);
            builder.AppendSwiftLine(":");
            builder.AppendSwiftLine("            return IconDefinition(figures: [");
            foreach (var figure in record.Figures)
            {
                string commands;
                try
                {
                    commands = PathFlatten.ToAbsoluteCubics(figure.Data);
                }
                catch (Exception exception)
                {
                    throw new InvalidOperationException($"Could not flatten {record.Name}.", exception);
                }

                builder.Append("                IconFigure(paint: .");
                builder.Append(PaintName(figure.Paint));
                builder.Append(", commands: ");
                AppendString(builder, commands);
                builder.Append(", opacity: ");
                builder.Append(figure.Opacity.ToString("0.########", CultureInfo.InvariantCulture));
                builder.AppendSwiftLine("),");
            }

            builder.AppendSwiftLine("            ])");
        }

        builder.AppendSwiftLine("        default: return .empty");
        builder.AppendSwiftLine("        }");
        builder.AppendSwiftLine("    }");
        builder.AppendSwiftLine("}");
        return builder.ToString();
    }

    static string PaintName(IconPaint paint) => paint switch
    {
        IconPaint.Stroke => "stroke",
        IconPaint.Fill => "fill",
        IconPaint.StrokeAndFill => "strokeAndFill",
        _ => throw new ArgumentOutOfRangeException(nameof(paint), paint, null),
    };

    static void AppendString(StringBuilder builder, string value)
    {
        builder.Append('"');
        foreach (var c in value)
        {
            switch (c)
            {
                case '\\':
                    builder.Append("\\\\");
                    break;
                case '"':
                    builder.Append("\\\"");
                    break;
                default:
                    builder.Append(c);
                    break;
            }
        }

        builder.Append('"');
    }

    static void AppendHeader(StringBuilder builder)
    {
        builder.AppendSwiftLine("// <auto-generated>");
        builder.AppendSwiftLine("// Generated by Enumerated.TablerIcons.Avalonia.Generator from the tabler-icons submodule.");
        builder.AppendSwiftLine("// Commands are absolute M/L/C/Z in the 24x24 grid. Stroke width is not stored.");
        builder.AppendSwiftLine("// Do not edit. `dotnet build` of Enumerated.TablerIcons.Avalonia.Generator overwrites this file.");
    }

    static void WriteIfChanged(string path, string contents)
    {
        var normalized = contents.Replace("\r\n", "\n", StringComparison.Ordinal);
        if (File.Exists(path) && File.ReadAllText(path).Replace("\r\n", "\n", StringComparison.Ordinal) == normalized)
            return;
        File.WriteAllText(path, normalized);
    }

    static StringBuilder AppendSwiftLine(this StringBuilder builder, string? value = null)
    {
        if (value is not null)
            builder.Append(value);
        return builder.Append('\n');
    }
}
