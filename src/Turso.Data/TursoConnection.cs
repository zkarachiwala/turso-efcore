using System.Data;
using System.Data.Common;
using System.Diagnostics.CodeAnalysis;
using Turso.Data.Hrana;

namespace Turso.Data;

public sealed class TursoConnection : DbConnection
{
    private string _connectionString = string.Empty;
    private ConnectionState _state = ConnectionState.Closed;

    internal HranaPipelineClient? PipelineClient { get; private set; }

    public TursoConnection()
    {
    }

    public TursoConnection(string connectionString)
    {
        _connectionString = connectionString;
    }

    [AllowNull]
    public override string ConnectionString
    {
        get => _connectionString;
        set => _connectionString = value ?? string.Empty;
    }

    public override string Database => ParsedDataSource()?.Segments.LastOrDefault()?.Trim('/') ?? string.Empty;

    public override string DataSource => ParsedDataSource()?.Host ?? string.Empty;

    public override string ServerVersion => "turso-hrana-v2";

    public override ConnectionState State => _state;

    public override void ChangeDatabase(string databaseName) =>
        throw new NotSupportedException("Turso databases are addressed by connection string; use a new connection to target a different database.");

    public override void Close()
    {
        if (PipelineClient is not null)
        {
            // Fire-and-forget close is acceptable here; DisposeAsync does the real work.
            PipelineClient.CloseAsync(CancellationToken.None).GetAwaiter().GetResult();
        }
        _state = ConnectionState.Closed;
    }

    public override void Open()
    {
        var parsed = TursoConnectionStringBuilder.Parse(_connectionString);
        PipelineClient = new HranaPipelineClient(parsed.DataSource, parsed.AuthToken);
        _state = ConnectionState.Open;
    }

    public override Task OpenAsync(CancellationToken cancellationToken)
    {
        Open(); // connection setup here is just object construction; no round trip yet
        return Task.CompletedTask;
    }

    protected override DbCommand CreateDbCommand() => new TursoCommand { Connection = this };

    protected override DbTransaction BeginDbTransaction(IsolationLevel isolationLevel)
    {
        // Turso/SQLite has no isolation-level concept beyond default deferred
        // transactions; we accept and ignore the requested level for now.
        using var cmd = CreateDbCommand();
        cmd.CommandText = "BEGIN";
        cmd.ExecuteNonQuery();
        return new TursoTransaction(this);
    }

    private Uri? ParsedDataSource()
    {
        try
        {
            return TursoConnectionStringBuilder.Parse(_connectionString).DataSource;
        }
        catch
        {
            return null;
        }
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            PipelineClient?.DisposeAsync().AsTask().GetAwaiter().GetResult();
        }
        base.Dispose(disposing);
    }
}
