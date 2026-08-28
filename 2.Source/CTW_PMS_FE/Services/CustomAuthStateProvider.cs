using CTW_PMS_FE.Models.Auth;
using CTW_PMS_FE.Services.Interfaces;
using Microsoft.AspNetCore.Components.Authorization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;

namespace CTW_PMS_FE.Services
{
    public class CustomAuthStateProvider(
        CircuitServicesAccessor circuitServicesAccessor,
        ILogger<CustomAuthStateProvider> logger) : AuthenticationStateProvider
    {
        public override async Task<AuthenticationState> GetAuthenticationStateAsync()
        {
            try
            {
                var tokenService = circuitServicesAccessor.Services?.GetRequiredService<ITokenService>();
                if (tokenService == null)
                {
                    logger.LogError("TokenService is not available in the service provider.");
                    throw new InvalidOperationException("TokenService is not available.");
                }
                var token = await tokenService.GetTokenAsync();

                var identity = string.IsNullOrEmpty(token) ? new ClaimsIdentity() : GetClaimsIdentity(token);
                var user = new ClaimsPrincipal(identity);
                return new AuthenticationState(user);
            }
            catch (Exception ex)
            {
                await MarkUserAsLoggedOut();
                var identity = new ClaimsIdentity();
                var user = new ClaimsPrincipal(identity);
                return new AuthenticationState(user);
            }
        }

        public async Task MarkUserAsAuthenticated(LoginResponse model)
        {
            var tokenService = circuitServicesAccessor.Services?.GetRequiredService<ITokenService>();
            if (tokenService == null)
            {
                logger.LogError("TokenService is not available in the service provider.");
                throw new InvalidOperationException("TokenService is not available.");
            }
            await Task.WhenAll(tokenService.SetTokenExpiryAsync(DateTime.Now.AddSeconds(model.ExpiresIn)),
                tokenService.SetTokenAsync(model.AccessToken),
                tokenService.SetRefreshTokenAsync(model.RefreshToken)
                );
            var identity = GetClaimsIdentity(model.AccessToken);
            var user = new ClaimsPrincipal(identity);
            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(user)));
        }

        private ClaimsIdentity GetClaimsIdentity(string token)
        {
            var handler = new JwtSecurityTokenHandler();
            var claims = ParseClaimsFromJwt(token);
            return new ClaimsIdentity(claims, "jwt", nameType: "Username", roleType:  "role");
        }

        public async Task MarkUserAsLoggedOut()
        {
            var tokenService = circuitServicesAccessor.Services?.GetRequiredService<ITokenService>();
            if (tokenService == null)
            {
                logger.LogError("TokenService is not available in the service provider.");
                throw new InvalidOperationException("TokenService is not available.");
            }
            await tokenService.RemoveAllTokensAsync();
            var identity = new ClaimsIdentity();
            var user = new ClaimsPrincipal(identity);
            NotifyAuthenticationStateChanged(Task.FromResult(new AuthenticationState(user)));
        }

        private IEnumerable<Claim> ParseClaimsFromJwt(string jwt)
        {
            var handler = new JwtSecurityTokenHandler();
            var token = handler.ReadJwtToken(jwt);
            var claims = token.Claims.ToList();

            // Add standard claims if they don't exist
            if (claims.All(c => c.Type != ClaimTypes.Name))
            {
                var nameClaim = claims.FirstOrDefault(c => c.Type == "name" || c.Type == "sub");
                if (nameClaim != null)
                {
                    claims.Add(new Claim(ClaimTypes.Name, nameClaim.Value));
                }
            }

            if (claims.All(c => c.Type != "role"))
            {
                var roleClaim = claims.FirstOrDefault(c => c.Type == "role");
                if (roleClaim != null)
                {
                    claims.Add(new Claim("role", roleClaim.Value));
                }
            }

            // Add username claim
            var usernameClaim = claims.FirstOrDefault(c => c.Type == "username");
            if (usernameClaim != null)
            {
                claims.Add(new Claim("Username", usernameClaim.Value));
            }

            // Add email claim
            var emailClaim = claims.FirstOrDefault(c => c.Type == "email");
            if (emailClaim != null)
            {
                claims.Add(new Claim(ClaimTypes.Email, emailClaim.Value));
            }

            // Add isAuthenticated claim
            claims.Add(new Claim("IsAuthenticated", "true"));

            return claims;
        }
    }
}
