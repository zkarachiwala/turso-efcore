namespace Turso.Data;

public sealed class TursoException : Exception
{
    public string? ErrorCode { get; }

    public TursoException(string message, string? errorCode = null) : base(message)
    {
        ErrorCode = errorCode;
    }

    public TursoException(string message, Exception innerException) : base(message, innerException)
    {
    }
}
