using System.ComponentModel.DataAnnotations;

namespace CTW_PMS_FE.Models.Team;

public class TeamModel
{
    public int Id { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Nhà máy là bắt buộc.")]
    public int PlantId { get; set; }
    public string PlantName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Mã kíp là bắt buộc.")]
    public string Code { get; set; } = string.Empty;

    [Required(ErrorMessage = "Tên kíp là bắt buộc.")]
    public string Name { get; set; } = string.Empty;
    public string? LeaderUserId { get; set; }
    public string? Description { get; set; }
    public bool IsActive { get; set; } = true;
    public List<TeamMemberModel> Members { get; set; } = [];
}
