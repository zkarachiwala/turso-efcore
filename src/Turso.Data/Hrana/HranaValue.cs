using System.Text.Json.Serialization;

namespace Turso.Data.Hrana;

// Tagged-union value type: {"type":"null"} | {"type":"integer","value":"123"}
// | {"type":"float","value":1.5} | {"type":"text","value":"..."}
// | {"type":"blob","base64":"..."}
internal sealed record HranaValue
{
    [JsonPropertyName("type")]
    public string Type { get; init; } = "null";

    [JsonPropertyName("value")]
    public string? Value { get; init; }

    [JsonPropertyName("base64")]
    public string? Base64 { get; init; }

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
