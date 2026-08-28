namespace CTW_PMS_FE.Models.JartestTemplate;

public class JartestTemplateModel
{
    public int Id { get; set; }
    public int PlantId { get; set; }
    public string PlantName { get; set; } = string.Empty;
    public int? ClusterId { get; set; }
    public string? ClusterName { get; set; }
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;

    // Chỉ số trong ca. FieldScope của Field là InShift.
    public List<JartestTemplateFieldModel> Fields { get; set; } = new();
}