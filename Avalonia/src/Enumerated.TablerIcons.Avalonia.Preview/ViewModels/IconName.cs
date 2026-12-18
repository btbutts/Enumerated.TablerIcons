namespace Enumerated.TablerIcons.Avalonia.Preview.ViewModels;

static class IconName
{
    /// <summary>
    /// Names longer than 20 characters break just before the capital closest to the midpoint.
    /// Matches <c>split(_:)</c> in the Swift IconPreview.
    /// </summary>
    public static (string First, string? Second) Split(string name)
    {
        if (name.Length <= 20)
            return (name, null);

        var midpoint = (name.Length - 1) / 2;
        var breakIndex = -1;
        var bestDistance = int.MaxValue;
        for (var index = 1; index < name.Length; index++)
        {
            var distance = System.Math.Abs(index - midpoint);
            if (char.IsUpper(name[index]) && distance < bestDistance)
            {
                bestDistance = distance;
                breakIndex = index;
            }
        }

        return breakIndex < 0 ? (name, null) : (name[..breakIndex], name[breakIndex..]);
    }
}
