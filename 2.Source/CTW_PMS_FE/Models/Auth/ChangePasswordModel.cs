using System.ComponentModel.DataAnnotations;

namespace CTW_PMS_FE.Models.Auth;

public class ChangePasswordModel
{
    [Required(ErrorMessage = "Mật khẩu hiện tại không được rỗng.")]
    public string OldPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Mật khẩu mới không được rỗng.")]
    public string NewPassword { get; set; } = string.Empty;

    [Compare("NewPassword", ErrorMessage = "Xác nhận mật khẩu không khớp.")]
    public string ConfirmPassword { get; set; } = string.Empty;
} 