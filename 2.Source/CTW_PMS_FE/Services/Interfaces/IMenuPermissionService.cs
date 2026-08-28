using CTW_PMS_FE.Models;
using CTW_PMS_FE.Models.Common;

namespace CTW_PMS_FE.Services.Interfaces;

public interface IMenuPermissionService
{
    Task<List<MenuPermissionModel>> GetAllAsync();
    Task<MenuPermissionModel?> GetByIdAsync(int id);
    Task<MenuPermissionModel> GetByRoleAsync(string roleName);
    Task<MenuPermissionModel> GetMenuOfLoginUserAsync();
    Task<List<MenuPermissionDetailModel>> GetUserMenuPermissionsAsync();
    Task<List<RoleModel>> GetAllRoleAsync();
    Task<ApiResult<MenuPermissionModel>> CreateAsync(MenuPermissionModel model);
    Task<ApiResult<MenuPermissionModel>> UpdateAsync(int id, MenuPermissionModel model);
    Task<ApiResult<bool>> DeleteAsync(int id);
}
