namespace Enumerated.TablerIcons.Avalonia.Generator.Tests;

static class Repo
{
    public static string Root { get; } = FindRoot();

    public static string IconsDirectory => Path.Combine(Root, "resources", "submodules", "tabler-icons", "icons");

    public static string GeneratedDirectory => Path.Combine(Root, "Avalonia", "src", "Enumerated.TablerIcons.Avalonia", "Generated");

    public static string SwiftGeneratedDirectory => Path.Combine(Root, "Swift", "Sources", "EnumeratedTablerIcons", "Generated");

    static string FindRoot()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            if (File.Exists(Path.Combine(dir.FullName, ".gitmodules")))
                return dir.FullName;
            dir = dir.Parent;
        }

        throw new InvalidOperationException("Could not find the repository root from " + AppContext.BaseDirectory);
    }
}
