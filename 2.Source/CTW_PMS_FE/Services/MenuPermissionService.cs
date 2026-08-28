using CTW_PMS_FE.Helper;
using CTW_PMS_FE.Models;
using CTW_PMS_FE.Models.Common;
using CTW_PMS_FE.Services.Interfaces;
using Newtonsoft.Json;

namespace CTW_PMS_FE.Services;

public class MenuPermissionService : IMenuPermissionService
{
    private IMasterApiEndpoint Api;
    public MenuPermissionService(IMasterApiEndpoint apiEndpoint) 
    {
        Api = apiEndpoint;
    }

    public async Task<List<MenuPermissionModel>> GetAllAsync()
    {
        var response = await Api.GetAllMenuPermissionsAsync();
        var result = response.ContentAsType<ApiResult<List<MenuPermissionModel>>>();
        return result?.Data ?? new List<MenuPermissionModel>();
    }

    public async Task<MenuPermissionModel?> GetByIdAsync(int id)
    {
        var response = await Api.GetMenuPermissionByIdAsync(id);
        var result = response.ContentAsType<ApiResult<MenuPermissionModel>>();
        return result?.Data;
    }

    public async Task<MenuPermissionModel> GetByRoleAsync(string roleName)
    {
        var response = await Api.GetMenuPermissionByRoleAsync(roleName);
        var result = response.ContentAsType<ApiResult<MenuPermissionModel>>();
        return result?.Data ?? new MenuPermissionModel();
    }

    public async Task<MenuPermissionModel> GetMenuOfLoginUserAsync()
    {
        var response = await Api.GetMenuOfLoginUserAsync();
        var result = response.ContentAsType<ApiResult<MenuPermissionModel>>();
        return result?.Data ?? new MenuPermissionModel();
    }

    public async Task<List<MenuPermissionDetailModel>> GetUserMenuPermissionsAsync()
    {
        var response = await Api.GetUserMenuPermissionsAsync();
        var result = response.ContentAsType<ApiResult<List<MenuPermissionDetailModel>>>();
        return result?.Data ?? new List<MenuPermissionDetailModel>();
    }

    public async Task<List<RoleModel>> GetAllRoleAsync()
    {
        var response = await Api.GetRolesAsync();
        var result = response.ContentAsType<ApiResult<List<RoleModel>>>();
        return result?.Data ?? new List<RoleModel>();
    }

    public async Task<ApiResult<MenuPermissionModel>> CreateAsync(MenuPermissionModel model)
    {
        var response = await Api.CreateMenuPermissionAsync(model);
        var result = response.ContentAsType<ApiResult<MenuPermissionModel>>();
        return result;
    }

    public async Task<ApiResult<MenuPermissionModel>> UpdateAsync(int id, MenuPermissionModel model)
    {
        var response = await Api.UpdateMenuPermissionAsync(id, model);
        var result = response.ContentAsType<ApiResult<MenuPermissionModel>>();
        return result;
    }

    public async Task<ApiResult<bool>> DeleteAsync(int id)
    {
        var response = await Api.DeleteMenuPermissionAsync(id);
        var result = response.ContentAsType<ApiResult<bool>>();
        return result;
    }
}
