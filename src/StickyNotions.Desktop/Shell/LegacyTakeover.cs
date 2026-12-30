using System.IO;
using System.Security;
using StickyNotions.Infrastructure;

namespace StickyNotions.Desktop.Shell;

/// <summary>
/// Assume o lugar da versão 1.0.0 antes de qualquer nota ser carregada: espera ela fechar, traz os dados e
/// transfere a inicialização com o Windows (F13-10, F13-23, F13-25 e F13-26).
/// </summary>
/// <param name="signalName"></param>
/// <param name="data"></param>
/// <param name="startup"></param>
/// <param name="askToClose">Pede ao usuário que feche a versão antiga. Devolve falso se ele desistir.</param>
internal sealed class LegacyTakeover(string signalName, DataLocations data, StartupRegistration startup, Func<bool> askToClose) : IDisposable
{
    private SingleInstance? _signal;

    /// <summary>Devolve falso se o usuário desistiu. Falhas da migração chegam como <c>NoteStoreException</c>.</summary>
    public bool Run()
    {
        var migration = data.LegacyRoot is { } legacyRoot ? new LegacyDataMigration(legacyRoot, data.Root) : null;
        _signal = new SingleInstance(signalName);
        while (!_signal.IsFirst && (data.SharesFolderWithLegacy || migration is { IsPending: true }))
        {
            // Manter o sinal aberto faria a versão antiga parecer aberta mesmo depois de fechar.
            _signal.Dispose();
            if (!askToClose())
            {
                return false;
            }

            _signal = new SingleInstance(signalName);
        }

        // Daqui em diante o sinal fica aberto: a versão antiga o encontra, avisa e encerra sem abrir as notas.
        migration?.Run();
        TakeOverStartup();
        return true;
    }

    /// <summary>Alguém tentou abrir a versão antiga. O aviso chega em uma thread do pool.</summary>
    public void OnSignal(Action action) => _signal?.OnSignal(action);

    public void Dispose() => _signal?.Dispose();

    private void TakeOverStartup()
    {
        try
        {
            startup.TakeOver(LegacyNames.Product);
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or SecurityException)
        {
            // Não impede o uso das notas; a próxima abertura tenta de novo.
        }
    }
}
