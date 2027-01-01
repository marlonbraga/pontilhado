namespace StickyNotions.Traceability.Tests;

/// <summary>Textos de exemplo em arquivos <c>.txt</c>, que a verificação do repositório real não lê.</summary>
internal static class Sample
{
    public static string Read(string name) => Repository.Read($"tests/StickyNotions.Traceability.Tests/Samples/{name}.txt");
}
