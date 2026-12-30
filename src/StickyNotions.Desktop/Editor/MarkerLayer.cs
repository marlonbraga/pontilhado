using System.Globalization;
using System.Windows;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using StickyNotions.Desktop.Themes;
using StickyNotions.Domain.Documents;
using StickyNotions.Domain.Editing;

namespace StickyNotions.Desktop.Editor;

/// <summary>
/// Camada sobre o editor que desenha marcadores de lista, caixas de tarefa, setas de toggle e divisores.
/// Só as caixas e as setas recebem cliques; o resto passa para o editor.
/// </summary>
internal sealed class MarkerLayer : FrameworkElement
{
    private const string Placeholder = "Escreva, ou digite / para ver os blocos";
    private const double BoxSize = 15;

    private readonly BlockEditor _editor;
    private List<Marker> _markers = [];
    private bool _wasPlaceholderVisible;
    private NoteTheme? _lastTheme;

    public MarkerLayer(BlockEditor editor)
    {
        _editor = editor;
        ClipToBounds = true;
        Cursor = Cursors.Hand;
        LayoutUpdated += (_, _) => Refresh();
        editor.StateUpdated += (_, _) => Refresh();
    }

    internal IReadOnlyList<Marker> Markers => _markers;

    protected override HitTestResult? HitTestCore(PointHitTestParameters hitTestParameters) =>
        FindClickable(hitTestParameters.HitPoint) is null ? null : new PointHitTestResult(this, hitTestParameters.HitPoint);

    protected override void OnMouseLeftButtonDown(MouseButtonEventArgs e)
    {
        if (FindClickable(e.GetPosition(this)) is { } marker)
        {
            Click(marker);
            e.Handled = true;
        }
    }

    protected override void OnRender(DrawingContext drawingContext)
    {
        foreach (var marker in _markers)
        {
            Draw(drawingContext, marker);
        }

        if (_editor.State.Document.Equals(NoteDocument.Empty) && _editor.CaretRect is { IsEmpty: false } caret)
        {
            var text = Format(Placeholder, BlockStyle.BaseFontSize, _editor.Theme.Muted);
            drawingContext.DrawText(text, new Point(caret.X + 1, caret.Y + ((caret.Height - text.Height) / 2)));
        }
    }

    internal void Click(Marker marker) => _editor.Execute(state => marker.Block.Type == BlockType.ToDo
        ? BlockCommands.ToggleChecked(state, marker.Index)
        : BlockCommands.ToggleCollapsed(state, marker.Index));

    /// <summary>Recalcula as posições. Redesenha só quando algo mudou, pois redesenhar dispara LayoutUpdated de novo.</summary>
    private void Refresh()
    {
        var markers = new List<Marker>();
        var document = _editor.State.Document;
        foreach (var item in _editor.RenderedBlocks)
        {
            if (!item.Block.IsListItem && item.Block.Type != BlockType.Divider)
            {
                continue;
            }

            var line = item.Paragraph.ContentStart.GetCharacterRect(LogicalDirection.Forward);
            if (line.IsEmpty || line.Bottom < 0 || line.Top > ActualHeight)
            {
                continue;
            }

            var number = item.Block.Type == BlockType.NumberedList ? ListNumbering.GetMarker(document, item.Index) : string.Empty;
            markers.Add(new Marker(item.Index, item.Block, number, line));
        }

        var isPlaceholderVisible = document.Equals(NoteDocument.Empty);
        if (!markers.SequenceEqual(_markers) || isPlaceholderVisible != _wasPlaceholderVisible || _editor.Theme != _lastTheme)
        {
            _markers = markers;
            _wasPlaceholderVisible = isPlaceholderVisible;
            _lastTheme = _editor.Theme;
            InvalidateVisual();
        }
    }

    private Marker? FindClickable(Point point) => _markers.FirstOrDefault(marker =>
        marker.Block.Type is BlockType.ToDo or BlockType.Toggle && marker.Area.Contains(point));

    private void Draw(DrawingContext context, Marker marker)
    {
        var theme = _editor.Theme;
        var middle = marker.Line.Top + (marker.Line.Height / 2);
        var center = new Point(marker.Area.Left + (BoxSize / 2) + 1, middle);
        switch (marker.Block.Type)
        {
            case BlockType.BulletedList:
                DrawBullet(context, center, marker.Block.Indent % 3);
                break;
            case BlockType.NumberedList:
                var number = Format(marker.Number, BlockStyle.BaseFontSize, theme.Foreground);
                context.DrawText(number, new Point(marker.Area.Right - number.Width - 6, middle - (number.Height / 2)));
                break;
            case BlockType.ToDo:
                DrawCheckBox(context, center, marker.Block.IsChecked);
                break;
            case BlockType.Toggle:
                DrawArrow(context, center, marker.Block.IsCollapsed);
                break;
            case BlockType.Divider:
                var pen = new Pen(theme.Muted, 1);
                context.DrawLine(pen, new Point(marker.Line.Left, Math.Round(middle) + 0.5), new Point(ActualWidth - 4, Math.Round(middle) + 0.5));
                break;
        }
    }

    private void DrawBullet(DrawingContext context, Point center, int shape)
    {
        var brush = _editor.Theme.Foreground;
        if (shape == 0)
        {
            context.DrawEllipse(brush, null, center, 2.6, 2.6);
        }
        else if (shape == 1)
        {
            context.DrawEllipse(null, new Pen(brush, 1), center, 2.4, 2.4);
        }
        else
        {
            context.DrawRectangle(brush, null, new Rect(center.X - 2.2, center.Y - 2.2, 4.4, 4.4));
        }
    }

    private void DrawCheckBox(DrawingContext context, Point center, bool isChecked)
    {
        var theme = _editor.Theme;
        var half = (BoxSize - 1.5) / 2;
        var box = new Rect(center.X - half, center.Y - half, half * 2, half * 2);
        if (!isChecked)
        {
            context.DrawRoundedRectangle(null, new Pen(theme.Foreground, 1.4), box, 3, 3);
            return;
        }

        context.DrawRoundedRectangle(theme.Foreground, null, box, 3, 3);
        DrawPolyline(context, new Pen(theme.Background, 1.8), center, new(-3.4, 0.2), new(-1, 2.7), new(3.6, -2.6));
    }

    private void DrawArrow(DrawingContext context, Point center, bool isCollapsed)
    {
        Vector[] points = isCollapsed ? [new(-2, -4), new(2.4, 0), new(-2, 4)] : [new(-4, -2), new(0, 2.4), new(4, -2)];
        DrawPolyline(context, new Pen(_editor.Theme.Foreground, 1.8), center, points);
    }

    private static void DrawPolyline(DrawingContext context, Pen pen, Point center, params Vector[] points)
    {
        pen.StartLineCap = pen.EndLineCap = PenLineCap.Round;
        pen.LineJoin = PenLineJoin.Round;
        for (var index = 1; index < points.Length; index++)
        {
            context.DrawLine(pen, center + points[index - 1], center + points[index]);
        }
    }

    private FormattedText Format(string text, double size, Brush brush) => new(
        text,
        CultureInfo.CurrentUICulture,
        FlowDirection.LeftToRight,
        new Typeface(_editor.FontFamily, FontStyles.Normal, FontWeights.Normal, FontStretches.Normal),
        size,
        brush,
        VisualTreeHelper.GetDpi(this).PixelsPerDip);

    /// <param name="Index">Índice do bloco no documento.</param>
    /// <param name="Block">Bloco marcado.</param>
    /// <param name="Number">Texto do marcador em listas numeradas.</param>
    /// <param name="Line">Início da primeira linha do bloco.</param>
    internal sealed record Marker(int Index, Domain.Documents.Block Block, string Number, Rect Line)
    {
        /// <summary>Espaço à esquerda do texto reservado para o marcador.</summary>
        public Rect Area => new(Line.Left - BlockStyle.MarkerWidth, Line.Top, BlockStyle.MarkerWidth, Line.Height);
    }
}
