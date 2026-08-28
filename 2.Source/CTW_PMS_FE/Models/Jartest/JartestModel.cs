using CTW_PMS_FE.Enums;

namespace CTW_PMS_FE.Models.Jartest;

public class JartestModel
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;

    public int PlantId { get; set; }
    public string PlantName { get; set; } = string.Empty;

    public int JartestTemplateId { get; set; }
    public string JartestTemplateName { get; set; } = string.Empty;

    public int? ClusterId { get; set; }
    public string? ClusterName { get; set; }

    public DateOnly LogDate { get; set; }
    public int ShiftId { get; set; }
    public string ShiftName { get; set; } = string.Empty;
    public TimeOnly ShiftStartTime { get; set; }
    public TimeOnly ShiftEndTime { get; set; }

    // Mốc giờ áp dụng (on-the-hour).
    public DateTime RecordTime { get; set; }

    public int PerformedById { get; set; }
    public string PerformedByName { get; set; } = string.Empty;
    public string? GeneralNote { get; set; }

    public JartestStatus Status { get; set; } = JartestStatus.Draft;

    public JartestSyncStatus SyncStatus { get; set; } = JartestSyncStatus.NotSynced;
    public DateTime? SyncedAt { get; set; }
    public string? SyncError { get; set; }

    public DateTime CreatedAt { get; set; }
    public string? CreatedBy { get; set; }
    public DateTime UpdatedAt { get; set; }
    public string? UpdatedBy { get; set; }

    public List<JartestResultModel> Results { get; set; } = new();
    public List<JartestAttachmentModel> Attachments { get; set; } = new();
}