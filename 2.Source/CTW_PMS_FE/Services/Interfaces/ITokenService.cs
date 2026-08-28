namespace CTW_PMS_FE.Services.Interfaces;

public interface ITokenService
{
    Task<string?> GetTokenAsync();
    Task SetTokenAsync(string token);
    Task<string?> GetRefreshTokenAsync();
    Task SetRefreshTokenAsync(string refreshToken);
    Task<DateTime> GetTokenExpiryAsync();
    Task SetTokenExpiryAsync(DateTime expiry);
    Task RemoveAllTokensAsync();
} 