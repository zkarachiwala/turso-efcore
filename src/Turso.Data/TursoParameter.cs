using System.Collections;
using System.Data;
using System.Data.Common;

namespace Turso.Data;

public sealed class TursoParameter : DbParameter
{
    public override DbType DbType { get; set; } = DbType.Object;
    public override ParameterDirection Direction { get; set; } = ParameterDirection.Input;
    public override bool IsNullable { get; set; }
    public override string ParameterName { get; set; } = string.Empty;
    public override string SourceColumn { get; set; } = string.Empty;
    public override object? Value { get; set; }
    public override bool SourceColumnNullMapping { get; set; }
    public override int Size { get; set; }

    public override void ResetDbType() => DbType = DbType.Object;
}

public sealed class TursoParameterCollection : DbParameterCollection
{
    private readonly List<TursoParameter> _items = new();

    public override int Count => _items.Count;
    public override object SyncRoot { get; } = new();

    public override int Add(object value)
    {
        _items.Add((TursoParameter)value);
        return _items.Count - 1;
    }

    public override void AddRange(Array values)
    {
        foreach (var value in values) Add(value!);
    }

    public override void Clear() => _items.Clear();

    public override bool Contains(object value) => _items.Contains((TursoParameter)value);

    public override bool Contains(string value) => IndexOf(value) >= 0;

    public override void CopyTo(Array array, int index) =>
        ((ICollection)_items).CopyTo(array, index);

    public override IEnumerator GetEnumerator() => _items.GetEnumerator();

    protected override DbParameter GetParameter(int index) => _items[index];

    protected override DbParameter GetParameter(string parameterName) =>
        _items[IndexOf(parameterName)];

    public override int IndexOf(object value) => _items.IndexOf((TursoParameter)value);

    public override int IndexOf(string parameterName) =>
        _items.FindIndex(p => p.ParameterName == parameterName);

    public override void Insert(int index, object value) =>
        _items.Insert(index, (TursoParameter)value);

    public override void Remove(object value) => _items.Remove((TursoParameter)value);

    public override void RemoveAt(int index) => _items.RemoveAt(index);

    public override void RemoveAt(string parameterName) => RemoveAt(IndexOf(parameterName));

    protected override void SetParameter(int index, DbParameter value) =>
        _items[index] = (TursoParameter)value;

    protected override void SetParameter(string parameterName, DbParameter value) =>
        SetParameter(IndexOf(parameterName), value);

    // Positional (?  or ?NNN) parameter ordering is what Hrana's "args" array expects.
    internal IReadOnlyList<object?> ToPositionalValues() =>
        _items.Select(p => p.Value).ToList();
}
