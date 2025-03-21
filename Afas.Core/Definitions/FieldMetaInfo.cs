using System;

namespace Afas.Core.Definitions;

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

    public string AsSqlColumnStatement() => $"[{Id}] {DataTypeSqlColumnStatement()}";

    private string DataTypeSqlColumnStatement() => DataType switch
    {
        AfasDataType.String => $"NVARCHAR({Length})",
        AfasDataType.Decimal => $"DECIMAL({Length + 1}, {Decimals})",
        AfasDataType.Boolean => "BIT",
        AfasDataType.Date => "DATETIME2(7)",
        AfasDataType.Int => "INT",
        _ => throw new InvalidOperationException($"Mapping for Afas-Datatype {DataType} is not defined.")
    };
}