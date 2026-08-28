using CTW_PMS_FE.Models.Auth;
using CTW_PMS_FE.Models.Common;
using Refit;

namespace CTW_PMS_FE.Services.Interfaces;

[Headers("Content-Type: application/json")]
public interface IApiEndpoint
{
    [Post("/api/v1/account/changepassword")]
    Task<HttpResponseMessage> ChangePasswordAsync([Body] ChangePasswordModel model);
}

[Headers("Content-Type: application/json")]
public interface IMasterApiEndpoint
{
    [Get("/api/v1/Menu/gets")]
    Task<HttpResponseMessage> GetMenusAsync([Query] string keyword = "");
    [Get("/api/v1/Menu/get/{id}")]
    Task<HttpResponseMessage> GetMenuByIdAsync(int id);
    [Post("/api/v1/Menu/create")]
    Task<HttpResponseMessage> CreateMenuAsync(MenuModel menu);
    [Post("/api/v1/Menu/update")]
    Task<HttpResponseMessage> UpdateMenuAsync([Query] int id, MenuModel menu);
    [Post("/api/v1/Menu/delete")]
    Task<HttpResponseMessage> DeleteMenuAsync([Query] int id);
    [Post("/api/v1/MenuPermission/create")]
    Task<HttpResponseMessage> CreateMenuPermissionAsync([Body] MenuPermissionModel model);
    [Post("/api/v1/MenuPermission/update")]
    Task<HttpResponseMessage> UpdateMenuPermissionAsync([Query] int id, [Body] MenuPermissionModel model);
    [Post("/api/v1/MenuPermission/delete")]
    Task<HttpResponseMessage> DeleteMenuPermissionAsync([Query] int id);
    [Get("/api/v1/MenuPermission/getall")]
    Task<HttpResponseMessage> GetAllMenuPermissionsAsync();
    [Get("/api/v1/MenuPermission/get/{id}")]
    Task<HttpResponseMessage> GetMenuPermissionByIdAsync(int id);
    [Get("/api/v1/MenuPermission/GetMenuOfLoginUser")]
    Task<HttpResponseMessage> GetMenuOfLoginUserAsync();
    [Get("/api/v1/MenuPermission/GetMenuByRole/{roleName}")]
    Task<HttpResponseMessage> GetMenuPermissionByRoleAsync(string roleName);
    [Get("/api/v1/MenuPermission/GetUserMenuPermissions")]
    Task<HttpResponseMessage> GetUserMenuPermissionsAsync();
    [Get("/api/v1/Account/GetRoles")]
    Task<HttpResponseMessage> GetRolesAsync();
}
