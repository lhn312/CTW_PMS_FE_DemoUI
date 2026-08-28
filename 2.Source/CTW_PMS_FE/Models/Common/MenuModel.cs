namespace CTW_PMS_FE.Models.Common;

public class MenuModel
{
    public int Id { get; set; }
    public int? ParentId { get; set; }

    public string Name { get; set; } = string.Empty;
    public string Text { get; set; } = string.Empty;
    public string? Url { get; set; }
    public string Icon { get; set; } = string.Empty;
    public bool isActive { get; set; }
    public int Index { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public string Audience { get; set; } = string.Empty;
}