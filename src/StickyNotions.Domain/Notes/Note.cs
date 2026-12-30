using System.Collections.Immutable;
using StickyNotions.Domain.Documents;

namespace StickyNotions.Domain.Notes;

/// <summary>Post-it. Imutável: cada mudança produz uma nova versão.</summary>
public sealed record Note
{
    public required Guid Id { get; init; }

    public NoteDocument Document { get; init; } = NoteDocument.Empty;

    public NoteColor Color { get; init; }

    public ImmutableArray<Tag> Tags { get; init; } = [];

    public NoteBounds Bounds { get; init; } = NoteBounds.Default;

    public bool IsVisible { get; init; } = true;

    public bool IsAlwaysOnTop { get; init; } = true;

    public required DateTimeOffset CreatedAt { get; init; }

    /// <summary>Última mudança de conteúdo, cor ou tags. Mover ou esconder não conta como edição.</summary>
    public required DateTimeOffset UpdatedAt { get; init; }

    /// <summary>Adiciona a tag; devolve a mesma instância se ela já existe (F04-04).</summary>
    public Note AddTag(Tag tag) => Tags.Contains(tag) ? this : this with { Tags = Tags.Add(tag) };

    public Note RemoveTag(Tag tag) => Tags.Contains(tag) ? this with { Tags = Tags.Remove(tag) } : this;
}
