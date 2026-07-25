using System.Collections;
using System.Data;
using System.Data.Common;
using Turso.Data.Hrana;

namespace Turso.Data;

/// <summary>
/// Turso's /v2/pipeline endpoint returns the whole result set in one JSON
/// response body (there is no server-side cursor over plain HTTP), so this
/// reader iterates an already-materialized list of rows rather than streaming
/// from the network. Fine for typical time-tracking-sized queries; revisit if
/// a query ever needs to stream millions of rows.
/// </summary>
internal sealed class TursoDataReader : DbDataReader
{
    private readonly StmtResult _result;
    private int _rowIndex = -1;

    internal TursoDataReader(StmtResult result)
    {
        _result = result;
    }

    public override int FieldCount => _result.Cols.Count;
    public override bool HasRows => _result.Rows.Count > 0;
    public override int RecordsAffected => (int)_result.AffectedRowCount;
    public override bool IsClosed { get; } = false;

    public override bool Read()
    {
        if (_rowIndex + 1 >= _result.Rows.Count) return false;
        _rowIndex++;
        return true;
    }

    public override Task<bool> ReadAsync(CancellationToken cancellationToken) => Task.FromResult(Read());

    public override bool NextResult() => false; // v2/pipeline "execute" is single-statement, single-result-set

    public override string GetName(int ordinal) => _result.Cols[ordinal].Name ?? $"col{ordinal}";

    public override int GetOrdinal(string name) =>
        _result.Cols.FindIndex(c => string.Equals(c.Name, name, StringComparison.OrdinalIgnoreCase));

    public override object GetValue(int ordinal) => CurrentRow()[ordinal].ToClrValue() ?? DBNull.Value;

    public override bool IsDBNull(int ordinal) => CurrentRow()[ordinal].Type == "null";

    public override int GetValues(object[] values)
    {
        var row = CurrentRow();
        var count = Math.Min(values.Length, row.Count);
        for (var i = 0; i < count; i++) values[i] = row[i].ToClrValue() ?? DBNull.Value;
        return count;
    }

    public override string GetDataTypeName(int ordinal) => _result.Cols[ordinal].DeclType ?? "TEXT";

    public override Type GetFieldType(int ordinal) => CurrentRow()[ordinal].Type switch
    {
        "integer" => typeof(long),
        "float" => typeof(double),
        "blob" => typeof(byte[]),
        _ => typeof(string)
    };

    public override bool GetBoolean(int ordinal) => Convert.ToInt64(GetValue(ordinal)) != 0;
    public override byte GetByte(int ordinal) => Convert.ToByte(GetValue(ordinal));
    public override char GetChar(int ordinal) => Convert.ToChar(GetValue(ordinal));
    public override DateTime GetDateTime(int ordinal) => DateTime.Parse((string)GetValue(ordinal));
    public override decimal GetDecimal(int ordinal) => Convert.ToDecimal(GetValue(ordinal));
    public override double GetDouble(int ordinal) => Convert.ToDouble(GetValue(ordinal));
    public override float GetFloat(int ordinal) => Convert.ToSingle(GetValue(ordinal));
    public override short GetInt16(int ordinal) => Convert.ToInt16(GetValue(ordinal));
    public override int GetInt32(int ordinal) => Convert.ToInt32(GetValue(ordinal));
    public override long GetInt64(int ordinal) => Convert.ToInt64(GetValue(ordinal));
    public override string GetString(int ordinal) => (string)GetValue(ordinal);
    public override Guid GetGuid(int ordinal) => Guid.Parse((string)GetValue(ordinal));

    public override long GetBytes(int ordinal, long dataOffset, byte[]? buffer, int bufferOffset, int length)
    {
        var bytes = (byte[])GetValue(ordinal);
        if (buffer is null) return bytes.Length;
        var count = Math.Min(length, bytes.Length - (int)dataOffset);
        Array.Copy(bytes, dataOffset, buffer, bufferOffset, count);
        return count;
    }

    public override long GetChars(int ordinal, long dataOffset, char[]? buffer, int bufferOffset, int length) =>
        throw new NotSupportedException();

    public override object this[int ordinal] => GetValue(ordinal);
    public override object this[string name] => GetValue(GetOrdinal(name));

    public override int Depth => 0;

    public override IEnumerator GetEnumerator() => new DbEnumerator(this);

    private List<HranaValue> CurrentRow()
    {
        if (_rowIndex < 0 || _rowIndex >= _result.Rows.Count)
        {
            throw new InvalidOperationException("No current row; call Read() first.");
        }
        return _result.Rows[_rowIndex];
    }
}
