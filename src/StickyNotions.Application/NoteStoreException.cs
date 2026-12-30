namespace StickyNotions.Application;

/// <summary>O armazenamento não conseguiu concluir uma operação.</summary>
public sealed class NoteStoreException : Exception
{
    public NoteStoreException()
    {
    }

    public NoteStoreException(string message)
        : base(message)
    {
    }

    public NoteStoreException(string message, Exception innerException)
        : base(message, innerException)
    {
    }
}
