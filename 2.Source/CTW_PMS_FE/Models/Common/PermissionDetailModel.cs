namespace CTW_PMS_FE.Models.Common;

public class PermissionDetailModel
{
    public int Id { get; set; }
    public int InventoryPermissionId { get; set; }
    public int InventoryId { get; set; }
    public string? InventoryName { get; set; }
    public bool CanRead { get; set; }
    public bool CanWrite { get; set; }
    public bool NoAccess { get; set; }

}
