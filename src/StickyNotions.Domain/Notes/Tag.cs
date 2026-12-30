using System.Diagnostics.CodeAnalysis;
using System.Text.RegularExpressions;

namespace StickyNotions.Domain.Notes;

/// <summary>Nome de tag já limpo (F04-03 e F04-05). Comparação sem diferenciar maiúsculas.</summary>
public sealed partial class Tag : IEquatable<Tag>
{
    public const int MaxLength = 30;

    private Tag(string name) => Name = name;

    public string Name { get; }

    public static bool TryCreate(string? text, [NotNullWhen(true)] out Tag? tag)
    {
        var name = Whitespace().Replace(text ?? string.Empty, " ").Trim().TrimStart('#').Trim();
        name = name.Length > MaxLength ? name[..MaxLength].TrimEnd() : name;
        tag = name.Length == 0 ? null : new Tag(name);
        return tag is not null;
    }

    public bool Equals(Tag? other) => string.Equals(Name, other?.Name, StringComparison.OrdinalIgnoreCase);

    public override bool Equals(object? obj) => Equals(obj as Tag);

    public override int GetHashCode() => StringComparer.OrdinalIgnoreCase.GetHashCode(Name);

    public override string ToString() => Name;

    [GeneratedRegex(@"\s+")]
    private static partial Regex Whitespace();
}
