using System.Data;
using System.Data.Common;
using System.Diagnostics.CodeAnalysis;
using Turso.Data.Hrana;

namespace Turso.Data;

public sealed class TursoCommand : DbCommand
{
    private TursoConnection? _connection;
    private string _commandText = string.Empty;

    [AllowNull]
    public override string CommandText
    {
        get => _commandText;
        set => _commandText = value ?? string.Empty;
    }

    public override int CommandTimeout { get; set; } = 30;
    public override CommandType CommandType { get; set; } = CommandType.Text;
    public override bool DesignTimeVisible { get; set; }
    public override UpdateRowSource UpdatedRowSource { get; set; } = UpdateRowSource.None;

    protected override DbConnection? DbConnection
    {
        get => _connection;
        set => _connection = (TursoConnection?)value;
    }

    protected override DbParameterCollection DbParameterCollection { get; } = new TursoParameterCollection();

    protected override DbTransaction? DbTransaction { get; set; }

    public override void Cancel()
    {
        // No server-side cancellation over the Hrana HTTP pipeline; the caller's
        // CancellationToken on ExecuteReaderAsync/ExecuteNonQueryAsync is the
        // real cancellation path.
    }

    public override int ExecuteNonQuery() =>
        ExecuteNonQueryAsync(CancellationToken.None).GetAwaiter().GetResult();

    public override async Task<int> ExecuteNonQueryAsync(CancellationToken cancellationToken)
    {
        var result = await RunAsync(cancellationToken).ConfigureAwait(false);
        return checked((int)result.AffectedRowCount);
    }

    public override object? ExecuteScalar() =>
        ExecuteScalarAsync(CancellationToken.None).GetAwaiter().GetResult();

    public override async Task<object?> ExecuteScalarAsync(CancellationToken cancellationToken)
    {
        var result = await RunAsync(cancellationToken).ConfigureAwait(false);
        return result.Rows.Count > 0 && result.Rows[0].Count > 0
            ? result.Rows[0][0].ToClrValue()
            : null;
    }

    protected override DbParameter CreateDbParameter() => new TursoParameter();

    protected override DbDataReader ExecuteDbDataReader(CommandBehavior behavior) =>
        ExecuteDbDataReaderAsync(behavior, CancellationToken.None).GetAwaiter().GetResult();

    protected override async Task<DbDataReader> ExecuteDbDataReaderAsync(
        CommandBehavior behavior, CancellationToken cancellationToken)
    {
        var result = await RunAsync(cancellationToken).ConfigureAwait(false);
        return new TursoDataReader(result);
    }

    public override void Prepare()
    {
        // No separate prepare step in the Hrana v2 HTTP pipeline (each request
        // is self-contained); nothing to do.
    }

    private Task<StmtResult> RunAsync(CancellationToken cancellationToken)
    {
        if (_connection?.PipelineClient is not { } client)
        {
            throw new InvalidOperationException("TursoCommand requires an open TursoConnection.");
        }

        var parameters = ((TursoParameterCollection)DbParameterCollection).ToPositionalValues();
        return client.ExecuteAsync(CommandText, parameters, cancellationToken);
    }
}
