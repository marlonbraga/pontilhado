using System.IO;
using Microsoft.Win32;
using StickyNotions.Application;
using StickyNotions.Desktop.Shell;
using StickyNotions.Infrastructure;

namespace StickyNotions.Desktop.Tests;

/// <summary>Usa sinais, pastas e uma chave do registro próprios; não alcança os do usuário.</summary>
public sealed class LegacyTakeoverTests : IDisposable
{
    private const string Run = @"Software\Microsoft\Windows\CurrentVersion\Run";
    private const string Approved = @"Software\Microsoft\Windows\CurrentVersion\Explorer\StartupApproved\Run";

    private readonly string _signal = "teste-" + Guid.NewGuid();
    private readonly string _appData = Directory.CreateTempSubdirectory("sticky-notions-").FullName;
    private readonly string _registryPath = @"Software\StickyNotionsTestes-" + Guid.NewGuid();
    private readonly RegistryKey _registry;
    private readonly string _legacyFile;
    private readonly string _newFile;

    public LegacyTakeoverTests()
    {
        _registry = Registry.CurrentUser.CreateSubKey(_registryPath);
        _legacyFile = Path.Combine(_appData, "antiga", "notas", "a.txt");
        _newFile = Path.Combine(_appData, "nova", "notas", "a.txt");
        Directory.CreateDirectory(Path.GetDirectoryName(_legacyFile)!);
        File.WriteAllText(_legacyFile, "nota");
    }

    private DataLocations Migrating => new(Path.Combine(_appData, "nova"), Path.Combine(_appData, "antiga"), SharesFolderWithLegacy: false);

    public void Dispose()
    {
        _registry.Dispose();
        Registry.CurrentUser.DeleteSubKeyTree(_registryPath);
        Directory.Delete(_appData, recursive: true);
    }

    [Fact(DisplayName = "F13-10 com o Pontilhado aberto, pede para fechar e só move as notas depois")]
    public void Waits_for_the_old_version_to_close()
    {
        var old = new SingleInstance(_signal);
        var questions = 0;
        using var takeover = Takeover(Migrating, () =>
        {
            Assert.True(File.Exists(_legacyFile));
            Assert.False(File.Exists(_newFile));
            if (++questions == 2)
            {
                old.Dispose();
            }

            return true;
        });

        Assert.True(takeover.Run());

        Assert.Equal(2, questions);
        Assert.True(File.Exists(_newFile));
        Assert.False(File.Exists(_legacyFile));
    }

    [Fact(DisplayName = "F13-10 se o usuário desiste, nada é movido")]
    public void Giving_up_moves_nothing()
    {
        using var old = new SingleInstance(_signal);
        using var takeover = Takeover(Migrating, () => false);

        Assert.False(takeover.Run());

        Assert.True(File.Exists(_legacyFile));
        Assert.False(Directory.Exists(Migrating.Root));
    }

    [Theory(DisplayName = "F13-26 com a mesma pasta de notas, só continua depois que o Pontilhado fecha")]
    [InlineData(true)]
    [InlineData(false)]
    public void Shared_folder_requires_closing_the_old_version(bool closes)
    {
        var old = new SingleInstance(_signal);
        var questions = 0;
        using var takeover = Takeover(new DataLocations(Path.Combine(_appData, "antiga"), null, SharesFolderWithLegacy: true), () =>
        {
            questions++;
            old.Dispose();
            return closes;
        });

        Assert.Equal(closes, takeover.Run());

        Assert.Equal(1, questions);
        Assert.True(File.Exists(_legacyFile));
    }

    [Fact(DisplayName = "F13-07 se a migração falha, a falha chega a quem abriu e a inicialização antiga fica")]
    public void Migration_failure_is_reported()
    {
        SetValue(Run, "Pontilhado", "antigo.exe");
        using var takeover = Takeover(Migrating, () => true);
        using var locked = new FileStream(_legacyFile, FileMode.Open, FileAccess.ReadWrite, FileShare.None);

        Assert.Throws<NoteStoreException>(() => takeover.Run());

        Assert.Equal("antigo.exe", Value(Run, "Pontilhado"));
    }

    [Fact(DisplayName = "F13-25 abrir o Pontilhado com o Sticky Notions aberto aciona o gerenciador, e ele se reconhece como segundo")]
    public void Opening_the_old_version_signals_the_app()
    {
        using var takeover = Takeover(Migrating, () => true);
        Assert.True(takeover.Run());
        AssertOldVersionSignals(takeover);
    }

    [Fact(DisplayName = "F13-25 vale também se o Pontilhado estava aberto, sem nada a migrar, e foi fechado depois")]
    public void Old_version_reopened_later_signals_the_app()
    {
        var old = new SingleInstance(_signal);
        using var takeover = Takeover(new DataLocations(Path.Combine(_appData, "nova"), null, SharesFolderWithLegacy: false), () => throw new InvalidOperationException("Não deveria perguntar."));
        Assert.True(takeover.Run());

        old.Dispose();

        AssertOldVersionSignals(takeover);
    }

    [Fact(DisplayName = "F13-23 a inicialização do Pontilhado passa a ser a do Sticky Notions")]
    public void Startup_is_taken_over()
    {
        SetValue(Run, "Pontilhado", "antigo.exe");
        using var takeover = Takeover(Migrating, () => true);

        takeover.Run();

        Assert.Equal($"\"{Environment.ProcessPath}\" --inicializacao", Value(Run, "StickyNotions"));
        Assert.Null(Value(Run, "Pontilhado"));
    }

    [Fact(DisplayName = "F13-23 sem inicialização do Pontilhado, nada é ligado")]
    public void Startup_stays_off()
    {
        SetValue(Run, "Outro", "outro.exe");
        using var takeover = Takeover(Migrating, () => true);

        takeover.Run();

        Assert.Null(Value(Run, "StickyNotions"));
        Assert.Equal("outro.exe", Value(Run, "Outro"));
    }

    [Fact(DisplayName = "F13-23 inicialização desativada no Gerenciador de Tarefas continua desativada")]
    public void Disabled_startup_stays_disabled()
    {
        byte[] disabled = [3, 0, 0, 0, 1, 2, 3, 4, 5, 6, 7, 8];
        SetValue(Run, "Pontilhado", "antigo.exe");
        SetValue(Approved, "Pontilhado", disabled);
        using var takeover = Takeover(Migrating, () => true);

        takeover.Run();

        Assert.Equal(disabled, Value(Approved, "StickyNotions"));
        Assert.Null(Value(Approved, "Pontilhado"));
        Assert.Null(Value(Run, "Pontilhado"));
    }

    private LegacyTakeover Takeover(DataLocations data, Func<bool> askToClose) =>
        new(_signal, data, new StartupRegistration(_registry), askToClose);

    /// <summary>Faz o que a versão 1.0.0 faz ao abrir: procura o sinal, avisa e encerra.</summary>
    private void AssertOldVersionSignals(LegacyTakeover takeover)
    {
        using var opened = new ManualResetEventSlim();
        takeover.OnSignal(opened.Set);

        using var old = new SingleInstance(_signal);
        Assert.False(old.IsFirst);
        old.SignalFirst();

        Assert.True(opened.Wait(TimeSpan.FromSeconds(10), TestContext.Current.CancellationToken));
    }

    private void SetValue(string path, string name, object value)
    {
        using var key = _registry.CreateSubKey(path);
        key.SetValue(name, value);
    }

    private object? Value(string path, string name)
    {
        using var key = _registry.OpenSubKey(path);
        return key?.GetValue(name);
    }
}
