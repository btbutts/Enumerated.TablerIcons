using Avalonia.Controls;
using Avalonia.Headless;
using Avalonia.Headless.XUnit;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using System.Runtime.InteropServices;
using TablerIcons;

namespace Enumerated.TablerIcons.Avalonia.Tests;

public class IconImportTests
{
    [Fact]
    public void Catalog_is_generated()
    {
        Assert.NotEmpty(Enum.GetValues<Icons>());
    }

    [Fact]
    public void Sample_covers_pairs_and_outline_only_icons()
    {
        Assert.Equal(20, IconSample.All.Count());
        Assert.Equal(12, IconSample.Paired.Length);
        Assert.Equal(8, IconSample.OutlineOnly.Length);

        foreach (var icon in IconSample.Paired)
            Assert.True(Enum.IsDefined(icon));

        foreach (var icon in IconSample.OutlineOnly)
        {
            Assert.True(Enum.IsDefined(icon));
            Assert.False(Enum.TryParse<Icons>(icon + "Filled", out _));
        }

        Assert.False(Enum.TryParse<Icons>("IconTrashXOutline", out _));
        Assert.False(Enum.TryParse<Icons>("IconHeartOutline", out _));
    }

    [AvaloniaTheory]
    [MemberData(nameof(IconsUnderTest))]
    public void Each_icon_keeps_size_stroke_and_brush(Icons icon)
    {
        var control = new TablerIcon
        {
            Icon = icon,
            Width = 48,
            Height = 36,
            StrokeWidth = 1.5f,
            Brush = Brushes.Crimson
        };

        Assert.Equal(icon, control.Icon);
        Assert.Equal(48, control.Width);
        Assert.Equal(36, control.Height);
        Assert.Equal(1.5f, control.StrokeWidth);
        Assert.Same(Brushes.Crimson, control.Brush);
    }

    [AvaloniaFact]
    public void Markup_extension_applies_size_stroke_and_brush()
    {
        var created = new TablerIconExtension(Icons.IconHeart)
        {
            Width = 24,
            Height = 24,
            StrokeWidth = 1,
            Brush = Brushes.Crimson
        }.ProvideValue(null!);

        var icon = Assert.IsType<TablerIcon>(created);
        Assert.Equal(Icons.IconHeart, icon.Icon);
        Assert.Equal(24, icon.Width);
        Assert.Equal(24, icon.Height);
        Assert.Equal(1, icon.StrokeWidth);
        Assert.Same(Brushes.Crimson, icon.Brush);
    }

    [AvaloniaTheory]
    [MemberData(nameof(IconsUnderTest))]
    public void Each_icon_draws(Icons icon)
    {
        var pixels = Inspect(Render(icon, 48, 48, 2, Brushes.Black));
        Assert.True(pixels.Opaque > 10, icon + " did not draw");
    }

    [AvaloniaTheory]
    [MemberData(nameof(IconsUnderTest))]
    public void Brush_changes_the_drawn_color(Icons icon)
    {
        var red = Inspect(Render(icon, 64, 64, 2, Brushes.Red));
        var blue = Inspect(Render(icon, 64, 64, 2, Brushes.Blue));

        Assert.True(red.Red > red.Blue, icon + ": red brush should produce red pixels");
        Assert.True(blue.Blue > blue.Red, icon + ": blue brush should produce blue pixels");
    }

    [AvaloniaTheory]
    [MemberData(nameof(IconsUnderTest))]
    public void StrokeWidth_changes_outline_coverage(Icons icon)
    {
        if (icon.ToString()!.EndsWith("Filled", StringComparison.Ordinal))
            return;

        var thin = Inspect(Render(icon, 64, 64, 1, Brushes.Black));
        var thick = Inspect(Render(icon, 64, 64, 8, Brushes.Black));

        Assert.True(thick.Opaque > thin.Opaque, $"{icon}: thick {thick.Opaque} should cover more than thin {thin.Opaque}");
    }

    [AvaloniaTheory]
    [MemberData(nameof(IconsUnderTest))]
    public void Width_and_height_change_the_drawn_bounds(Icons icon)
    {
        var small = Inspect(Render(icon, 24, 24, 2, Brushes.Black));
        var large = Inspect(Render(icon, 80, 48, 2, Brushes.Black));

        Assert.True(large.InkWidth > small.InkWidth, $"{icon}: large ink {large.InkWidth} should be wider than small ink {small.InkWidth}");
        Assert.True(large.InkHeight > small.InkHeight, $"{icon}: large ink {large.InkHeight} should be taller than small ink {small.InkHeight}");
    }

    public static IEnumerable<object[]> IconsUnderTest() =>
        IconTestScope.Icons.Select(icon => new object[] { icon });

    static WriteableBitmap Render(Icons icon, double width, double height, float strokeWidth, IBrush brush)
    {
        var control = new TablerIcon
        {
            Icon = icon,
            Width = width,
            Height = height,
            StrokeWidth = strokeWidth,
            Brush = brush
        };
        var window = new Window
        {
            Width = width,
            Height = height,
            Content = control,
            Background = Brushes.Transparent,
            Padding = new global::Avalonia.Thickness(0)
        };
        window.Show();
        return window.CaptureRenderedFrame() ?? throw new InvalidOperationException("Headless frame was not captured.");
    }

    static PixelScan Inspect(WriteableBitmap bitmap)
    {
        using var frame = bitmap.Lock();
        var format = frame.Format;
        int channels = format == global::Avalonia.Platform.PixelFormat.Rgba8888 || format == global::Avalonia.Platform.PixelFormat.Bgra8888 ? 4 : throw new InvalidOperationException(format.ToString());
        bool bgra = format == global::Avalonia.Platform.PixelFormat.Bgra8888;
        int height = frame.Size.Height;
        int width = frame.Size.Width;
        var bytes = new byte[frame.RowBytes * height];
        Marshal.Copy(frame.Address, bytes, 0, bytes.Length);

        int opaque = 0, red = 0, blue = 0;
        int minX = width, minY = height, maxX = -1, maxY = -1;
        for (int y = 0; y < height; y++)
        {
            int row = y * frame.RowBytes;
            for (int x = 0; x < width; x++)
            {
                int i = row + (x * channels);
                byte c0 = bytes[i];
                byte c1 = bytes[i + 1];
                byte c2 = bytes[i + 2];
                byte alpha = bytes[i + 3];
                if (alpha < 16)
                    continue;

                byte r = bgra ? c2 : c0;
                byte b = bgra ? c0 : c2;
                opaque++;
                if (r > b + 40 && r > c1)
                    red++;
                if (b > r + 40 && b > c1)
                    blue++;
                if (x < minX) minX = x;
                if (y < minY) minY = y;
                if (x > maxX) maxX = x;
                if (y > maxY) maxY = y;
            }
        }

        return new PixelScan(opaque, red, blue, maxX < 0 ? 0 : maxX - minX + 1, maxY < 0 ? 0 : maxY - minY + 1);
    }

    readonly record struct PixelScan(int Opaque, int Red, int Blue, int InkWidth, int InkHeight);
}
