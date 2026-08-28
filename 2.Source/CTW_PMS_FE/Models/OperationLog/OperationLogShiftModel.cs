using CTW_PMS_FE.Enums;

namespace CTW_PMS_FE.Models.OperationLog;

/// <summary>
/// Một ca thuộc <see cref="OperationLogModel"/>.
/// </summary>
public class OperationLogShiftModel
{
    public int Id { get; set; }
    public int OperationLogId { get; set; }

    public int ShiftId { get; set; }
    public string? ShiftCode { get; set; }
    public string? ShiftName { get; set; }

    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }

    public int? ShiftAssignmentId { get; set; }

    public int? LeaderId { get; set; }
    public string? LeaderName { get; set; }

    public OperationLogShiftStatus Status { get; set; } = OperationLogShiftStatus.Draft;

    public string? ShiftEvent { get; set; }
    public string? HandoverContent { get; set; }

    public int? ClosedBy { get; set; }
    public string? ClosedByName { get; set; }
    public DateTime? ClosedAt { get; set; }

    public int? ReopenedBy { get; set; }
    public string? ReopenedByName { get; set; }
    public DateTime? ReopenedAt { get; set; }
    public string? ReopenReason { get; set; }

    public List<OperationLogValueModel> Values { get; set; } = [];
}