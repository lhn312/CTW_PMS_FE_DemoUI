using CTW_PMS_FE.Models;
using CTW_PMS_FE.Models.Common;

namespace CTW_PMS_FE.Services.Interfaces
{
    public interface IMenuService
    {
        Task<List<MenuModel>> GetAllAsync(string? search = null);
        Task<MenuModel?> GetByIdAsync(int id);
        Task<ApiResult<MenuModel>> CreateAsync(MenuModel Menu);
        Task<ApiResult<MenuModel>> UpdateAsync(int id, MenuModel Menu);
        Task<ApiResult<bool>> DeleteAsync(int id);
    }
}
