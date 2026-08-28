using CTW_PMS_FE.Helper;
using CTW_PMS_FE.Models;
using CTW_PMS_FE.Models.Auth;
using CTW_PMS_FE.Services.Interfaces;

namespace CTW_PMS_FE.Services;

public class AccountService(IApiEndpoint apiEndpoint, ILogger<AccountService> logger) : BaseService(apiEndpoint), IAccountService
{
    public async Task<ApiResult<bool>> ChangePasswordAsync(ChangePasswordModel model)
    {
        try
        {
            var response = await apiEndpoint.ChangePasswordAsync(model);
            logger.LogInformation("Change password response status code: {StatusCode}", response.StatusCode);
            var result = response.ContentAsType<ApiResult<bool>>();

            if (result == null)
            {
                logger.LogError("API response is null or cannot be parsed for ChangePasswordAsync");
                return new ApiResult<bool>(false, false, "Không nhận được phản hồi từ máy chủ. Vui lòng thử lại sau.");
            }

            if (result.IsSucceeded)
            {
                return new ApiResult<bool>(true, true, !string.IsNullOrEmpty(result.Message) ? result.Message : "Đổi mật khẩu thành công.");
            }

            var errorMsg = result.Message;
            if (!string.IsNullOrEmpty(errorMsg))
            {
                    return new ApiResult<bool>(false, false, errorMsg);
            }
            else
            {
                return new ApiResult<bool>(false, false, "Có lỗi xảy ra khi đổi mật khẩu");
            }
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Error during change password");
            return new ApiResult<bool>(false, false, $"Có lỗi xảy ra khi đổi mật khẩu: {ex.Message}");
        }
    }
}
