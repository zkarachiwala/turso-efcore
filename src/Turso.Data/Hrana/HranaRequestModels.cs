using System.Text.Json.Serialization;

namespace Turso.Data.Hrana;

// Wire model for the request side of Turso's /v2/pipeline endpoint (Hrana 2
// semantics over HTTP). Reference: https://docs.turso.tech/sdk/http/reference
// ("Hrana" isn't named there; see https://github.com/tursodatabase/libsql/blob/main/docs/HTTP_V2_SPEC.md
// for where that name comes from)
//
// NOTE: written against the published spec, not yet verified against a live
// server from this environment (no outbound network access to turso.io here).
// Treat field names/shapes as "best effort from docs" until exercised for real.

internal sealed record PipelineRequest
{
    [JsonPropertyName("baton")]
    public string? Baton { get; init; }

    [JsonPropertyName("requests")]
    public List<StreamRequest> Requests { get; init; } = new();
}

internal sealed record StreamRequest
{
    [JsonPropertyName("type")]
    public string Type { get; init; } = "execute"; // "execute" | "close"

    [JsonPropertyName("stmt")]
    public HranaStmt? Stmt { get; init; }
}

internal sealed record HranaStmt
{
    [JsonPropertyName("sql")]
    public string Sql { get; init; } = string.Empty;

    [JsonPropertyName("args")]
    public List<HranaValue>? Args { get; init; }

    [JsonPropertyName("named_args")]
    public List<HranaNamedArg>? NamedArgs { get; init; }

    [JsonPropertyName("want_rows")]
    public bool WantRows { get; init; } = true;
}

internal sealed record HranaNamedArg
{
    [JsonPropertyName("name")]
    public string Name { get; init; } = string.Empty;

    [JsonPropertyName("value")]
    public HranaValue Value { get; init; } = HranaValue.Null;
}
