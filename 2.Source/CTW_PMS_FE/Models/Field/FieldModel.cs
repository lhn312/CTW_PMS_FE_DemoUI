using CTW_PMS_FE.Enums;

namespace CTW_PMS_FE.Models.Field;

public class FieldModel
{
    public int Id { get; set; }
    public int? FieldGroupId { get; set; }
    public string FieldGroupName { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Unit { get; set; }
    public string? Description { get; set; }
    public FieldDataType DataType { get; set; } = FieldDataType.Number;
    public int DecimalPlaces { get; set; }
    public FieldScope FieldScope { get; set; } = FieldScope.InShift;
    public string? ScadaTagKey { get; set; }
    public bool IsActive { get; set; } = true;
}
