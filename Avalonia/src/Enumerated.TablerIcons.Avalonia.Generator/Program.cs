using System.Globalization;
using System.Text;

namespace Enumerated.TablerIcons.Avalonia.Generator;

internal static class Program
{
    const int BucketSize = 400;

    public static int Main(string[] args)
    {
        string? icons = null;
        string? output = null;
        string? swiftOutput = null;
        for (var i = 0; i < args.Length; i++)
        {
            switch (args[i])
            {
                case "--icons" when i + 1 < args.Length:
                    icons = args[++i];
                    break;
                case "--out" when i + 1 < args.Length:
                    output = args[++i];
                    break;
                case "--swift-out" when i + 1 < args.Length:
                    swiftOutput = args[++i];
                    break;
                default:
                    Console.Error.WriteLine("Usage: Enumerated.TablerIcons.Avalonia.Generator --icons <icons-dir> --out <csharp-dir> [--swift-out <swift-dir>]");
                    return 2;
            }
        }

        if (icons is null || output is null)
        {
            Console.Error.WriteLine("Both --icons and --out are required.");
            return 2;
        }

        var records = SvgCatalog.Load(Path.GetFullPath(icons));
        Directory.CreateDirectory(output);

        var outline = records.Where(static icon => !icon.Filled).ToArray();
        var filled = records.Where(static icon => icon.Filled).ToArray();
        var iconsPath = Path.Combine(output, "Icons.g.cs");
        var outlinePath = Path.Combine(output, "Outline.g.cs");
        var filledPath = Path.Combine(output, "Filled.g.cs");

        WriteIfChanged(iconsPath, WriteIcons(records));
        WriteIfChanged(outlinePath, WriteCatalog("OutlineIcons", outline));
        WriteIfChanged(filledPath, WriteCatalog("FilledIcons", filled));
        if (swiftOutput is not null)
            SwiftSources.Write(Path.GetFullPath(swiftOutput), records);
        File.WriteAllText(Path.Combine(output, ".generate-stamp"), $"{records.Count}\n");

        Console.WriteLine($"Generated {records.Count} icons ({outline.Length} outline, {filled.Length} filled).");
        return 0;
    }

    static void WriteIfChanged(string path, string contents)
    {
        if (File.Exists(path) && File.ReadAllText(path) == contents)
            return;
        File.WriteAllText(path, contents);
    }

    static string WriteIcons(IReadOnlyList<IconRecord> records)
    {
        var builder = new StringBuilder();
        AppendHeader(builder);
        builder.AppendLf("public enum Icons");
        builder.AppendLf("{");
        for (var i = 0; i < records.Count; i++)
        {
            builder.Append("    ");
            builder.Append(records[i].Name);
            builder.AppendLf(i == records.Count - 1 ? "" : ",");
        }
        builder.AppendLf("}");
        builder.AppendLf();
        builder.AppendLf("internal static class IconCatalog");
        builder.AppendLf("{");
        builder.Append("    internal const int Count = ");
        builder.Append(records.Count.ToString(CultureInfo.InvariantCulture));
        builder.AppendLf(";");
        builder.AppendLf();
        builder.AppendLf("    internal static IconDefinition Get(Icons icon)");
        builder.AppendLf("    {");
        builder.AppendLf("        var index = (int)icon;");
        builder.AppendLf("        if ((uint)index >= Count)");
        builder.AppendLf("            return default;");
        builder.AppendLf("        return (index / " + BucketSize.ToString(CultureInfo.InvariantCulture) + ") switch");
        builder.AppendLf("        {");
        var buckets = (records.Count + BucketSize - 1) / BucketSize;
        for (var bucket = 0; bucket < buckets; bucket++)
        {
            builder.Append("            ");
            builder.Append(bucket.ToString(CultureInfo.InvariantCulture));
            builder.Append(" => Get");
            builder.Append(bucket.ToString(CultureInfo.InvariantCulture));
            builder.AppendLf("(icon),");
        }
        builder.AppendLf("            _ => default,");
        builder.AppendLf("        };");
        builder.AppendLf("    }");

        for (var bucket = 0; bucket < buckets; bucket++)
        {
            var start = bucket * BucketSize;
            var count = Math.Min(BucketSize, records.Count - start);
            builder.AppendLf();
            builder.Append("    static IconDefinition Get");
            builder.Append(bucket.ToString(CultureInfo.InvariantCulture));
            builder.AppendLf("(Icons icon) => icon switch");
            builder.AppendLf("    {");
            for (var i = 0; i < count; i++)
            {
                var record = records[start + i];
                var type = record.Filled ? "FilledIcons" : "OutlineIcons";
                builder.Append("        Icons.");
                builder.Append(record.Name);
                builder.Append(" => ");
                builder.Append(type);
                builder.Append('.');
                builder.Append(record.Name);
                builder.AppendLf("(),");
            }
            builder.AppendLf("        _ => default,");
            builder.AppendLf("    };");
        }

        builder.AppendLf("}");
        return builder.ToString();
    }

    static string WriteCatalog(string className, IReadOnlyList<IconRecord> records)
    {
        var builder = new StringBuilder();
        AppendHeader(builder);
        builder.Append("internal static class ");
        builder.AppendLf(className);
        builder.AppendLf("{");
        foreach (var record in records)
        {
            builder.Append("    internal static global::TablerIcons.IconDefinition ");
            builder.Append(record.Name);
            builder.Append("() => ");
            if (record.Figures.Count == 1)
            {
                AppendFigure(builder, "new", record.Figures[0]);
                builder.AppendLf(";");
                continue;
            }

            builder.AppendLf("new(new global::TablerIcons.IconFigure[]");
            builder.AppendLf("    {");
            foreach (var figure in record.Figures)
            {
                builder.Append("        ");
                AppendFigure(builder, "new", figure);
                builder.AppendLf(",");
            }
            builder.AppendLf("    });");
        }
        builder.AppendLf("}");
        return builder.ToString();
    }

    static void AppendFigure(StringBuilder builder, string constructor, Figure figure)
    {
        builder.Append(constructor);
        builder.Append("(global::TablerIcons.IconPaint.");
        builder.Append(figure.Paint.ToString());
        builder.Append(", ");
        AppendString(builder, figure.Data);
        if (figure.Opacity < 1f)
        {
            builder.Append(", ");
            builder.Append(figure.Opacity.ToString("0.########", CultureInfo.InvariantCulture));
            builder.Append('f');
        }
        builder.Append(')');
    }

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
                case '\r':
                    builder.Append("\\r");
                    break;
                case '\n':
                    builder.Append("\\n");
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
        builder.AppendLf("// <auto-generated>");
        builder.AppendLf("// Generated by Enumerated.TablerIcons.Avalonia.Generator from the tabler-icons submodule.");
        builder.AppendLf("// Do not edit. The library build overwrites this file when the icon pin or the generator changes.");
        builder.AppendLf("#nullable enable");
        builder.AppendLf("namespace TablerIcons;");
        builder.AppendLf();
    }

    static StringBuilder AppendLf(this StringBuilder builder, string? value = null)
    {
        if (value is not null)
            builder.Append(value);
        return builder.Append('\n');
    }
}
