using CTW_PMS_FE.Helper;
using CTW_PMS_FE.Services.Interfaces;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.AspNetCore.DataProtection;

namespace CTW_PMS_FE.Services;

public class TokenService(
    ProtectedLocalStorage _protectedLocalStorage,
    IDataProtectionProvider dataProtectionProvider,
    ILogger<TokenService> _logger) : ITokenService
{
    private readonly IDataProtector _protector = dataProtectionProvider.CreateProtector("TokenProtection");
    public async Task SetTokenAsync(string token)
    {
        try
        {
            var protectedToken = _protector.Protect(token);
            await _protectedLocalStorage.SetAsync(ConstantHelper.TokenKey, protectedToken);
            _logger.LogInformation("Access token set successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to set access token");
            throw;
        }
    }

    public async Task<string?> GetTokenAsync()
    {
        try
        {
            var result = await _protectedLocalStorage.GetAsync<string>(ConstantHelper.TokenKey);
            if (result.Success && !string.IsNullOrEmpty(result.Value))
            {
                var unprotectedToken = _protector.Unprotect(result.Value);
                var expiry = await GetTokenExpiryAsync();
                _logger.LogInformation("Token expiry: {Expiry}", expiry);

                if (expiry <= DateTime.Now)
                {
                    _logger.LogInformation("Token is expired.");
                    await RemoveAllTokensAsync();
                    return null;
                }
                return unprotectedToken;
            }
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get access token");
            return null;
        }
    }

    public async Task SetRefreshTokenAsync(string refreshToken)
    {
        try
        {
            var protectedToken = _protector.Protect(refreshToken);
            await _protectedLocalStorage.SetAsync(ConstantHelper.RefreshTokenKey, protectedToken);
            _logger.LogInformation("Refresh token set successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to set refresh token");
            throw;
        }
    }

    public async Task<string?> GetRefreshTokenAsync()
    {
        try
        {
            var result = await _protectedLocalStorage.GetAsync<string>(ConstantHelper.RefreshTokenKey);
            if (result.Success && !string.IsNullOrEmpty(result.Value))
            {
                return _protector.Unprotect(result.Value);
            }
            return null;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get refresh token");
            return null;
        }
    }

    public async Task SetTokenExpiryAsync(DateTime expiry)
    {
        try
        {
            var expiryStr = _protector.Protect(expiry.ToString("O"));
            await _protectedLocalStorage.SetAsync(ConstantHelper.TokenExpiryKey, expiryStr);
            _logger.LogInformation("Token expiry set successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to set token expiry");
            throw;
        }
    }

    public async Task<DateTime> GetTokenExpiryAsync()
    {
        try
        {
            var result = await _protectedLocalStorage.GetAsync<string>(ConstantHelper.TokenExpiryKey);
            if (result.Success && !string.IsNullOrEmpty(result.Value))
            {
                var expiry = _protector.Unprotect(result.Value);
                return DateTime.Parse(expiry);
            }
            return DateTime.MinValue;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to get token expiry");
            return DateTime.MinValue;
        }
    }

    public async Task RemoveAllTokensAsync()
    {
        try
        {
            await _protectedLocalStorage.DeleteAsync(ConstantHelper.TokenKey);
            await _protectedLocalStorage.DeleteAsync(ConstantHelper.RefreshTokenKey);
            await _protectedLocalStorage.DeleteAsync(ConstantHelper.TokenExpiryKey);
            _logger.LogInformation("All tokens removed successfully");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Failed to remove tokens");
            throw;
        }
    }
}
