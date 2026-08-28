using CTW_PMS_FE.Enums;

namespace CTW_PMS_FE.Models.Field;

// Hàng preview sau khi đọc Excel + validate. UI-agnostic, service tự build.
public class FieldImportRow
{
    public int RowNumber { get; set; }                  // số dòng trong file (header = 1)

    // Raw từ Excel (chưa validate)
    public string? Code { get; set; }
    public string? Name { get; set; }
    public string? FieldGroupCodeOrName { get; set; }   // resolve -> ResolvedFieldGroupId
    public string? Unit { get; set; }
    public string? DataTypeRaw { get; set; }
    public int? DecimalPlaces { get; set; }
    public string? FieldScopeRaw { get; set; }
    public string? ScadaTagKey { get; set; }
    public string? Description { get; set; }
    public bool? IsActiveRaw { get; set; }

    // Kết quả resolve — UI/service dùng để build FieldModel
    public int? ResolvedFieldGroupId { get; set; }
    public int? ResolvedScadaTagId { get; set; }
    public FieldDataType? ResolvedDataType { get; set; }
    public FieldScope? ResolvedFieldScope { get; set; }

    public List<string> Errors { get; set; } = new();
    public bool IsValid => Errors.Count == 0;
}