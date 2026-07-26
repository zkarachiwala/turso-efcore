namespace Turso.Data.Tests;

// Turso.Data.Tests: Milestone 1 issue #6 — verify integer values near/beyond
// Int64 boundaries round-trip correctly through HranaValue against a live
// Turso database. Requires TURSO_URL/TURSO_TOKEN; skips otherwise.
public class LargeIntegerTests
{
    [SkippableTheory]
    [InlineData(long.MaxValue)]
    [InlineData(long.MinValue)]
    [InlineData(0L)]
    public async Task IntegerParameter_RoundTrips(long expected)
    {
        LiveTurso.RequireConfigured();

        await using var connection = LiveTurso.OpenConnection();
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT ? AS value";
        var parameter = command.CreateParameter();
        parameter.Value = expected;
        command.Parameters.Add(parameter);

        await using var reader = await command.ExecuteReaderAsync();
        Assert.True(await reader.ReadAsync());
        Assert.Equal(expected, reader.GetInt64(0));
    }

    [SkippableFact]
    public async Task IntegerLiteral_NearInt64Max_ReturnsCorrectValue()
    {
        LiveTurso.RequireConfigured();

        await using var connection = LiveTurso.OpenConnection();
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT 9223372036854775807 AS value";

        await using var reader = await command.ExecuteReaderAsync();
        Assert.True(await reader.ReadAsync());
        Assert.Equal(long.MaxValue, reader.GetInt64(0));
    }
}
