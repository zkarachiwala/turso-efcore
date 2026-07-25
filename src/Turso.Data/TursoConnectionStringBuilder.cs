namespace Turso.Data;

/// <summary>
/// Parses a connection string of the form:
///   "Data Source=libsql://mydb-myorg.turso.io;Auth Token=eyJhbGciOi..."
/// or the shorthand libsql/Turso URL form with an embedded token:
///   "libsql://mydb-myorg.turso.io?authToken=eyJhbGciOi..."
/// </summary>
public sealed class TursoConnectionStringBuilder
{
    public Uri DataSource { get; set; } = default!;
    public string AuthToken { get; set; } = string.Empty;

    public static TursoConnectionStringBuilder Parse(string connectionString)
    {
        if (string.IsNullOrWhiteSpace(connectionString))
        {
            throw new ArgumentException("Connection string must not be empty.", nameof(connectionString));
        }

        // Shorthand: a bare libsql://... or https://... URL, optionally with
        // ?authToken=... query parameter.
        if (connectionString.StartsWith("libsql://", StringComparison.OrdinalIgnoreCase) ||
            connectionString.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
        {
            var uri = new Uri(connectionString.Replace("libsql://", "https://", StringComparison.OrdinalIgnoreCase));
            var query = ParseQuery(uri.Query);
            var token = query.GetValueOrDefault("authToken") ?? query.GetValueOrDefault("jwt")
                ?? throw new ArgumentException("No auth token found in connection string.");

            var baseUri = new UriBuilder(uri) { Query = string.Empty }.Uri;
            return new TursoConnectionStringBuilder { DataSource = baseUri, AuthToken = token };
        }

        // Key/value form: "Data Source=...;Auth Token=..."
        var builder = new TursoConnectionStringBuilder();
        foreach (var part in connectionString.Split(';', StringSplitOptions.RemoveEmptyEntries))
        {
            var kv = part.Split('=', 2);
            if (kv.Length != 2) continue;

            var key = kv[0].Trim();
            var value = kv[1].Trim();

            if (key.Equals("Data Source", StringComparison.OrdinalIgnoreCase))
            {
                builder.DataSource = new Uri(value.Replace("libsql://", "https://", StringComparison.OrdinalIgnoreCase));
            }
            else if (key.Equals("Auth Token", StringComparison.OrdinalIgnoreCase) ||
                     key.Equals("Token", StringComparison.OrdinalIgnoreCase))
            {
                builder.AuthToken = value;
            }
        }

        if (builder.DataSource is null)
        {
            throw new ArgumentException("Connection string must specify a Data Source.", nameof(connectionString));
        }
        if (string.IsNullOrEmpty(builder.AuthToken))
        {
            throw new ArgumentException("Connection string must specify an Auth Token.", nameof(connectionString));
        }

        return builder;
    }

    private static Dictionary<string, string> ParseQuery(string query)
    {
        var result = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (string.IsNullOrEmpty(query)) return result;

        foreach (var pair in query.TrimStart('?').Split('&', StringSplitOptions.RemoveEmptyEntries))
        {
            var kv = pair.Split('=', 2);
            var key = Uri.UnescapeDataString(kv[0]);
            var value = kv.Length > 1 ? Uri.UnescapeDataString(kv[1]) : string.Empty;
            result[key] = value;
        }

        return result;
    }
}

