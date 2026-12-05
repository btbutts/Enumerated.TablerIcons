using Avalonia;
using Avalonia.Media;
using System;

namespace TablerIcons;

internal static class IconPainter
{
    static CachedIcon?[]? _cache;

    public static void Draw(DrawingContext context, Icons icon, IBrush brush, float strokeWidth, Rect bounds)
    {
        if (bounds.Width <= 0 || bounds.Height <= 0)
            return;

        var cached = GetCached(icon);
        if (cached is null || cached.Geometries.Length == 0)
            return;

        var side = Math.Min(bounds.Width, bounds.Height);
        var originX = bounds.X + (bounds.Width - side) / 2;
        var originY = bounds.Y + (bounds.Height - side) / 2;
        var scale = side / 24;
        // Row-vector matrices apply the left-hand transform first.
        var transform = Matrix.CreateScale(scale, scale) * Matrix.CreateTranslation(originX, originY);

        // Thickness is in 24-space. The transform scales it with the icon, so
        // StrokeWidth=2 at 24px matches Tabler's stroke-width="2".
        Pen? pen = null;
        using (context.PushTransform(transform))
        {
            for (var i = 0; i < cached.Geometries.Length; i++)
            {
                var paint = cached.Paints[i];
                var stroke = paint is IconPaint.Stroke or IconPaint.StrokeAndFill;
                var fill = paint is IconPaint.Fill or IconPaint.StrokeAndFill;
                if (stroke && pen is null)
                    pen = new Pen(brush, strokeWidth, lineCap: PenLineCap.Round, lineJoin: PenLineJoin.Round);

                var geometry = cached.Geometries[i];
                var opacity = cached.Opacities[i];
                if (opacity < 1f)
                {
                    using (context.PushOpacity(opacity))
                        context.DrawGeometry(fill ? brush : null, stroke ? pen : null, geometry);
                }
                else
                {
                    context.DrawGeometry(fill ? brush : null, stroke ? pen : null, geometry);
                }
            }
        }
    }

    static CachedIcon? GetCached(Icons icon)
    {
        var index = (int)icon;
        if ((uint)index >= IconCatalog.Count)
            return null;

        _cache ??= new CachedIcon?[IconCatalog.Count];
        var cached = _cache[index];
        if (cached is not null)
            return cached;

        var definition = IconCatalog.Get(icon);
        cached = new CachedIcon(definition);
        _cache[index] = cached;
        return cached;
    }

    sealed class CachedIcon
    {
        public CachedIcon(IconDefinition definition)
        {
            if (definition.Figures is { Length: > 0 } figures)
            {
                Geometries = new StreamGeometry[figures.Length];
                Paints = new IconPaint[figures.Length];
                Opacities = new float[figures.Length];
                for (var i = 0; i < figures.Length; i++)
                {
                    Geometries[i] = StreamGeometry.Parse(figures[i].Data);
                    Paints[i] = figures[i].Paint;
                    Opacities[i] = figures[i].Opacity;
                }
                return;
            }

            if (definition.Data is null)
            {
                Geometries = [];
                Paints = [];
                Opacities = [];
                return;
            }

            Geometries = [StreamGeometry.Parse(definition.Data)];
            Paints = [definition.Paint];
            Opacities = [definition.Opacity];
        }

        public StreamGeometry[] Geometries { get; }
        public IconPaint[] Paints { get; }
        public float[] Opacities { get; }
    }
}
