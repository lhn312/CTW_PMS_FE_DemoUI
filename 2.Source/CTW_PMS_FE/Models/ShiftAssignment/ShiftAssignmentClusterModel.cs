namespace CTW_PMS_FE.Models.ShiftAssignment;

public class ShiftAssignmentClusterModel
{
    public int ClusterId { get; set; }
    public string ClusterName { get; set; } = string.Empty;
    public int? TeamId { get; set; }
    public string? TeamName { get; set; }
    public string? LeaderUserId { get; set; }
    public string? LeaderName { get; set; }
    public string? Note { get; set; }
    public List<ShiftAssignmentMemberModel> Members { get; set; } = [];
}
