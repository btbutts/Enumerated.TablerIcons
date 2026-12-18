using Avalonia.Media;
using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Enumerated.TablerIcons.Avalonia.Preview.ViewModels;

public partial class MainViewModel : ObservableObject
{
    public MainViewModel()
    {
        foreach (var value in Enum.GetValues<global::TablerIcons.Icons>())
            Icons.Add(new IconModel(value, value.ToString()));

        ApplyFilter();
    }

    [ObservableProperty]
    ObservableCollection<IconModel> _icons = new();

    [ObservableProperty]
    ObservableCollection<IconModel> _iconsView = new();

    [ObservableProperty]
    float _strokeWidth = 2;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(CellWidth), nameof(SlotWidth))]
    double _width = 90;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(SlotHeight))]
    double _height = 90;

    /// <summary>0.50 to 4.00 in steps of 0.25, as in the Swift preview.</summary>
    public IReadOnlyList<float> StrokeWidths { get; } =
        Enumerable.Range(2, 15).Select(step => step / 4f).ToArray();

    public const double NameFontSize = 11;

    public const double NameLineHeight = 14;

    double? _nameWidth;

    /// <summary>Width of the longest displayed line, plus room so neighboring names do not touch.</summary>
    double NameWidth => _nameWidth ??= Math.Ceiling(Icons
        .SelectMany(icon => new[] { icon.FirstLine, icon.SecondLine })
        .Max(MeasureName)) + 16;

    /// <summary>Width of a tile's content.</summary>
    public double CellWidth => Math.Max(NameWidth, Width + 16);

    /// <summary>Grid pitch: the tile plus 6px of padding on each side.</summary>
    public double SlotWidth => CellWidth + 12;

    /// <summary>Grid pitch: icon, 8px gap, two name lines, 6px padding and 8px margin above and below.</summary>
    public double SlotHeight => Height + 8 + (NameLineHeight * 2) + 12 + 16;

    static double MeasureName(string? line) => new FormattedText(
        line ?? "",
        CultureInfo.CurrentCulture,
        FlowDirection.LeftToRight,
        Typeface.Default,
        NameFontSize,
        null).Width;

    [ObservableProperty]
    string _searchText = "";

    CancellationTokenSource? _searchCancellation;
    partial void OnSearchTextChanged(string value)
    {
        _searchCancellation?.Cancel();
        var cancellation = new CancellationTokenSource();
        _searchCancellation = cancellation;

        Task.Run(async () =>
        {
            try
            {
                await Task.Delay(200, cancellation.Token);
                await global::Avalonia.Threading.Dispatcher.UIThread.InvokeAsync(ApplyFilter);
            }
            catch (OperationCanceledException)
            {
            }
        });
    }

    void ApplyFilter()
    {
        IconsView.Clear();
        foreach (var icon in Icons)
        {
            if (string.IsNullOrWhiteSpace(SearchText)
                || icon.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase))
            {
                IconsView.Add(icon);
            }
        }
    }
}

public partial class IconModel : ObservableObject
{
    [ObservableProperty]
    global::TablerIcons.Icons _icon;

    [ObservableProperty]
    string _name;

    public IconModel(global::TablerIcons.Icons icon, string name)
    {
        Icon = icon;
        Name = name;
        (FirstLine, SecondLine) = IconName.Split(name);
    }

    public string FirstLine { get; }

    public string? SecondLine { get; }
}
