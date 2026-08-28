using CTW_PMS_FE.Models.Auth;
using Refit;

namespace CTW_PMS_FE.Services.Interfaces
{
    public interface IPublicEndpoint
    {
        #region Auth
        [Post("/api/v1/account/login")]
        Task<HttpResponseMessage> LoginAsync([Body] LoginModel model);

        [Post("/api/v1/account/refreshtoken")]
        Task<HttpResponseMessage> RefreshTokenAsync([Body] RefreshTokenRequest request);
        #endregion
    }
} 