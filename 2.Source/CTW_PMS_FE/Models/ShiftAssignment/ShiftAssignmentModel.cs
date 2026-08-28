namespace CTW_PMS_FE.Models.ShiftAssignment;

public class ShiftAssignmentModel
{
    public int Id { get; set; }
    public int PlantId { get; set; }
    public string PlantName { get; set; } = string.Empty;
    public DateOnly AssignmentDate { get; set; }
    public int ShiftId { get; set; }
    public string ShiftCode { get; set; } = string.Empty;
    public string ShiftName { get; set; } = string.Empty;
    public string? Note { get; set; }
    public List<ShiftAssignmentClusterModel> Clusters { get; set; } = [];
}
