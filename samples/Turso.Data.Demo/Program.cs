using Turso.Data;

// Milestone 1 smoke test: open a raw TursoConnection and run SELECT 1.
// No EF Core involved yet — this only exercises Storage/Hrana.
//
// Usage:
//   TURSO_URL="libsql://your-db-your-org.turso.io" TURSO_TOKEN="eyJ..." dotnet run
//
// This has NOT been run against a live Turso database yet (no outbound
// network access from the environment this was written in). Treat it as a
// starting point to validate/debug once you have SDK + network access.

var url = Environment.GetEnvironmentVariable("TURSO_URL")
    ?? throw new InvalidOperationException("Set TURSO_URL");
var token = Environment.GetEnvironmentVariable("TURSO_TOKEN")
    ?? throw new InvalidOperationException("Set TURSO_TOKEN");

await using var connection = new TursoConnection($"Data Source={url};Auth Token={token}");
connection.Open();

await using var command = connection.CreateCommand();
command.CommandText = "SELECT 1 AS one, 'hello turso' AS greeting";

await using var reader = await command.ExecuteReaderAsync();
while (await reader.ReadAsync())
{
    for (var i = 0; i < reader.FieldCount; i++)
    {
        Console.WriteLine($"{reader.GetName(i)} = {reader.GetValue(i)}");
    }
}

Console.WriteLine("Done.");
