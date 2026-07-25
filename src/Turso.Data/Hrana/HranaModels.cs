using System.Text.Json.Serialization;

namespace Turso.Data.Hrana;

// Wire model for Turso's /v2/pipeline endpoint (Hrana 2 semantics over HTTP).
// Reference: https://docs.turso.tech/sdk/http/reference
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

// Tagged-union value type: {"type":"null"} | {"type":"integer","value":"123"}
// | {"type":"float","value":1.5} | {"type":"text","value":"..."}
// | {"type":"blob","base64":"..."}
internal sealed class HranaValue
{
    [JsonPropertyName("type")]
    public string Type { get; set; } = "null";

    [JsonPropertyName("value")]
    public string? Value { get; set; }

    [JsonPropertyName("base64")]
    public string? Base64 { get; set; }

    public static readonly HranaValue Null = new() { Type = "null" };

    public static HranaValue From(object? clrValue) => clrValue switch
    {
        null or DBNull => Null,
        bool b => new HranaValue { Type = "integer", Value = b ? "1" : "0" },
        sbyte or byte or short or ushort or int or uint or long or ulong
            => new HranaValue { Type = "integer", Value = Convert.ToInt64(clrValue).ToString() },
        float or double or decimal
            => new HranaValue { Type = "float", Value = Convert.ToDouble(clrValue).ToString("R") },
        byte[] bytes => new HranaValue { Type = "blob", Base64 = Convert.ToBase64String(bytes) },
        DateTime dt => new HranaValue { Type = "text", Value = dt.ToString("O") },
        DateTimeOffset dto => new HranaValue { Type = "text", Value = dto.ToString("O") },
        _ => new HranaValue { Type = "text", Value = clrValue.ToString() }
    };

    public object? ToClrValue() => Type switch
    {
        "null" => null,
        "integer" => long.Parse(Value ?? "0"),
        "float" => double.Parse(Value ?? "0"),
        "text" => Value,
        "blob" => Convert.FromBase64String(Base64 ?? string.Empty),
        _ => Value
    };
}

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
