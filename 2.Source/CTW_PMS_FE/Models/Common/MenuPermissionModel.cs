namespace CTW_PMS_FE.Models.Common;

public class MenuPermissionModel
{
    public int Id { get; set; }
    public Guid? RoleId { get; set; }
    public string RoleName { get; set; } = string.Empty;
    public List<MenuPermissionDetailModel> MenuPermissionDetails { get; set; } = new List<MenuPermissionDetailModel>();
}