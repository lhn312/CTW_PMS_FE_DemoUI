using CTW_PMS_FE.Enums;

namespace CTW_PMS_FE.Models.JartestTemplate;

public class JartestTemplateFieldModel
{
    public int Id { get; set; }
    public int JartestTemplateId { get; set; }
    public int FieldId { get; set; }
    public int? FieldGroupId { get; set; }
    public string FieldGroupName { get; set; } = string.Empty;
    public string FieldCode { get; set; } = string.Empty;
    public string FieldName { get; set; } = string.Empty;
    public FieldDataType DataType { get; set; } = FieldDataType.Number;
    public string? Unit { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;
}
