using CTW_PMS_FE.Enums;

namespace CTW_PMS_FE.Models.OperationLog;

/// <summary>
/// Sự kiện lịch sử thống nhất cho cả giá trị nhật ký và trạng thái ca.
/// <para>
/// ValueChanged: <see cref="FieldId"/>, <see cref="RecordTime"/>,
/// <see cref="OldValue"/>, <see cref="NewValue"/>, <see cref="Reason"/>.
/// </para>
/// <para>
/// StatusChanged: <see cref="NewStatus"/>, <see cref="Reason"/>.
/// </para>
/// </summary>
public class OperationLogHistoryEvent
{
    public DateTime At { get; set; }
    public string Actor { get; set; } = string.Empty;
    public OperationLogHistoryEventType EventType { get; set; } = OperationLogHistoryEventType.Create;

    /// <summary>Ca tương ứng (dùng cho lịch sử cả ngày).</summary>
    public int? ShiftId { get; set; }
    public string? ShiftCode { get; set; }
    public string? ShiftName { get; set; }

    /// <summary>Nguồn thao tác trên giá trị (Manual/Scada). Null khi là sự kiện trạng thái.</summary>
    public ValueSource? ValueSource { get; set; }

    // Value history fields (nullable).
    public int? FieldId { get; set; }
    public string? FieldName { get; set; }
    public DateTime? RecordTime { get; set; }
    public string? OldValue { get; set; }
    public string? NewValue { get; set; }
    public string? Reason { get; set; }

    // Status history fields (nullable).
    public OperationLogShiftStatus? NewStatus { get; set; }

    public bool IsStatusEvent => EventType is OperationLogHistoryEventType.Close
        or OperationLogHistoryEventType.Reopen
        or OperationLogHistoryEventType.Cancel;
}