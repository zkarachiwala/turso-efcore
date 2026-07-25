using System.Text.Json.Serialization;

namespace Turso.Data.Hrana;

// Wire model for the request side of Turso's /v2/pipeline endpoint (Hrana 2
// semantics over HTTP). Reference: https://docs.turso.tech/sdk/http/reference
//
// NOTE: written against the published spec, not yet verified against a live
// server from this environment (no outbound network access to turso.io here).
// Treat field names/shapes as "best effort from docs" until exercised for real.

internal sealed class PipelineRequest
{
    [JsonPropertyName("baton")]
    public string? Baton { get; set; }

    [JsonPropertyName("requests")]
    public List<StreamRequest> Requests { get; set; } = new();
}

internal sealed class StreamRequest
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = "execute"; // "execute" | "close"

    [JsonPropertyName("stmt")]
    public HranaStmt? Stmt { get; set; }
}

internal sealed class HranaStmt
{
    [JsonPropertyName("sql")]
    public string Sql { get; set; } = string.Empty;

    [JsonPropertyName("args")]
    public List<HranaValue>? Args { get; set; }

    [JsonPropertyName("named_args")]
    public List<HranaNamedArg>? NamedArgs { get; set; }

    [JsonPropertyName("want_rows")]
    public bool WantRows { get; set; } = true;
}

internal sealed class HranaNamedArg
{
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    [JsonPropertyName("value")]
    public HranaValue Value { get; set; } = HranaValue.Null;
}
