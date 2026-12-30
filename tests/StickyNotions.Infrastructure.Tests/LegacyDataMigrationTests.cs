using StickyNotions.Application;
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

    [Fact(DisplayName = "F13-07 arquivo antigo em uso: avisa o motivo e deixa a pasta antiga intacta")]
    public void Locked_source_leaves_the_old_folder_untouched()
    {
        var first = SaveNote(_legacy);
        var second = SaveNote(_legacy);
        using (new FileStream(PathOf(_legacy, second.Id), FileMode.Open, FileAccess.ReadWrite, FileShare.None))
        {
            var failure = Assert.Throws<NoteStoreException>(_migration.Run);

            Assert.Contains(_legacy, failure.Message, StringComparison.Ordinal);
            Assert.Contains(failure.InnerException!.Message, failure.Message, StringComparison.Ordinal);
        }

        Assert.Equal(new[] { first.Id, second.Id }.Order(), NotesIn(_legacy).Order());
        Assert.False(Directory.Exists(Path.Combine(_root, "notas")));
        Assert.True(_migration.IsPending);
    }

    [Fact(DisplayName = "F13-07 pasta nova impossível de criar: avisa e preserva as notas")]
    public void Impossible_destination_leaves_the_old_folder_untouched()
    {
        var note = SaveNote(_legacy);
        File.WriteAllText(_root, "um arquivo no lugar da pasta");

        Assert.Throws<NoteStoreException>(_migration.Run);

        Assert.Equal([note.Id], NotesIn(_legacy));
    }

    [Fact(DisplayName = "F13-07 falha durante a entrega: todas as notas continuam no disco e a próxima abertura conclui")]
    public void Failed_delivery_keeps_every_note()
    {
        var note = SaveNote(_legacy);
        Directory.CreateDirectory(PathOf(_root, note.Id)); // uma pasta no lugar do arquivo

        Assert.Throws<NoteStoreException>(_migration.Run);

        var retired = Assert.Single(Directory.GetDirectories(_appData, "Pontilhado.migrado-*"));
        Assert.Equal([note.Id], NotesIn(retired));
        Assert.True(_migration.IsPending);

        Directory.Delete(PathOf(_root, note.Id));
        _migration.Run();

        AssertFinishedWith(note.Id);
    }

    [Fact(DisplayName = "F13-08 cópia interrompida antes da confirmação é refeita com o que está na pasta antiga")]
    public void Unconfirmed_attempt_starts_over()
    {
        var edited = SaveNote(_legacy);
        var deleted = SaveNote(_legacy);
        CopyFolder(_legacy, Path.Combine(_root, ".migracao-abc"));
        File.Delete(PathOf(_legacy, deleted.Id)); // o usuário voltou ao Pontilhado, excluiu uma nota e editou a outra
        new JsonNoteStore(Path.Combine(_legacy, "notas")).Save(edited with { Color = NoteColor.Pink });

        _migration.Run();

        AssertFinishedWith(edited.Id);
        Assert.Equal(NoteColor.Pink, Assert.Single(LoadNotes()).Color);
    }

    [Fact(DisplayName = "F13-08 entrega interrompida no meio continua sem faltar nem duplicar")]
    public void Confirmed_attempt_continues()
    {
        var delivered = SaveNote(_legacy);
        var half = SaveNote(_legacy);
        var waiting = SaveNote(_legacy);
        var retired = _legacy + ".migrado-abc";
        var staging = Path.Combine(_root, ".migracao-abc");
        Directory.Move(_legacy, retired);
        CopyFolder(retired, staging);
        Directory.CreateDirectory(Path.Combine(_root, "notas"));
        File.Move(PathOf(staging, delivered.Id), PathOf(_root, delivered.Id));
        File.Copy(PathOf(staging, half.Id), PathOf(_root, half.Id));
        Assert.True(_migration.IsPending);

        _migration.Run();

        AssertFinishedWith(delivered.Id, half.Id, waiting.Id);
    }

    [Fact(DisplayName = "F13-08 termina a migração interrompida e traz também uma pasta antiga nova")]
    public void Interrupted_and_new_folders_are_both_migrated()
    {
        var interrupted = SaveNote(_legacy);
        Directory.Move(_legacy, _legacy + ".migrado-abc");
        CopyFolder(_legacy + ".migrado-abc", Path.Combine(_root, ".migracao-abc"));
        var recent = SaveNote(_legacy);

        _migration.Run();

        AssertFinishedWith(interrupted.Id, recent.Id);
    }

    [Fact(DisplayName = "F13-08 migração já entregue não traz as notas de novo")]
    public void Delivered_attempt_only_cleans_up()
    {
        var current = SaveNote(_root);
        SaveNote(_legacy + ".migrado-abc");
        Assert.False(_migration.IsPending);

        _migration.Run();

        AssertFinishedWith(current.Id);
    }

    [Fact(DisplayName = "F13-09 nota igual nas duas pastas fica uma só")]
    public void Identical_note_is_kept_once()
    {
        var note = SaveNote(_legacy);
        CopyFolder(_legacy, _root);

        _migration.Run();

        AssertFinishedWith(note.Id);
    }

    [Fact(DisplayName = "F13-09 nota diferente nas duas pastas vira dois post-its")]
    public void Different_versions_are_both_kept()
    {
        var note = SaveNote(_legacy, NoteColor.Pink);
        new JsonNoteStore(Path.Combine(_root, "notas")).Save(note with { Color = NoteColor.Blue });

        _migration.Run();

        var notes = LoadNotes();
        Assert.Equal(NoteColor.Blue, notes.Single(loaded => loaded.Id == note.Id).Color);
        var other = notes.Single(loaded => loaded.Id != note.Id);
        Assert.Equal(note with { Id = other.Id, Tags = [], Document = other.Document }, other with { Tags = [] });
        Assert.Equal(note.Document, other.Document);
        AssertFinishedWith(note.Id, other.Id);
    }

    [Fact(DisplayName = "F13-09 retomar depois de entregar um conflito não o duplica")]
    public void Resuming_after_a_conflict_does_not_duplicate_it()
    {
        var note = SaveNote(_legacy, NoteColor.Pink);
        new JsonNoteStore(Path.Combine(_root, "notas")).Save(note with { Color = NoteColor.Blue });
        CopyFolder(_legacy, Path.Combine(_appData, "guardada"));
        _migration.Run();
        var expected = LoadNotes().Select(loaded => loaded.Id).ToArray();

        // Volta ao instante em que o conflito foi gravado, mas a preparação ainda não tinha sido apagada.
        CopyFolder(Path.Combine(_appData, "guardada"), _legacy + ".migrado-abc");
        CopyFolder(Path.Combine(_appData, "guardada"), Path.Combine(_root, ".migracao-abc"));
        Directory.Delete(Path.Combine(_appData, "guardada"), recursive: true);
        _migration.Run();

        Assert.Equal(2, expected.Length);
        AssertFinishedWith(expected);
    }

    [Theory(DisplayName = "F13-09 arquivo que não é uma nota legível também mantém as duas versões")]
    [InlineData("erros.log", "antigo", "atual")]
    [InlineData("notas/a.json", "{ \"version\": 99, \"antiga\": 1 }", "{ \"version\": 99, \"atual\": 1 }")]
    [InlineData("notas/b.json", "{ ilegível", "{ outro")]
    public void Other_files_keep_both_versions(string file, string old, string current)
    {
        WriteFile(_legacy, file, old);
        WriteFile(_root, file, current);

        _migration.Run();

        Assert.Equal(current, ReadFile(file));
        var folder = Path.GetDirectoryName(Path.Combine(_root, file))!;
        var other = Assert.Single(Directory.GetFiles(folder), path => path.Contains(".pontilhado-", StringComparison.Ordinal));
        Assert.Equal(Path.GetExtension(file), Path.GetExtension(other));
        Assert.Equal(old, File.ReadAllText(other));
        Assert.Equal([_root], Directory.GetDirectories(_appData));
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

    private static IEnumerable<Guid> NotesIn(string root) =>
        Directory.GetFiles(Path.Combine(root, "notas"), "*.json").Select(path => Guid.Parse(Path.GetFileNameWithoutExtension(path)));

    private static void CopyFolder(string source, string target)
    {
        foreach (var path in FilesIn(source))
        {
            var copy = Path.Combine(target, Path.GetRelativePath(source, path));
            Directory.CreateDirectory(Path.GetDirectoryName(copy)!);
            File.Copy(path, copy);
        }
    }

    /// <summary>Só restam a pasta nova e estas notas, sem sobras da migração.</summary>
    private void AssertFinishedWith(params Guid[] ids)
    {
        Assert.Equal(ids.Order(), LoadNotes().Select(note => note.Id).Order());
        Assert.Equal(ids.Length, FilesIn(_appData).Length);
        Assert.Equal([_root], Directory.GetDirectories(_appData));
        Assert.Equal([Path.Combine(_root, "notas")], Directory.GetFileSystemEntries(_root));
        Assert.False(_migration.IsPending);
    }

    private string ReadFile(string file) => File.ReadAllText(Path.Combine(_root, file));

    private IReadOnlyList<Note> LoadNotes() => new JsonNoteStore(Path.Combine(_root, "notas")).Load().Notes;
}
