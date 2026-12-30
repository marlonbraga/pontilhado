using System.Text.Json;
using System.Text.Json.Serialization;
using StickyNotions.Domain.Documents;
using StickyNotions.Domain.Notes;

namespace StickyNotions.Infrastructure;

/// <summary>
/// Formato do arquivo de um post-it. Separado do domínio para que refatorar o código não
/// mude o que já está gravado no computador das pessoas.
/// </summary>
internal sealed record NoteFile
{
    public const int CurrentVersion = 1;

    public static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true,
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingDefault,
        Encoder = System.Text.Encodings.Web.JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
        RespectNullableAnnotations = true,
        Converters = { new JsonStringEnumConverter(JsonNamingPolicy.CamelCase, allowIntegerValues: false) },
    };

    [JsonRequired]
    public int Version { get; init; }

    [JsonRequired]
    public Guid Id { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public NoteColor Color { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public bool Visible { get; init; } = true;

    [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
    public bool AlwaysOnTop { get; init; } = true;

    public DateTimeOffset CreatedAt { get; init; }

    public DateTimeOffset UpdatedAt { get; init; }

    public BoundsData? Bounds { get; init; }

    public IReadOnlyList<string> Tags { get; init; } = [];

    [JsonRequired]
    public IReadOnlyList<BlockData> Blocks { get; init; } = [];

    public static NoteFile FromNote(Note note) => new()
    {
        Version = CurrentVersion,
        Id = note.Id,
        Color = note.Color,
        Visible = note.IsVisible,
        AlwaysOnTop = note.IsAlwaysOnTop,
        CreatedAt = note.CreatedAt,
        UpdatedAt = note.UpdatedAt,
        Bounds = new BoundsData(note.Bounds.Left, note.Bounds.Top, note.Bounds.Width, note.Bounds.Height),
        Tags = [.. note.Tags.Select(tag => tag.Name)],
        Blocks = [.. note.Document.Blocks.Select(BlockData.FromBlock)],
    };

    public Note ToNote()
    {
        var note = new Note
        {
            Id = Id,
            Color = Color,
            IsVisible = Visible,
            IsAlwaysOnTop = AlwaysOnTop,
            CreatedAt = CreatedAt,
            UpdatedAt = UpdatedAt,
            Bounds = Bounds is { } bounds ? new NoteBounds(bounds.Left, bounds.Top, bounds.Width, bounds.Height) : NoteBounds.Default,
            Document = NoteDocument.Create(Blocks.Select(block => block.ToBlock())),
        };
        return Tags.Aggregate(note, (current, name) => Tag.TryCreate(name, out var tag) ? current.AddTag(tag) : current);
    }

    [method: JsonConstructor]
    internal sealed record BoundsData(double Left, double Top, double Width, double Height);

    internal sealed record BlockData
    {
        [JsonIgnore(Condition = JsonIgnoreCondition.Never)]
        public BlockType Type { get; init; }

        public int Indent { get; init; }

        public bool Checked { get; init; }

        public bool Collapsed { get; init; }

        public IReadOnlyList<SpanData> Text { get; init; } = [];

        public static BlockData FromBlock(Block block) => new()
        {
            Type = block.Type,
            Indent = block.Indent,
            Checked = block.IsChecked,
            Collapsed = block.IsCollapsed,
            Text = [.. block.Text.Spans.Select(SpanData.FromSpan)],
        };

        public Block ToBlock() => new(Type, RichText.From(Text.Select(span => span.ToSpan())), Indent, Checked, Collapsed);
    }

    internal sealed record SpanData
    {
        [JsonRequired]
        public string Value { get; init; } = string.Empty;

        /// <summary>Estilos separados por vírgula, como <c>bold, italic</c>.</summary>
        public InlineStyle Style { get; init; }

        public string? Link { get; init; }

        public static SpanData FromSpan(TextSpan span) =>
            new() { Value = span.Text, Style = span.Format.Style, Link = span.Format.Link };

        public TextSpan ToSpan() => new(Value, new TextFormat(Style, Link));
    }
}
