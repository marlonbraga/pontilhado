namespace StickyNotions.Domain.Documents;

/// <summary>Trecho de texto com formatação uniforme.</summary>
public readonly record struct TextSpan(string Text, TextFormat Format);
