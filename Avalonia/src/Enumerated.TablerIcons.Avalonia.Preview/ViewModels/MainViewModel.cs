using CommunityToolkit.Mvvm.ComponentModel;
using System;
using System.Collections.ObjectModel;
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
    global::TablerIcons.Icons? _selectedIcon;

    [ObservableProperty]
    float _strokeWidth = 2;

    [ObservableProperty]
    double _width = 90;

    [ObservableProperty]
    double _height = 90;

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
    }
}
