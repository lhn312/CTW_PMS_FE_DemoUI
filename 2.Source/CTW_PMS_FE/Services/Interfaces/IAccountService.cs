using CTW_PMS_FE.Models;
using CTW_PMS_FE.Models.Auth;

namespace CTW_PMS_FE.Services.Interfaces
{
    public interface IAccountService
    {
        Task<ApiResult<bool>> ChangePasswordAsync(ChangePasswordModel model);
    }
}
