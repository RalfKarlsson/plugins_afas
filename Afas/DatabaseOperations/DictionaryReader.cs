using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;

namespace Afas
{
    public sealed class DictionaryDataReader : IDataReader
    {
        private readonly IEnumerator<IDictionary<string, object>> iterator;
        private IDictionary<string, object> current;
        private IDictionary<int, string> indexToNameMapping;
        private IDictionary<string, int> nameToIndexMapping;

        public DictionaryDataReader(IEnumerable<IDictionary<string, object>> dictionaries)
        {
            if (dictionaries == null)
            {
                throw new ArgumentNullException(nameof(dictionaries));
            }

            iterator = dictionaries.GetEnumerator();
        }

        public object this[string name] => current[name];
        public object this[int i] => current[indexToNameMapping[i]];

        public int Depth => 1;
        public int FieldCount => indexToNameMapping.Count;

        public bool IsClosed { get; private set; }
        public int RecordsAffected => -1;

        public void Close()
        {
            if (IsClosed == false)
            {
                current = null;
                iterator.Dispose();
                IsClosed = true;
            }
        }

        public void Dispose()
        {
            Close();
        }

        public bool GetBoolean(int i)
        {
            return (bool)current[indexToNameMapping[i]];
        }

        public byte GetByte(int i)
        {
            return (byte)current[indexToNameMapping[i]];
        }

        public long GetBytes(int i, long fieldOffset, byte[] buffer, int bufferoffset, int length)
        {
            var data = current[indexToNameMapping[i]] as IEnumerable<byte>;
            long count = 0;
            foreach (var x in data.Skip((int)fieldOffset).Take(length).Select((b, idx) => new { b, idx }))
            {
                buffer[bufferoffset + x.idx] = x.b;
                count++;
            }
            return count;
        }

        public char GetChar(int i)
        {
            return (char)current[indexToNameMapping[i]];
        }

        public long GetChars(int i, long fieldoffset, char[] buffer, int bufferoffset, int length)
        {
            var data = current[indexToNameMapping[i]] as IEnumerable<char>;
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

        public DateTime GetDateTime(int i) => (DateTime)current[indexToNameMapping[i]];

        public decimal GetDecimal(int i) => (decimal)current[indexToNameMapping[i]];

        public double GetDouble(int i) => (double)current[indexToNameMapping[i]];

        public Type GetFieldType(int i) => current[indexToNameMapping[i]].GetType();

        public float GetFloat(int i) => (float)current[indexToNameMapping[i]];

        public Guid GetGuid(int i) => (Guid)current[indexToNameMapping[i]];

        public short GetInt16(int i) => (short)current[indexToNameMapping[i]];

        public int GetInt32(int i) => (int)current[indexToNameMapping[i]];

        public long GetInt64(int i) => (long)current[indexToNameMapping[i]];

        public string GetName(int i) => indexToNameMapping[i];

        public int GetOrdinal(string name) => nameToIndexMapping[name];

        public DataTable GetSchemaTable() => throw new NotImplementedException();

        public string GetString(int i) => (string)current[indexToNameMapping[i]];

        public object GetValue(int i) => this[i];

        public int GetValues(object[] values)
        {
            int count = 0;
            for (int i = 0; i < this.FieldCount && i < values.Length; i++)
            {
                values[i] = this[i];
                count++;
            }
            return count;
        }

        public bool IsDBNull(int i)
        {
            return current[indexToNameMapping[i]] == null
                || current[indexToNameMapping[i]] is DBNull;
        }

        public bool NextResult() => false;

        public bool Read()
        {
            var hasNext = iterator.MoveNext();

            if (hasNext)
            {
                current = iterator.Current;
                if (indexToNameMapping == null || nameToIndexMapping == null)
                {
                    indexToNameMapping = current.Keys.Select((x, i) => new { x, i }).ToDictionary(x => x.i, x => x.x);
                    nameToIndexMapping = indexToNameMapping.ToDictionary(kv => kv.Value, kv => kv.Key);
                }
            }

            return hasNext;
        }
    }
}