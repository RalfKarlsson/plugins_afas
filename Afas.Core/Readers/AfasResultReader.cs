using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Afas.Core.Readers;

public sealed class AfasResultReader : IDataReader
{
    private object[] _current;

    private readonly IEnumerator<object[]> _iterator;
    private readonly IDictionary<int, string> _indexToNameMapping;
    private readonly IDictionary<string, int> _nameToIndexMapping;

    public AfasResultReader(IEnumerable<object[]> rows, IDictionary<int, string> indexToNameMapping, IDictionary<string, int> nameToIndexMapping)
    {
        ArgumentNullException.ThrowIfNull(rows);
        ArgumentNullException.ThrowIfNull(nameToIndexMapping);
        ArgumentNullException.ThrowIfNull(indexToNameMapping);

        _indexToNameMapping = indexToNameMapping;
        _nameToIndexMapping = nameToIndexMapping;
        _iterator = rows.GetEnumerator();
    }

    public object this[string name] => _current[_nameToIndexMapping[name]];
    public object this[int i] => _current[i];

    public int Depth => 1;
    public int FieldCount => _indexToNameMapping.Count;

    public bool IsClosed { get; private set; }
    public int RecordsAffected => -1;

    public void Close()
    {
        if (IsClosed)
        {
            return;
        }

        _current = null;
        _iterator.Dispose();
        IsClosed = true;
    }

    public void Dispose() => Close();

    public bool GetBoolean(int i) => (bool)_current[i];

    public byte GetByte(int i) => (byte)_current[i];

    public long GetBytes(int i, long fieldOffset, byte[] buffer, int bufferoffset, int length)
    {
        IEnumerable<byte> data = _current[i] as IEnumerable<byte>;
        long count = 0;

        foreach (var x in data.Skip((int)fieldOffset).Take(length).Select((b, idx) => new { b, idx }))
        {
            buffer[bufferoffset + x.idx] = x.b;
            count++;
        }

        return count;
    }

    public char GetChar(int i) => (char)_current[i];

    public long GetChars(int i, long fieldoffset, char[] buffer, int bufferoffset, int length)
    {
        IEnumerable<char> data = _current[i] as IEnumerable<char>;
        long count = 0;

        foreach (var x in data.Skip((int)fieldoffset).Take(length).Select((c, idx) => new { c, idx }))
        {
            buffer[bufferoffset + x.idx] = x.c;
            count++;
        }

        return count;
    }

    public IDataReader GetData(int i) => throw new NotImplementedException();

    public string GetDataTypeName(int i) => GetFieldType(i).Name;

    public DateTime GetDateTime(int i) => (DateTime)_current[i];

    public decimal GetDecimal(int i) => (decimal)_current[i];

    public double GetDouble(int i) => (double)_current[i];

    public Type GetFieldType(int i) => _current[i].GetType();

    public float GetFloat(int i) => (float)_current[i];

    public Guid GetGuid(int i) => (Guid)_current[i];

    public short GetInt16(int i) => (short)_current[i];

    public int GetInt32(int i) => (int)_current[i];

    public long GetInt64(int i) => (long)_current[i];

    public string GetName(int i) => _indexToNameMapping[i];

    public int GetOrdinal(string name) => _nameToIndexMapping[name];

    public DataTable GetSchemaTable() => throw new NotImplementedException();

    public string GetString(int i) => (string)_current[i];

    public object GetValue(int i) => this[i];

    public int GetValues(object[] values)
    {
        int count = 0;

        for (int i = 0; i < FieldCount && i < values.Length; i++)
        {
            values[i] = this[i];
            count++;
        }

        return count;
    }

    public bool IsDBNull(int i) => _current[i] == null || _current[i] is DBNull;

    public bool NextResult() => false;

    public bool Read()
    {
        bool hasNext = _iterator.MoveNext();

        _current = _iterator.Current;

        return hasNext;
    }
}