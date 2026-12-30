using StickyNotions.Application;

namespace StickyNotions.Infrastructure;

/// <summary>
/// Move os dados da versão 1.0.0 para a pasta atual (F13-05 e F13-06). Tudo é copiado para uma pasta de
/// preparação e conferido antes de a pasta antiga ser renomeada, e ela só é apagada depois da entrega (AD-007).
/// </summary>
public sealed class LegacyDataMigration(string legacyRoot, string root)
{
    private const string StagingPrefix = ".migracao-";

    private readonly string _retiredPrefix = Path.TrimEndingDirectorySeparator(legacyRoot) + ".migrado-";

    public bool IsPending => Directory.Exists(legacyRoot);

    /// <summary>Não faz nada se não há o que migrar. Falhas são sinalizadas com <see cref="NoteStoreException"/>.</summary>
    public void Run()
    {
        try
        {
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
            var target = Path.Combine(root, file);
            if (File.Exists(target) && HasContent(target, File.ReadAllBytes(prepared)))
            {
                File.Delete(prepared);
                continue;
            }

            Directory.CreateDirectory(Path.GetDirectoryName(target)!);
            File.Move(prepared, target, overwrite: false);
        }

        foreach (var file in RelativeFiles(retired))
        {
            Verify(Path.Combine(root, file), File.ReadAllBytes(Path.Combine(retired, file)));
        }

        DeleteFolder(staging);
    }
}
