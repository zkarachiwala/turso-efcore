using System.Text.Json.Serialization;

namespace Turso.Data.Hrana;

// Wire model for the response side of Turso's /v2/pipeline endpoint (Hrana 2
// semantics over HTTP). Reference: https://docs.turso.tech/sdk/http/reference
//
// NOTE: written against the published spec, not yet verified against a live
// server from this environment (no outbound network access to turso.io here).
// Treat field names/shapes as "best effort from docs" until exercised for real.

internal sealed class PipelineResponse
{
    [JsonPropertyName("baton")]
    public string? Baton { get; set; }

    [JsonPropertyName("base_url")]
    public string? BaseUrl { get; set; }

    [JsonPropertyName("results")]
    public List<StreamResult> Results { get; set; } = new();
}

internal sealed class StreamResult
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = "ok"; // "ok" | "error" | "none"

    [JsonPropertyName("response")]
    public StreamResponse? Response { get; set; }

    [JsonPropertyName("error")]
    public HranaError? Error { get; set; }
}

internal sealed class HranaError
{
    [JsonPropertyName("message")]
    public string Message { get; set; } = string.Empty;

    [JsonPropertyName("code")]
    public string? Code { get; set; }
}

internal sealed class StreamResponse
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = "execute";

    [JsonPropertyName("result")]
    public StmtResult? Result { get; set; }
}

internal sealed class StmtResult
{
    [JsonPropertyName("cols")]
    public List<HranaColumn> Cols { get; set; } = new();

    [JsonPropertyName("rows")]
    public List<List<HranaValue>> Rows { get; set; } = new();

    [JsonPropertyName("affected_row_count")]
    public long AffectedRowCount { get; set; }

    [JsonPropertyName("last_insert_rowid")]
    public string? LastInsertRowId { get; set; }
}

internal sealed class HranaColumn
{
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    [JsonPropertyName("decltype")]
    public string? DeclType { get; set; }
}
