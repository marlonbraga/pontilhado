using System.Text.Json;
using StickyNotions.Application;
using StickyNotions.Domain.Notes;

namespace StickyNotions.Infrastructure;

/// <summary>Guarda cada post-it em um arquivo JSON (F09).</summary>
public sealed class JsonNoteStore(string directory) : INoteStore
{
    private const string Extension = ".json";
    private const string TemporaryExtension = ".tmp";
    private const string CorruptedExtension = ".corrompido";

    public NoteStoreContent Load()
    {
        var isFirstRun = !Directory.Exists(directory);
        var notes = new List<Note>();
        var warnings = new List<string>();
        try
        {
            Directory.CreateDirectory(directory);
            foreach (var path in Directory.EnumerateFiles(directory, "*" + Extension).ToList())
            {
                if (ReadNote(path, warnings) is { } note)
                {
                    notes.Add(note);
                }
            }
        }
        catch (Exception exception) when (IsFileFailure(exception))
        {
            throw new NoteStoreException($"Não foi possível abrir a pasta de notas '{directory}'.", exception);
        }

        return new NoteStoreContent(notes, isFirstRun, warnings);
    }

    public void Save(Note note)
    {
        var path = PathOf(note.Id);
        var temporary = path + TemporaryExtension;
        try
        {
            Directory.CreateDirectory(directory);
            using (var stream = new FileStream(temporary, FileMode.Create, FileAccess.Write, FileShare.None))
            {
                JsonSerializer.Serialize(stream, NoteFile.FromNote(note), NoteFile.JsonOptions);
                stream.Flush(flushToDisk: true);
            }

            File.Move(temporary, path, overwrite: true);
        }
        catch (Exception exception) when (IsFileFailure(exception))
        {
            throw new NoteStoreException("Não foi possível salvar um post-it: " + exception.Message, exception);
        }
    }

    public void Delete(Guid id)
    {
        try
        {
            if (Directory.Exists(directory))
            {
                File.Delete(PathOf(id));
            }
        }
        catch (Exception exception) when (IsFileFailure(exception))
        {
            throw new NoteStoreException("Não foi possível excluir o post-it: " + exception.Message, exception);
        }
    }

    private static bool IsFileFailure(Exception exception) => exception is IOException or UnauthorizedAccessException;

    private static Note? ReadNote(string path, List<string> warnings)
    {
        var name = Path.GetFileName(path);
        try
        {
            var bytes = File.ReadAllBytes(path);

            // A versão é lida antes do resto porque um formato futuro pode não caber no modelo atual.
            using (var json = JsonDocument.Parse(bytes))
            {
                if (json.RootElement.TryGetProperty("version", out var version) && version.GetInt32() > NoteFile.CurrentVersion)
                {
                    warnings.Add($"'{name}' foi criado por uma versão mais nova do Sticky Notions e não foi aberto.");
                    return null;
                }
            }

            return JsonSerializer.Deserialize<NoteFile>(bytes, NoteFile.JsonOptions)?.ToNote()
                ?? throw new JsonException("Arquivo vazio.");
        }
        catch (Exception exception) when (exception is JsonException or InvalidOperationException or FormatException)
        {
            File.Move(path, path + CorruptedExtension, overwrite: true);
            warnings.Add($"'{name}' está corrompido. Uma cópia foi mantida como '{name}{CorruptedExtension}'.");
            return null;
        }
        catch (Exception exception) when (IsFileFailure(exception))
        {
            warnings.Add($"'{name}' não pôde ser lido: {exception.Message}");
            return null;
        }
    }

    private string PathOf(Guid id) => Path.Combine(directory, id.ToString("D") + Extension);
}
