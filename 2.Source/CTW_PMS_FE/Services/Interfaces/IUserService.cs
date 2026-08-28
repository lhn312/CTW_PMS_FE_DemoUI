using System.Security.Claims;

namespace CTW_PMS_FE.Services.Interfaces
{
    public interface IUserService
    {
        Task<ClaimsPrincipal> GetUserAsync();
        Task<string?> GetUserNameAsync();
        Task<bool> IsInRoleAsync(string role);
        Task<string?> GetClaimValueAsync(string claimType);
        Task<bool> IsAuthenticatedAsync();
        Task<List<string>> GetUserRolesAsync();
    }
}
