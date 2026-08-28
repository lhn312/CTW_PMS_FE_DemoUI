namespace CTW_PMS_FE.Models.JartestTemplate;

public class JartestTemplateListItem
{
    public int Id { get; set; }
    public int PlantId { get; set; }
    public string PlantName { get; set; } = string.Empty;
    public int? ClusterId { get; set; }
    public string? ClusterName { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public int FieldCount { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; }
}