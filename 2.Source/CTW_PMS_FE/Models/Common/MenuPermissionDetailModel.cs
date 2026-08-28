namespace CTW_PMS_FE.Models.Common;

public enum MenuPermissionType
{
    None = 0,
    View = 1,
    Create = 2,
    Update = 4,
    Delete = 8,
    All = View | Create | Update | Delete
}

public class MenuPermissionDetailModel
{
    public int Id { get; set; }
    public int MenuPermissionId { get; set; }
    public int MenuId { get; set; }
    public int Permissions { get; set; }
    //public MenuPermissionType Permissions { get; set; } = MenuPermissionType.None;
}