using StickyNotions.Domain.Notes;

namespace StickyNotions.Infrastructure.Tests;

public sealed class LegacyDataMigrationTests : IDisposable
{
    private readonly string _appData = Directory.CreateTempSubdirectory("sticky-notions-").FullName;
    private readonly string _legacy;
    private readonly string _root;
    private readonly LegacyDataMigration _migration;

    public LegacyDataMigrationTests()
    {
        _legacy = Path.Combine(_appData, "Pontilhado");
        _root = Path.Combine(_appData, "StickyNotions");
        _migration = new LegacyDataMigration(_legacy, _root);
    }

    public void Dispose() => Directory.Delete(_appData, recursive: true);

    [Fact(DisplayName = "F13-05 move notas e todos os outros arquivos para a pasta nova")]
    public void Everything_moves_to_the_new_folder()
    {
        var note = SaveNote(_legacy);
        WriteFile(_legacy, "erros.log", "erro antigo");
        WriteFile(_legacy, "notas/x.json.corrompido", "{");
        WriteFile(_legacy, "backup/antigo/nota.txt", "cópia");
        Assert.True(_migration.IsPending);

        _migration.Run();

        var content = new JsonNoteStore(Path.Combine(_root, "notas")).Load();
        Assert.Equal(note.Id, Assert.Single(content.Notes).Id);
        Assert.False(content.IsFirstRun);
        Assert.Equal("erro antigo", ReadFile("erros.log"));
        Assert.Equal("{", ReadFile("notas/x.json.corrompido"));
        Assert.Equal("cópia", ReadFile("backup/antigo/nota.txt"));
        Assert.Equal(4, FilesIn(_appData).Length);
        Assert.False(_migration.IsPending);
    }

    [Fact(DisplayName = "F13-05 junta as notas quando a pasta nova já tem outras")]
    public void Notes_join_the_ones_already_there()
    {
        var old = SaveNote(_legacy);
        var current = SaveNote(_root);

        _migration.Run();

        Assert.Equal(new[] { old.Id, current.Id }.Order(), LoadNotes().Select(note => note.Id).Order());
    }

    [Fact(DisplayName = "F13-06 apaga a pasta antiga depois de entregar conteúdo idêntico")]
    public void Old_folder_is_deleted_after_an_identical_delivery()
    {
        var note = SaveNote(_legacy);
        var original = File.ReadAllBytes(PathOf(_legacy, note.Id));
        File.SetAttributes(PathOf(_legacy, note.Id), FileAttributes.ReadOnly);

        _migration.Run();

        Assert.Equal(original, File.ReadAllBytes(PathOf(_root, note.Id)));
        Assert.Equal([_root], Directory.GetDirectories(_appData));
        Assert.Equal([Path.Combine(_root, "notas")], Directory.GetDirectories(_root));
    }

    [Fact(DisplayName = "F13-06 pasta antiga que restou de uma migração concluída é apagada na abertura seguinte")]
    public void Leftover_of_a_finished_migration_is_deleted()
    {
        WriteFile(_appData, "Pontilhado.migrado-abc/notas/n.json", "já entregue");

        _migration.CleanUp();

        Assert.Empty(Directory.GetDirectories(_appData));
    }

    [Fact(DisplayName = "F13-05 sem pasta antiga, nada é criado")]
    public void Nothing_happens_without_an_old_folder()
    {
        _migration.Run();

        Assert.False(_migration.IsPending);
        Assert.Empty(Directory.GetFileSystemEntries(_appData));
    }

    private static string PathOf(string root, Guid id) => Path.Combine(root, "notas", id + ".json");

    private static string[] FilesIn(string folder) => Directory.GetFiles(folder, "*", SearchOption.AllDirectories);

    private static Note SaveNote(string root, NoteColor color = NoteColor.Cream)
    {
        var date = new DateTimeOffset(2026, 1, 2, 3, 4, 5, TimeSpan.Zero);
        var note = new Note { Id = Guid.NewGuid(), CreatedAt = date, UpdatedAt = date, Color = color };
        new JsonNoteStore(Path.Combine(root, "notas")).Save(note);
        return note;
    }

    private static void WriteFile(string root, string file, string text)
    {
        var path = Path.Combine(root, file);
        Directory.CreateDirectory(Path.GetDirectoryName(path)!);
        File.WriteAllText(path, text);
    }

    private string ReadFile(string file) => File.ReadAllText(Path.Combine(_root, file));

    private IReadOnlyList<Note> LoadNotes() => new JsonNoteStore(Path.Combine(_root, "notas")).Load().Notes;
}
