using System.Collections.Generic;
using System.Data;

namespace Afas.Core.Readers
{
    public interface IAfasResultReaderFactory
    {
        IDataReader CreateReader(IEnumerable<object[]> rows);
    }
}