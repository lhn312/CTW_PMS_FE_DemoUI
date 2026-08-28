using System.ComponentModel.DataAnnotations;

namespace CTW_PMS_FE.Models.Auth;

public class UpdatePasswordModel
{
    [Required(ErrorMessage = "Mật khẩu cũ không được rỗng.")]
    public string OldPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Mật khẩu mới không được rỗng.")]
    public string NewPassword { get; set; } = string.Empty;

    [Required(ErrorMessage = "Mật khẩu xác nhận không được rỗng.")]
    public string ConfirmNewPassword { get; set; } = string.Empty;
}
