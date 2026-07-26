namespace Turso.Data.Tests;

// Turso.Data.Tests: Milestone 1 issue #4 — verify HranaValue blob (byte[]/base64)
// round-tripping against a live Turso database. Requires TURSO_URL/TURSO_TOKEN;
// skips otherwise.
public class BlobHandlingTests
{
    [SkippableFact]
    public async Task BlobParameter_RoundTrips()
    {
        LiveTurso.RequireConfigured();

        var expected = new byte[] { 0x00, 0x01, 0x7F, 0x80, 0xFF, 0xDE, 0xAD, 0xBE, 0xEF };

        await using var connection = LiveTurso.OpenConnection();
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT ? AS value";
        var parameter = command.CreateParameter();
        parameter.Value = expected;
        command.Parameters.Add(parameter);

        await using var reader = await command.ExecuteReaderAsync();
        Assert.True(await reader.ReadAsync());
        Assert.False(reader.IsDBNull(0));
        Assert.Equal(expected, (byte[])reader.GetValue(0));
    }

    [SkippableFact]
    public async Task EmptyBlobParameter_RoundTrips()
    {
        LiveTurso.RequireConfigured();

        var expected = Array.Empty<byte>();

        await using var connection = LiveTurso.OpenConnection();
        await using var command = connection.CreateCommand();
        command.CommandText = "SELECT ? AS value";
        var parameter = command.CreateParameter();
        parameter.Value = expected;
        command.Parameters.Add(parameter);

        await using var reader = await command.ExecuteReaderAsync();
        Assert.True(await reader.ReadAsync());
        Assert.False(reader.IsDBNull(0));
        Assert.Equal(expected, (byte[])reader.GetValue(0));
    }
}
