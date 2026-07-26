using System.Text.Json.Serialization;

namespace Turso.Data.Hrana;

// Wire model for the response side of Turso's /v2/pipeline endpoint (Hrana 2
// semantics over HTTP). Reference: https://docs.turso.tech/sdk/http/reference
// ("Hrana" isn't named there; see https://github.com/tursodatabase/libsql/blob/main/docs/HTTP_V2_SPEC.md
// for where that name comes from)
//
// NOTE: written against the published spec, not yet verified against a live
// server from this environment (no outbound network access to turso.io here).
// Treat field names/shapes as "best effort from docs" until exercised for real.

internal sealed record PipelineResponse
{
    [JsonPropertyName("baton")]
    public string? Baton { get; init; }

    [JsonPropertyName("base_url")]
    public string? BaseUrl { get; init; }

    [JsonPropertyName("results")]
    public List<StreamResult> Results { get; init; } = new();
}

internal sealed record StreamResult
{
    [JsonPropertyName("type")]
    public string Type { get; init; } = "ok"; // "ok" | "error" | "none"

    [JsonPropertyName("response")]
    public StreamResponse? Response { get; init; }

    [JsonPropertyName("error")]
    public HranaError? Error { get; init; }
}

internal sealed record HranaError
{
    [JsonPropertyName("message")]
    public string Message { get; init; } = string.Empty;

    [JsonPropertyName("code")]
    public string? Code { get; init; }
}

internal sealed record StreamResponse
{
    [JsonPropertyName("type")]
    public string Type { get; init; } = "execute";

    [JsonPropertyName("result")]
    public StmtResult? Result { get; init; }
}

internal sealed record StmtResult
{
    [JsonPropertyName("cols")]
    public List<HranaColumn> Cols { get; init; } = new();

    [JsonPropertyName("rows")]
    public List<List<HranaValue>> Rows { get; init; } = new();

    [JsonPropertyName("affected_row_count")]
    public long AffectedRowCount { get; init; }

    [JsonPropertyName("last_insert_rowid")]
    public string? LastInsertRowId { get; init; }
}

internal sealed record HranaColumn
{
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    [JsonPropertyName("decltype")]
    public string? DeclType { get; init; }
}
