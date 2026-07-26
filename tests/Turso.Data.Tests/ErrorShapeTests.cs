namespace Turso.Data.Tests;

// Turso.Data.Tests: Milestone 1 issue #5 — verify HranaError.Message/Code shapes
// against a live Turso database for common failure cases. Requires
// TURSO_URL/TURSO_TOKEN; skips otherwise.
public class ErrorShapeTests
{
    [SkippableFact]
    public async Task BadSql_Throws()
    {
        LiveTurso.RequireConfigured();

        await using var connection = LiveTurso.OpenConnection();
        await using var command = connection.CreateCommand();
        command.CommandText = "SELEC 1";

        var ex = await Assert.ThrowsAsync<TursoException>(() => command.ExecuteReaderAsync());
        Assert.Equal("SQL_PARSE_ERROR", ex.ErrorCode);
        Assert.Contains("could not be parsed", ex.Message);
    }

    [SkippableFact]
    public async Task ConstraintViolation_Throws()
    {
        LiveTurso.RequireConfigured();

        var tableName = $"error_shape_test_{Guid.NewGuid():N}";

        await using var connection = LiveTurso.OpenConnection();
        await using (var create = connection.CreateCommand())
        {
            create.CommandText = $"CREATE TABLE {tableName} (id INTEGER PRIMARY KEY)";
            await create.ExecuteNonQueryAsync();
        }

        try
        {
            await using (var insert = connection.CreateCommand())
            {
                insert.CommandText = $"INSERT INTO {tableName} (id) VALUES (1)";
                await insert.ExecuteNonQueryAsync();
            }

            await using var duplicate = connection.CreateCommand();
            duplicate.CommandText = $"INSERT INTO {tableName} (id) VALUES (1)";
            var ex = await Assert.ThrowsAsync<TursoException>(() => duplicate.ExecuteNonQueryAsync());
            Assert.Equal("SQLITE_CONSTRAINT", ex.ErrorCode);
            Assert.Contains("UNIQUE constraint failed", ex.Message);
        }
        finally
        {
            await using var drop = connection.CreateCommand();
            drop.CommandText = $"DROP TABLE IF EXISTS {tableName}";
            await drop.ExecuteNonQueryAsync();
        }
    }

    [SkippableFact]
    public async Task AuthFailure_Throws()
    {
        LiveTurso.RequireConfigured();

        await using var connection = LiveTurso.OpenConnectionWithInvalidToken();
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT 1";

        var ex = await Assert.ThrowsAsync<TursoException>(() => command.ExecuteReaderAsync());
        Assert.Null(ex.ErrorCode);
        Assert.Contains("HTTP 400", ex.Message);
        Assert.Contains("InvalidToken", ex.Message);
    }
}
