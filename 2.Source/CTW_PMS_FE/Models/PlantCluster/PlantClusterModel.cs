using System.ComponentModel.DataAnnotations;

namespace CTW_PMS_FE.Models.PlantCluster;

public class PlantClusterModel
{
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Nhà máy là bắt buộc.")]
    public int PlantId { get; set; }
    public string PlantName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Mã cụm là bắt buộc.")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tên cụm là bắt buộc.")]
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
}
