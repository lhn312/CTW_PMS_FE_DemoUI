using CTW_PMS_FE.Enums;

namespace CTW_PMS_FE.Models.FormTemplate;

public class FormFieldModel
{
    public int Id { get; set; }
    public int FormTemplateId { get; set; }
    public int FieldId { get; set; }
    public int DisplayOrder { get; set; }

    // Denormalized from Field for table display only.
    public string FieldCode { get; set; } = string.Empty;
    public string FieldName { get; set; } = string.Empty;
    public string FieldGroupName { get; set; } = string.Empty;
    public string? Unit { get; set; }
    public FieldScope FieldScope { get; set; } = FieldScope.InShift;
    public bool IsScada { get; set; }
}