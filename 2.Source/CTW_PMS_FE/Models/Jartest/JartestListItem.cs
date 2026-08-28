using CTW_PMS_FE.Enums;

namespace CTW_PMS_FE.Models.Jartest;

public class JartestListItem
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public DateOnly LogDate { get; set; }
    public int ShiftId { get; set; }
    public string ShiftName { get; set; } = string.Empty;
    public DateTime RecordTime { get; set; }
    public string JartestTemplateName { get; set; } = string.Empty;
    public string? ClusterName { get; set; }
    public string PerformedByName { get; set; } = string.Empty;
    public JartestStatus Status { get; set; }
    public JartestSyncStatus SyncStatus { get; set; }
}