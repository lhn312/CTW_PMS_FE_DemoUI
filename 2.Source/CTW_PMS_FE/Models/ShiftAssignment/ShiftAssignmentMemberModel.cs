namespace CTW_PMS_FE.Models.ShiftAssignment;

public class ShiftAssignmentMemberModel
{
    public string UserId { get; set; } = string.Empty;
    public string EmployeeCode { get; set; } = string.Empty;
    public string FullName { get; set; } = string.Empty;
    public string DepartmentName { get; set; } = string.Empty;
    public string? Note { get; set; }
}
