namespace StickyNotions.Domain.Notes;

/// <summary>Posição e tamanho na tela, em unidades independentes de resolução.</summary>
public readonly record struct NoteBounds(double Left, double Top, double Width, double Height)
{
    public const double MinWidth = 180;
    public const double MinHeight = 140;

    /// <summary>Área mínima da faixa de arrastar que precisa estar visível para o post-it ser alcançável.</summary>
    private const double MinVisibleWidth = 60;
    private const double HeaderHeight = 30;

    public static readonly NoteBounds Default = new(120, 120, 300, 300);

    private double Right => Left + Width;

    private double Bottom => Top + Height;

    public NoteBounds Offset(double delta) => this with { Left = Left + delta, Top = Top + delta };

    /// <summary>
    /// Garante que o post-it possa ser alcançado com o mouse (F02-07). Mantém a posição se a
    /// faixa superior estiver visível em alguma tela; senão, encaixa na primeira.
    /// </summary>
    public NoteBounds EnsureReachable(IReadOnlyList<NoteBounds> screens)
    {
        var sized = this with { Width = Math.Max(Width, MinWidth), Height = Math.Max(Height, MinHeight) };
        if (screens.Count == 0 || screens.Any(sized.HasHeaderInside))
        {
            return sized;
        }

        var screen = screens[0];
        var width = Math.Min(sized.Width, screen.Width);
        var height = Math.Min(sized.Height, screen.Height);
        return new NoteBounds(
            Math.Clamp(sized.Left, screen.Left, screen.Right - width),
            Math.Clamp(sized.Top, screen.Top, screen.Bottom - height),
            width,
            height);
    }

    private bool HasHeaderInside(NoteBounds screen) =>
        Math.Min(Right, screen.Right) - Math.Max(Left, screen.Left) >= MinVisibleWidth
        && Top >= screen.Top
        && Top + HeaderHeight <= screen.Bottom;
}
