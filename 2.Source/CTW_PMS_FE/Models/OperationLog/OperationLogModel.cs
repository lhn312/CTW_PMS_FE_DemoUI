namespace CTW_PMS_FE.Models.OperationLog;

/// <summary>
/// Một nhật ký vận hành = Một nhà máy + một biểu mẫu + một ngày.
/// </summary>
public class OperationLogModel
{
    public int Id { get; set; }

    public int PlantId { get; set; }
    public string? PlantName { get; set; }

    public int FormTemplateId { get; set; }
    public string? FormTemplateCode { get; set; }
    public string? FormTemplateName { get; set; }

    public DateOnly LogDate { get; set; }
    public string? GeneralNote { get; set; }

    public List<OperationLogShiftModel> Shifts { get; set; } = [];
}