using CTW_PMS_FE.Enums;

namespace CTW_PMS_FE.Models.FormTemplate;

public class SelectedFormField
{
    public int FieldId { get; set; }
    public string FieldCode { get; set; } = string.Empty;
    public string FieldName { get; set; } = string.Empty;
    public string FieldGroupName { get; set; } = string.Empty;
    public string? Unit { get; set; }
    public FieldScope FieldScope { get; set; }
    public bool IsScada { get; set; }
}
