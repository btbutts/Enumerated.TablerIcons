namespace TablerIcons;

internal enum IconPaint : byte
{
    Stroke = 1,
    Fill = 2,
    StrokeAndFill = 3,
}

internal readonly struct IconFigure
{
    public IconFigure(IconPaint paint, string data, float opacity = 1f)
    {
        Paint = paint;
        Data = data;
        Opacity = opacity;
    }

    public IconPaint Paint { get; }
    public string Data { get; }
    public float Opacity { get; }
}

internal readonly struct IconDefinition
{
    public IconDefinition(IconPaint paint, string data, float opacity = 1f)
    {
        Paint = paint;
        Data = data;
        Opacity = opacity;
    }

    public IconDefinition(IconFigure[] figures)
    {
        Figures = figures;
    }

    public IconPaint Paint { get; }
    public string? Data { get; }
    public float Opacity { get; }
    public IconFigure[]? Figures { get; }

    public bool IsEmpty => Data is null && (Figures is null || Figures.Length == 0);
}
