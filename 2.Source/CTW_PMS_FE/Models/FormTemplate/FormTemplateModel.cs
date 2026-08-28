namespace CTW_PMS_FE.Models.FormTemplate;

public class FormTemplateModel
{
    public int Id { get; set; }
    public int PlantId { get; set; }
    public string PlantName { get; set; } = string.Empty;
    public string Code { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int DisplayOrder { get; set; }
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Cụm xử lý áp dụng biểu mẫu này. Null = áp dụng tất cả cụm của nhà máy.
    /// </summary>
    public int? PlantClusterId { get; set; }

    // Denormalized for form page only.
    public List<FormFieldModel> FormFields { get; set; } = new();
}