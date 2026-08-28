using CTW_PMS_FE.Enums;

namespace CTW_PMS_FE.Models.OperationLog;

/// <summary>
/// Một bản ghi giá trị nhật ký tương ứng 1-1 với một bản ghi
/// <c>OperationLogValue</c> trong DB.
/// <para>
/// FieldScope = InShift: <see cref="RecordTime"/> bắt buộc, một Field có thể
/// có nhiều bản ghi trong một ca theo từng mốc giờ.
/// </para>
/// <para>
/// FieldScope = EndShift: <see cref="RecordTime"/> bắt buộc null, một Field
/// chỉ có một bản ghi trong một ca.
/// </para>
/// </summary>
public class OperationLogValueModel
{
    public int Id { get; set; }
    public int OperationLogShiftId { get; set; }

    public int FieldId { get; set; }
    public string FieldCode { get; set; } = string.Empty;
    public string FieldName { get; set; } = string.Empty;

    public int? FieldGroupId { get; set; }
    public string? FieldGroupCode { get; set; }
    public string? FieldGroupName { get; set; }

    public string? Unit { get; set; }
    public FieldDataType DataType { get; set; } = FieldDataType.Number;
    public int? DecimalPlaces { get; set; }
    public FieldScope FieldScope { get; set; } = FieldScope.InShift;

    /// <summary>
    /// InShift: bắt buộc có.
    /// EndShift: bắt buộc null.
    /// </summary>
    public DateTime? RecordTime { get; set; }

    public string? Value { get; set; }
    public ValueSource ValueSource { get; set; } = ValueSource.Manual;

    public int? JartestId { get; set; }
    public string? JartestCode { get; set; }

    public int? ScadaTagId { get; set; }
    public string? ScadaTagKey { get; set; }

    public string? OriginalScadaValue { get; set; }
    public bool IsEdited { get; set; }
    public string? EditReason { get; set; }

    /// <summary>Thời điểm backend đồng bộ giá trị SCADA.</summary>
    public DateTime? ScadaReadAt { get; set; }
    public DateTime RecordedAt { get; set; }

    public string? ScadaSyncAtText =>
        ScadaReadAt.HasValue ? ScadaReadAt.Value.ToString("HH:mm dd/MM/yyyy") : null;

    public int? CreatedBy { get; set; }
    public string? CreatedByName { get; set; }

    public int? UpdatedBy { get; set; }
    public string? UpdatedByName { get; set; }
    public DateTime? UpdatedAt { get; set; }

    public bool IsScada => !string.IsNullOrWhiteSpace(ScadaTagKey);
}