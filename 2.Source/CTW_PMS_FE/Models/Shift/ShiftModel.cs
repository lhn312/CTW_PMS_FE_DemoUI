using System.ComponentModel.DataAnnotations;

namespace CTW_PMS_FE.Models.Shift;

public class ShiftModel
{
    public int Id { get; set; }

    public int PlantId { get; set; }
    public string PlantName { get; set; } = string.Empty;

    public string Code { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
}
