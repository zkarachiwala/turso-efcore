namespace Turso.Data.Tests;

/// <summary>
/// Shared helper for tests that need a live Turso database (Milestone 1 issue #2's
/// sub-issues). Reads TURSO_URL/TURSO_TOKEN from the environment; tests must call
/// <see cref="RequireConfigured"/> to skip gracefully when they're unset, so CI stays
/// green without live credentials.
/// </summary>
internal static class LiveTurso
{
    private static string? Url { get; } = Environment.GetEnvironmentVariable("TURSO_URL");
    private static string? Token { get; } = Environment.GetEnvironmentVariable("TURSO_TOKEN");

    public static void RequireConfigured() =>
        Skip.IfNot(Url is not null && Token is not null, "TURSO_URL/TURSO_TOKEN not set — skipping live-database test.");

    public static TursoConnection OpenConnection()
    {
        var connection = new TursoConnection($"Data Source={Url};Auth Token={Token}");
        connection.Open();
        return connection;
    }

    public static TursoConnection OpenConnectionWithInvalidToken()
    {
        var connection = new TursoConnection($"Data Source={Url};Auth Token=invalid-token");
        connection.Open();
        return connection;
    }
}
