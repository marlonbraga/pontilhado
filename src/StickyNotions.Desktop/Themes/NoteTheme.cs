using System.Windows;
using System.Windows.Media;
using StickyNotions.Domain.Notes;

namespace StickyNotions.Desktop.Themes;

/// <summary>Cores e pincéis de um post-it (F03).</summary>
public sealed class NoteTheme
{
    private const double DotSpacing = 16;
    private const double DotRadius = 0.9;

    private static readonly Color Ink = Color.FromRgb(0x37, 0x35, 0x2F);

    private static readonly Dictionary<NoteColor, NoteTheme> Themes = new[]
    {
        new NoteTheme(NoteColor.Cream, "Creme", "#FDFBF3", "#DDD6C3", Ink),
        new NoteTheme(NoteColor.Yellow, "Amarelo", "#FFF4C2", "#E5D38A", Ink),
        new NoteTheme(NoteColor.Peach, "Pêssego", "#FFE6D3", "#E8C2A4", Ink),
        new NoteTheme(NoteColor.Pink, "Rosa", "#FCE1E8", "#E3B7C3", Ink),
        new NoteTheme(NoteColor.Lilac, "Lilás", "#ECE4F8", "#CBBCE2", Ink),
        new NoteTheme(NoteColor.Blue, "Azul", "#DFEDF9", "#B2CBE1", Ink),
        new NoteTheme(NoteColor.Green, "Verde", "#E2F1E0", "#B5D1B1", Ink),
        new NoteTheme(NoteColor.Graphite, "Grafite", "#2F3134", "#4A4D52", Color.FromRgb(0xEC, 0xEB, 0xE8)),
    }.ToDictionary(theme => theme.Key);

    private NoteTheme(NoteColor color, string name, string background, string dots, Color ink)
    {
        Key = color;
        Name = name;
        BackgroundColor = Parse(background);
        DotColor = Parse(dots);
        InkColor = ink;
        Background = Freeze(new SolidColorBrush(BackgroundColor));
        Dots = Freeze(new SolidColorBrush(DotColor));
        Foreground = Freeze(new SolidColorBrush(ink));
        Muted = Freeze(new SolidColorBrush(ink) { Opacity = 0.5 });
        Subtle = Freeze(new SolidColorBrush(ink) { Opacity = 0.08 });
        Paper = Freeze(CreatePaper(Background, Dots));
    }

    public static IReadOnlyCollection<NoteTheme> All => Themes.Values;

    public NoteColor Key { get; }

    public string Name { get; }

    public Color BackgroundColor { get; }

    public Color DotColor { get; }

    public Color InkColor { get; }

    public Brush Background { get; }

    public Brush Dots { get; }

    public Brush Foreground { get; }

    /// <summary>Texto secundário, como tarefas concluídas.</summary>
    public Brush Muted { get; }

    /// <summary>Fundo de código e de itens sob o mouse.</summary>
    public Brush Subtle { get; }

    /// <summary>Fundo com a grade de pontos.</summary>
    public Brush Paper { get; }

    public static NoteTheme Of(NoteColor color) => Themes[color];

    private static DrawingBrush CreatePaper(Brush background, Brush dots)
    {
        var tile = new Rect(0, 0, DotSpacing, DotSpacing);
        var center = new Point(DotSpacing / 2, DotSpacing / 2);
        var drawing = new DrawingGroup
        {
            Children =
            {
                new GeometryDrawing(background, null, new RectangleGeometry(tile)),
                new GeometryDrawing(dots, null, new EllipseGeometry(center, DotRadius, DotRadius)),
            },
        };
        return new DrawingBrush(drawing)
        {
            TileMode = TileMode.Tile,
            Viewport = tile,
            ViewportUnits = BrushMappingMode.Absolute,
            Viewbox = tile,
            ViewboxUnits = BrushMappingMode.Absolute,
        };
    }

    private static Color Parse(string hex) => (Color)ColorConverter.ConvertFromString(hex);

    private static T Freeze<T>(T brush)
        where T : Freezable
    {
        brush.Freeze();
        return brush;
    }
}
