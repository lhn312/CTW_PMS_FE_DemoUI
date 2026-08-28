using System.ComponentModel.DataAnnotations;

namespace CTW_PMS_FE.Models.Auth;

public class LoginModel
{
    [Required(ErrorMessage = "Tên đăng nhập không được rỗng.")]
    public string Username { get; set; } = string.Empty;

    [Required(ErrorMessage = "Mật khẩu không được rỗng.")]
    public string Password { get; set; } = string.Empty;

    public bool RememberMe { get; set; }
}
