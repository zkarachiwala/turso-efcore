namespace Turso.Data.Tests;

// Turso.Data.Tests: Milestone 1 issue #3 — verify HranaValue null round-tripping
// against a live Turso database. Requires TURSO_URL/TURSO_TOKEN; skips otherwise.
public class NullHandlingTests
{
    [SkippableFact]
    public async Task NullParameter_RoundTrips()
    {
        LiveTurso.RequireConfigured();

        await using var connection = LiveTurso.OpenConnection();
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT ? AS value";
        var parameter = command.CreateParameter();
        parameter.Value = null;
        command.Parameters.Add(parameter);

        await using var reader = await command.ExecuteReaderAsync();
        Assert.True(await reader.ReadAsync());
        Assert.True(reader.IsDBNull(0));
        Assert.Equal(DBNull.Value, reader.GetValue(0));
    }

    [SkippableFact]
    public async Task NullLiteral_ReturnsDbNull()
    {
        LiveTurso.RequireConfigured();

        await using var connection = LiveTurso.OpenConnection();
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT NULL AS value";

        await using var reader = await command.ExecuteReaderAsync();
        Assert.True(await reader.ReadAsync());
        Assert.True(reader.IsDBNull(0));
        Assert.Equal(DBNull.Value, reader.GetValue(0));
    }
}
