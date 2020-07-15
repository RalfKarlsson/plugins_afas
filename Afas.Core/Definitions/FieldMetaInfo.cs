using System;

namespace Afas.Core.Definitions
{
    public class FieldMetaInfo
    {
        public string Id { get; set; }
        public string FieldId { get; set; }
        public AfasDataType DataType { get; set; }
        public string Label { get; set; }
        public int Length { get; set; }
        public int ControlType { get; set; }
        public int Decimals { get; set; }
        public string DecimalsFieldId { get; set; }

        public string AsSqlColumnStatement() =>
            $"[{Id}] {DataTypeSqlColumnStatement()}";

        private string DataTypeSqlColumnStatement()
        {
            switch (DataType)
            {
                case AfasDataType.String:
                    return $"NVARCHAR({Length})";

                case AfasDataType.Decimal:
                    return $"DECIMAL({Length + 1}, {Decimals})";

                case AfasDataType.Boolean:
                    return "BIT";

                case AfasDataType.Date:
                    return "DATETIME2(7)";

                case AfasDataType.Int:
                    return "INT";

                default:
                    throw new InvalidOperationException($"Mapping for Afas-Datatype {DataType} is not defined.");
            }
        }
    }
}