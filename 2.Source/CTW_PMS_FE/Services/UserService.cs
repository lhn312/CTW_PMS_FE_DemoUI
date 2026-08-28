using CTW_PMS_FE.Services.Interfaces;
using Microsoft.AspNetCore.Components.Authorization;
using System.Security.Claims;

namespace CTW_PMS_FE.Services
{
    public class UserService: IUserService
    {
        private readonly AuthenticationStateProvider _authStateProvider;

        public UserService(AuthenticationStateProvider authStateProvider)
        {
            _authStateProvider = authStateProvider;
        }

        public async Task<ClaimsPrincipal> GetUserAsync()
        {
            var authState = await _authStateProvider.GetAuthenticationStateAsync();
            return authState.User;
        }

        public async Task<string?> GetUserNameAsync()
        {
            var user = await GetUserAsync();
            return user.Identity?.Name;
        }

        public async Task<bool> IsInRoleAsync(string role)
        {
            var user = await GetUserAsync();
            return user.IsInRole(role);
        }

        public async Task<string?> GetClaimValueAsync(string claimType)
        {
            var user = await GetUserAsync();
            return user.FindFirst(claimType)?.Value;
        }

        public async Task<bool> IsAuthenticatedAsync()
        {
            var user = await GetUserAsync();
            return user.Identity?.IsAuthenticated == true;
        }

        public async Task<List<string>> GetUserRolesAsync()
        {
            var user = await GetUserAsync();
            return user.Claims.Where(c => c.Type == "role").Select(c => c.Value).ToList();
        }

    }
}
