using Avalonia;
using Avalonia.Controls;
using Avalonia.Data;
using Avalonia.Media;

namespace TablerIcons;

public sealed class TablerIcon : Control
{
    static TablerIcon()
    {
        AffectsRender<TablerIcon>(
            IconProperty,
            StrokeWidthProperty,
            WidthProperty,
            MaxWidthProperty,
            MinWidthProperty,
            HeightProperty,
            MaxHeightProperty,
            MinHeightProperty,
            BrushProperty);

        WidthProperty.OverrideDefaultValue(typeof(TablerIcon), 30);
        HeightProperty.OverrideDefaultValue(typeof(TablerIcon), 30);
    }

    public static readonly StyledProperty<Icons?> IconProperty =
        AvaloniaProperty.Register<TablerIcon, Icons?>(
            nameof(Icon),
            null,
            defaultBindingMode: BindingMode.TwoWay);

    public Icons? Icon
    {
        get => GetValue(IconProperty);
        set => SetValue(IconProperty, value);
    }

    public static readonly StyledProperty<float> StrokeWidthProperty =
        AvaloniaProperty.Register<TablerIcon, float>(
            nameof(StrokeWidth),
            2f,
            defaultBindingMode: BindingMode.TwoWay);

    public float StrokeWidth
    {
        get => GetValue(StrokeWidthProperty);
        set => SetValue(StrokeWidthProperty, value);
    }

    public static readonly StyledProperty<IBrush?> BrushProperty =
        AvaloniaProperty.Register<TablerIcon, IBrush?>(
            nameof(Brush),
            Brushes.Black,
            defaultBindingMode: BindingMode.TwoWay);

    public IBrush? Brush
    {
        get => GetValue(BrushProperty);
        set => SetValue(BrushProperty, value);
    }

    public override void Render(DrawingContext context)
    {
        base.Render(context);
        if (Icon is not { } icon || Brush is not { } brush)
            return;

        IconPainter.Draw(context, icon, brush, StrokeWidth, new Rect(Bounds.Size));
    }
}
