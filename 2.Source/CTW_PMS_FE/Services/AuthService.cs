using CTW_PMS_FE.Helper;
using CTW_PMS_FE.Models;
using CTW_PMS_FE.Models.Auth;
using CTW_PMS_FE.Services.Interfaces;
using Microsoft.AspNetCore.Components.Authorization;

namespace CTW_PMS_FE.Services;

public class AuthService(
    IPublicEndpoint apiEndpoint,
    ILogger<AuthService> logger, AuthenticationStateProvider authStateProvider) : IAuthService
{

    public async Task<LoginResult> LoginAsync(LoginModel model)
    {
        try
        {
            logger.LogInformation("Attempting login for user: {Username}", model.Username);
            
            var response = await apiEndpoint.LoginAsync(model);
            logger.LogInformation("Login response status code: {StatusCode}", response.StatusCode);
            
            var result = response.ContentAsType<ApiResult<LoginResponse>>();
            logger.LogInformation("Login response data: {@Result}", result);

            if (response.IsSuccessStatusCode)
            {
                if(result?.Data == null)
                {
                    logger.LogWarning("Login response data is null");
                    return new LoginResult { Success = false, Message = Resources.Auth.WrongCredential };
                }

                if (string.IsNullOrEmpty(result.Data.AccessToken) || string.IsNullOrEmpty(result.Data.RefreshToken))
                {
                    logger.LogWarning("Access token or refresh token is null or empty");
                    return new LoginResult { Success = false, Message = Resources.Auth.WrongCredential };
                }

                await ((CustomAuthStateProvider)authStateProvider).MarkUserAsAuthenticated(result.Data);

                return new LoginResult { Success = true };
            }

            logger.LogWarning("Login failed with status code: {StatusCode}", response.StatusCode);
            return new LoginResult { Success = false, Message = Resources.Auth.LoginFail };
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error during login for user: {Username}", model.Username);
            return new LoginResult { Success = false, Message = $"An error occurred during login: {ex.Message}" };
        }
    }

    public async Task LogoutAsync()
    {
        try
        {
            await ((CustomAuthStateProvider)authStateProvider).MarkUserAsLoggedOut();
            logger.LogInformation("Logout successful");
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error during logout");
            throw;
        }
    }
}