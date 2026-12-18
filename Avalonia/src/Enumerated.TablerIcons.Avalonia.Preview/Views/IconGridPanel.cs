using Avalonia;
using Avalonia.Controls;
using System;

namespace Enumerated.TablerIcons.Avalonia.Preview.Views;

/// <summary>
/// Uniform columns, centered as a block, with a partial last row starting at the first column.
/// Deriving from <see cref="WrapPanel"/> reuses its measure pass.
/// </summary>
public class IconGridPanel : WrapPanel
{
    protected override Size ArrangeOverride(Size finalSize)
    {
        var columns = Math.Max(1, (int)(finalSize.Width / ItemWidth));
        var left = Math.Floor(Math.Max(0, finalSize.Width - (columns * ItemWidth)) / 2);

        for (var i = 0; i < Children.Count; i++)
        {
            Children[i].Arrange(new Rect(
                left + (i % columns * ItemWidth),
                i / columns * ItemHeight,
                ItemWidth,
                ItemHeight));
        }

        return finalSize;
    }
}
