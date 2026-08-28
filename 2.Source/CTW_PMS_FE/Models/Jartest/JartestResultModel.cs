using CTW_PMS_FE.Enums;

namespace CTW_PMS_FE.Models.Jartest;

public class JartestResultModel
{
    public int Id { get; set; }
    public int JartestId { get; set; }

    public int FieldId { get; set; }
    public string FieldCode { get; set; } = string.Empty;
    public string FieldName { get; set; } = string.Empty;
    public string FieldGroupName { get; set; } = string.Empty;
    public FieldDataType DataType { get; set; } = FieldDataType.Number;
    public int DecimalPlaces { get; set; }
    public string? Unit { get; set; }

    public int DisplayOrder { get; set; }
    public string? Value { get; set; }
    public string? Note { get; set; }
}