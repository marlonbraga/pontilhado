using System.Security.Cryptography;
using System.Text.Json;
using System.Text.Json.Nodes;
using StickyNotions.Application;

namespace StickyNotions.Infrastructure;

/// <summary>
/// Move os dados da versão 1.0.0 para a pasta atual (F13-05 a F13-09). Tudo é copiado para uma pasta de
/// preparação e conferido antes de a pasta antiga ser renomeada, e ela só é apagada depois da entrega (AD-007).
/// O que há no disco diz como retomar: preparação sem pasta renomeada é uma tentativa não confirmada, e é
/// refeita; com pasta renomeada, falta entregar; pasta renomeada sem preparação só falta apagar.
/// </summary>
public sealed class LegacyDataMigration(string legacyRoot, string root)
{
    private const string StagingPrefix = ".migracao-";

    private readonly string _retiredPrefix = Path.TrimEndingDirectorySeparator(legacyRoot) + ".migrado-";

    public bool IsPending => Directory.Exists(legacyRoot) || Undelivered().Any();

    /// <summary>Não faz nada se não há o que migrar. Falhas são sinalizadas com <see cref="NoteStoreException"/>.</summary>
    public void Run()
    {
        try
        {
            foreach (var retired in Undelivered().ToList())
            {
                Deliver(StagingOf(retired), retired);
            }

            DiscardUnconfirmed();
            if (Directory.Exists(legacyRoot))
            {
                var id = Guid.NewGuid().ToString("N");
                var staging = Path.Combine(root, StagingPrefix + id);
                Prepare(staging);
                Directory.Move(legacyRoot, _retiredPrefix + id); // a partir daqui a migração está confirmada
                Deliver(staging, _retiredPrefix + id);
            }
        }
        catch (Exception exception) when (IsFileFailure(exception))
        {
            throw new NoteStoreException(
                $"Não foi possível trazer as notas de '{legacyRoot}'. Nenhuma foi apagada. "
                + $"Feche os programas que usam essa pasta e abra o aplicativo de novo.\n\n{exception.Message}",
                exception);
        }

        CleanUp();
    }

    /// <summary>Apaga pastas antigas já entregues. O que não puder ser apagado fica para a próxima abertura.</summary>
    public void CleanUp()
    {
        try
        {
            foreach (var retired in RetiredFolders().Where(retired => !Directory.Exists(StagingOf(retired))).ToList())
            {
                DeleteFolder(retired);
            }
        }
        catch (Exception exception) when (IsFileFailure(exception))
        {
            // As notas já estão conferidas na pasta nova.
        }
    }

    private static bool IsFileFailure(Exception exception) => exception is IOException or UnauthorizedAccessException;

    private static IEnumerable<string> RelativeFiles(string folder) =>
        Directory.GetFiles(folder, "*", SearchOption.AllDirectories).Select(path => Path.GetRelativePath(folder, path));

    private static void Write(string path, byte[] content)
    {
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        using var stream = new FileStream(path, FileMode.CreateNew, FileAccess.Write, FileShare.None);
        stream.Write(content);
        stream.Flush(flushToDisk: true);
    }

    private static void Verify(string path, byte[] expected)
    {
        if (!HasContent(path, expected))
        {
            throw new IOException($"A cópia de '{path}' não confere com o original.");
        }
    }

    private static bool HasContent(string path, byte[] content) => File.ReadAllBytes(path).AsSpan().SequenceEqual(content);

    private static void DeleteFolder(string folder)
    {
        foreach (var path in Directory.GetFiles(folder, "*", SearchOption.AllDirectories))
        {
            File.SetAttributes(path, FileAttributes.Normal); // um arquivo somente leitura impediria a exclusão
        }

        Directory.Delete(folder, recursive: true);
    }

    private IEnumerable<string> RetiredFolders()
    {
        var parent = Path.GetDirectoryName(_retiredPrefix)!;
        return Directory.Exists(parent) ? Directory.EnumerateDirectories(parent, Path.GetFileName(_retiredPrefix) + "*") : [];
    }

    private string StagingOf(string retired) => Path.Combine(root, StagingPrefix + retired[_retiredPrefix.Length..]);

    private IEnumerable<string> Undelivered() => RetiredFolders().Where(retired => Directory.Exists(StagingOf(retired)));

    private void DiscardUnconfirmed()
    {
        if (Directory.Exists(root))
        {
            foreach (var staging in Directory.GetDirectories(root, StagingPrefix + "*"))
            {
                DeleteFolder(staging);
            }
        }
    }

    private void Prepare(string staging)
    {
        Directory.CreateDirectory(staging);
        foreach (var file in RelativeFiles(legacyRoot))
        {
            var content = File.ReadAllBytes(Path.Combine(legacyRoot, file));
            var copy = Path.Combine(staging, file);
            Write(copy, content);
            Verify(copy, content);
        }
    }

    private void Deliver(string staging, string retired)
    {
        foreach (var file in RelativeFiles(staging))
        {
            var prepared = Path.Combine(staging, file);
            var original = File.ReadAllBytes(prepared);
            var (target, content) = Place(file, original);
            if (!File.Exists(target))
            {
                if (!ReferenceEquals(content, original))
                {
                    var renumbered = Path.Combine(root, StagingPrefix + "nota.tmp");
                    File.Delete(renumbered);
                    Write(renumbered, content);
                    File.Move(renumbered, target, overwrite: false);
                }
                else
                {
                    Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                    File.Move(prepared, target, overwrite: false);
                    continue;
                }
            }

            File.Delete(prepared);
        }

        foreach (var file in RelativeFiles(retired))
        {
            var (target, content) = Place(file, File.ReadAllBytes(Path.Combine(retired, file)));
            Verify(target, content);
        }

        DeleteFolder(staging);
    }

    /// <summary>
    /// Destino e conteúdo de um arquivo antigo. Se já existe outro com o mesmo nome e conteúdo diferente, os dois
    /// ficam (F13-09). O nome alternativo vem do conteúdo, para que uma retomada reconheça a cópia já entregue.
    /// </summary>
    private (string Target, byte[] Content) Place(string file, byte[] original)
    {
        var target = Path.Combine(root, file);
        var content = original;
        for (var attempt = 0; File.Exists(target) && !HasContent(target, content); attempt++)
        {
            var hash = SHA256.HashData([.. original, .. BitConverter.GetBytes(attempt)]);
            var id = new Guid(hash.AsSpan(0, 16));
            if (IsNote(file) && WithId(original, id) is { } renumbered)
            {
                (target, content) = (Path.Combine(root, Path.GetDirectoryName(file)!, id + ".json"), renumbered);
            }
            else
            {
                var name = $"{Path.GetFileNameWithoutExtension(file)}.{LegacyNames.Product.ToLowerInvariant()}-{Convert.ToHexStringLower(hash.AsSpan(0, 4))}{Path.GetExtension(file)}";
                (target, content) = (Path.Combine(root, Path.GetDirectoryName(file)!, name), original);
            }
        }

        return (target, content);
    }

    private static bool IsNote(string file) =>
        Path.GetDirectoryName(file) == "notas" && Path.GetExtension(file).Equals(".json", StringComparison.OrdinalIgnoreCase);

    /// <summary>A mesma nota com outro ID, ou nulo se ela é ilegível ou de uma versão mais nova.</summary>
    private static byte[]? WithId(byte[] content, Guid id)
    {
        try
        {
            if (JsonSerializer.Deserialize<NoteFile>(content, NoteFile.JsonOptions) is not { Version: <= NoteFile.CurrentVersion } note)
            {
                return null;
            }

            _ = note.ToNote();
            var json = JsonNode.Parse(content)!;
            json["id"] = id;
            return JsonSerializer.SerializeToUtf8Bytes(json, NoteFile.JsonOptions);
        }
        catch (Exception exception) when (exception is JsonException or InvalidOperationException or FormatException or ArgumentException)
        {
            return null;
        }
    }
}
