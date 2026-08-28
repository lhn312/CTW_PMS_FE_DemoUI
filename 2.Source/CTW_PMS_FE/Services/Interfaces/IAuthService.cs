using CTW_PMS_FE.Models.Auth;

namespace CTW_PMS_FE.Services.Interfaces;

public interface IAuthService
{
    Task<LoginResult> LoginAsync(LoginModel model);
    Task LogoutAsync();
} 