using CTW_PMS_FE.Models;
using CTW_PMS_FE.Models.Common;
using CTW_PMS_FE.Services.Interfaces;

namespace CTW_PMS_FE.Services.Mock;

public class MockMenuPermissionService : IMenuPermissionService
{
    // Cấp toàn quyền cho tất cả menu trong mock
    private static readonly List<MenuPermissionDetailModel> _userPermissions = new()
    {
        new() { Id = 1, MenuPermissionId = 1, MenuId = 1, Permissions = (int)MenuPermissionType.All },
        new() { Id = 2, MenuPermissionId = 1, MenuId = 10, Permissions = (int)MenuPermissionType.All },
        new() { Id = 3, MenuPermissionId = 1, MenuId = 11, Permissions = (int)MenuPermissionType.All },
        new() { Id = 4, MenuPermissionId = 1, MenuId = 12, Permissions = (int)MenuPermissionType.All },
        new() { Id = 5, MenuPermissionId = 1, MenuId = 13, Permissions = (int)MenuPermissionType.All },
        new() { Id = 6, MenuPermissionId = 1, MenuId = 20, Permissions = (int)MenuPermissionType.All },
        new() { Id = 7, MenuPermissionId = 1, MenuId = 21, Permissions = (int)MenuPermissionType.All },
        new() { Id = 8, MenuPermissionId = 1, MenuId = 22, Permissions = (int)MenuPermissionType.All },
        new() { Id = 9, MenuPermissionId = 1, MenuId = 14, Permissions = (int)MenuPermissionType.All },
        new() { Id = 10, MenuPermissionId = 1, MenuId = 40, Permissions = (int)MenuPermissionType.All },
        new() { Id = 11, MenuPermissionId = 1, MenuId = 41, Permissions = (int)MenuPermissionType.All },
        new() { Id = 12, MenuPermissionId = 1, MenuId = 42, Permissions = (int)MenuPermissionType.All },
        new() { Id = 13, MenuPermissionId = 1, MenuId = 43, Permissions = (int)MenuPermissionType.All },
        new() { Id = 14, MenuPermissionId = 1, MenuId = 44, Permissions = (int)MenuPermissionType.All },
        new() { Id = 15, MenuPermissionId = 1, MenuId = 50, Permissions = (int)MenuPermissionType.All },
        new() { Id = 16, MenuPermissionId = 1, MenuId = 60, Permissions = (int)MenuPermissionType.All },
        new() { Id = 17, MenuPermissionId = 1, MenuId = 61, Permissions = (int)MenuPermissionType.All },
        new() { Id = 18, MenuPermissionId = 1, MenuId = 62, Permissions = (int)MenuPermissionType.All }
    };

    public Task<List<MenuPermissionDetailModel>> GetUserMenuPermissionsAsync() =>
        Task.FromResult(_userPermissions);

    public Task<List<MenuPermissionModel>> GetAllAsync() =>
        Task.FromResult(new List<MenuPermissionModel>());

    public Task<MenuPermissionModel?> GetByIdAsync(int id) =>
        Task.FromResult<MenuPermissionModel?>(null);

    public Task<MenuPermissionModel> GetByRoleAsync(string roleName) =>
        Task.FromResult(new MenuPermissionModel());

    public Task<MenuPermissionModel> GetMenuOfLoginUserAsync() =>
        Task.FromResult(new MenuPermissionModel());

    public Task<List<RoleModel>> GetAllRoleAsync() =>
        Task.FromResult(new List<RoleModel>());

    public Task<ApiResult<MenuPermissionModel>> CreateAsync(MenuPermissionModel model) =>
        Task.FromResult(new ApiResult<MenuPermissionModel>(false, "MockMenuPermissionService không hỗ trợ tạo mới."));

    public Task<ApiResult<MenuPermissionModel>> UpdateAsync(int id, MenuPermissionModel model) =>
        Task.FromResult(new ApiResult<MenuPermissionModel>(false, "MockMenuPermissionService không hỗ trợ cập nhật."));

    public Task<ApiResult<bool>> DeleteAsync(int id) =>
        Task.FromResult(new ApiResult<bool>(false, "MockMenuPermissionService không hỗ trợ xóa."));
}
