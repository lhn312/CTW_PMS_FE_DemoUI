using CTW_PMS_FE.Helper;
using CTW_PMS_FE.Models;
using CTW_PMS_FE.Models.Auth;
using CTW_PMS_FE.Services.Interfaces;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Authorization;
using System.Net.Http.Headers;
using System.Threading;

namespace CTW_PMS_FE.Services
{
    public class TokenInterceptor(
        CircuitServicesAccessor circuitServicesAccessor,
        IPublicEndpoint apiEndpoint,
        ILogger<TokenInterceptor> logger)
        : DelegatingHandler
    {
        private readonly SemaphoreSlim _refreshLock = new(1, 1);
        private static int _authFailureHandled;

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            try
            {
                var tokenService = circuitServicesAccessor.Services?.GetRequiredService<ITokenService>();
                if(tokenService == null)
                {
                    logger.LogError("TokenService is not available in the service provider.");
                    throw new InvalidOperationException("TokenService is not available.");
                }

                var token = await tokenService.GetTokenAsync();
                if (!string.IsNullOrEmpty(token))
                {
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                }

                var response = await base.SendAsync(request, cancellationToken);
                if (response.StatusCode == System.Net.HttpStatusCode.Unauthorized)
                {
                    // Try to refresh the token
                    if (await RefreshTokenAsync())
                    {
                        // Get the new token
                        token = await tokenService.GetTokenAsync();
                        if (!string.IsNullOrEmpty(token))
                        {
                            // Retry the original request with the new token
                            request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                            response = await base.SendAsync(request, cancellationToken);
                        }
                    }
                    else
                    {
                        await HandleAuthFailureOnceAsync(tokenService);
                    }
                }
                else
                {
                    // Có response hợp lệ khác 401 thì reset cờ để các lần hết hạn token sau vẫn xử lý bình thường.
                    Interlocked.Exchange(ref _authFailureHandled, 0);
                }

                return response;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error in TokenInterceptor SendAsync");
                throw;
            }
            
        }

        private async Task<bool> RefreshTokenAsync()
        {
            try
            {
                await _refreshLock.WaitAsync();

                var tokenService = circuitServicesAccessor.Services?.GetRequiredService<ITokenService>();
                if (tokenService == null)
                {
                    logger.LogError("TokenService is not available in the service provider.");
                    throw new InvalidOperationException("TokenService is not available.");
                }
                var refreshToken = await tokenService.GetRefreshTokenAsync();
                if (string.IsNullOrEmpty(refreshToken))
                    return false;

                var response = await apiEndpoint.RefreshTokenAsync(new RefreshTokenRequest
                {
                    RefreshToken = refreshToken
                });

                if (response.IsSuccessStatusCode)
                {
                    var result = response.ContentAsType<ApiResult<LoginResponse>>();
                    if (result?.Data != null)
                    {
                        await tokenService.SetTokenAsync(result.Data.AccessToken);
                        await tokenService.SetRefreshTokenAsync(result.Data.RefreshToken);
                        await tokenService.SetTokenExpiryAsync(DateTime.UtcNow.AddSeconds(result.Data.ExpiresIn));
                        return true;
                    }
                }

                // If refresh failed, clear tokens
                await tokenService.RemoveAllTokensAsync();
                return false;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error refreshing token");
                return false;
            }
            finally
            {
                _refreshLock.Release();
            }
        }

        private async Task HandleAuthFailureOnceAsync(ITokenService tokenService)
        {
            if (Interlocked.CompareExchange(ref _authFailureHandled, 1, 0) != 0)
            {
                return;
            }

            logger.LogWarning("Token refresh failed, user needs to login again");

            var authStateProvider = circuitServicesAccessor.Services?
                .GetRequiredService<AuthenticationStateProvider>() as CustomAuthStateProvider;
            if (authStateProvider != null)
                await authStateProvider.MarkUserAsLoggedOut();
            else
                await tokenService.RemoveAllTokensAsync();

            var navigationManager = circuitServicesAccessor.Services?
                .GetRequiredService<NavigationManager>();
            navigationManager?.NavigateTo("/login", forceLoad: true);
        }
    }
} 