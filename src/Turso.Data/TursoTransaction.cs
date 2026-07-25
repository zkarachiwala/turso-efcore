using System.Data;
using System.Data.Common;

namespace Turso.Data;

/// <summary>
/// Turso/libSQL has no native transaction handle over HTTP — a "transaction"
/// is just BEGIN/COMMIT/ROLLBACK statements sent on the same baton-tracked
/// stream, which is why this depends on all statements going through the same
/// TursoConnection (and therefore the same HranaPipelineClient) for the
/// lifetime of the transaction.
/// </summary>
public sealed class TursoTransaction : DbTransaction
{
    private readonly TursoConnection _connection;
    private bool _completed;

    internal TursoTransaction(TursoConnection connection)
    {
        _connection = connection;
    }

    protected override DbConnection DbConnection => _connection;

    public override IsolationLevel IsolationLevel => IsolationLevel.Serializable;

    public override void Commit() => RunAndComplete("COMMIT");

    public override void Rollback() => RunAndComplete("ROLLBACK");

    private void RunAndComplete(string sql)
    {
        if (_completed) return;

        using var cmd = _connection.CreateCommand();
        cmd.CommandText = sql;
        cmd.ExecuteNonQuery();
        _completed = true;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing && !_completed)
        {
            // Match ADO.NET convention: disposing an un-committed transaction rolls back.
            Rollback();
        }
        base.Dispose(disposing);
    }
}
