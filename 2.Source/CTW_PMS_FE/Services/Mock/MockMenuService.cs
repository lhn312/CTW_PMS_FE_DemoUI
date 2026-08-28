using CTW_PMS_FE.Models;
using CTW_PMS_FE.Models.Common;
using CTW_PMS_FE.Services.Interfaces;

namespace CTW_PMS_FE.Services.Mock;

public class MockMenuService : IMenuService
{
    private static readonly List<MenuModel> _menus = new()
    {
        new() { Id = 1, Name = "Tổng quan", Text = "Tổng quan", Icon = "ri-dashboard-line", Url = "/", isActive = true, Index = 1 },

        new() { Id = 10, Name = "Quản lý nhân sự", Text = "Quản lý nhân sự", Icon = "ri-group-line", Url = "", isActive = true, Index = 2 },
        new() { Id = 11, ParentId = 10, Name = "Danh sách nhân viên", Text = "Danh mục nhân viên", Url = "/employees", isActive = true, Index = 1 },
        new() { Id = 12, ParentId = 10, Name = "Quản lý ca trực", Text = "Danh mục ca trực", Url = "/shifts", isActive = true, Index = 2 },
        new() { Id = 13, ParentId = 10, Name = "Quản lý kíp trực", Text = "Danh mục kíp trực", Url = "/teams", isActive = true, Index = 3 },
        new() { Id = 14, ParentId = 10, Name = "Phân công trực ca", Text = "Phân công trực ca", Url = "/shift-assignments", isActive = true, Index = 4 },

        new() { Id = 20, Name = "Quản lý nhà máy", Text = "Quản lý nhà máy", Icon = "ri-building-line", Url = "", isActive = true, Index = 3 },
        new() { Id = 21, ParentId = 20, Name = "Danh sách nhà máy", Text = "Danh mục nhà máy", Url = "/plants", isActive = true, Index = 1 },
        new() { Id = 22, ParentId = 20, Name = "Quản lý cụm", Text = "Danh mục cụm", Url = "/plant-clusters", isActive = true, Index = 2 },


        new() { Id = 40, Name = "Cấu hình biểu mẫu", Text = "Cấu hình biểu mẫu", Icon = "ri-file-settings-line", Url = "", isActive = true, Index = 5 },
        new() { Id = 41, ParentId = 40, Name = "Danh mục SCADA Tag", Text = "Danh mục SCADA Tag", Url = "/scada-tags", isActive = true, Index = 1 },
        new() { Id = 42, ParentId = 40, Name = "Danh mục Nhóm chỉ số", Text = "Danh mục Nhóm chỉ số", Url = "/field-groups", isActive = true, Index = 2 },
        new() { Id = 43, ParentId = 40, Name = "Danh mục Chỉ số", Text = "Danh mục chỉ số", Url = "/fields", isActive = true, Index = 3 },
        new() { Id = 44, ParentId = 40, Name = "Danh sách biểu mẫu", Text = "Danh mục biểu mẫu", Url = "/forms", isActive = true, Index = 4 },

        new() { Id = 60, Name = "Cấu hình Jartest", Text = "Cấu hình Jartest", Icon = "ri-flask-line", Url = "", isActive = true, Index = 7 },
        new() { Id = 61, ParentId = 60, Name = "Cấu hình biểu mẫu Jartest", Text = "Biểu mẫu Jartest", Url = "/jartest-templates", isActive = true, Index = 1 },
        new() { Id = 62, ParentId = 60, Name = "Phiếu Jartest", Text = "Phiếu Jartest", Url = "/jartests", isActive = true, Index = 2 },

        new() { Id = 50, Name = "Ghi nhật ký vận hành", Text = "Ghi nhật ký vận hành", Icon = "ri-book-2-line", Url = null, isActive = true, Index = 6 }
    };

    public Task<List<MenuModel>> GetAllAsync(string? search = null)
    {
        var result = string.IsNullOrWhiteSpace(search)
            ? _menus
            : _menus.Where(m => m.Name.Contains(search, StringComparison.OrdinalIgnoreCase) ||
                                 m.Text.Contains(search, StringComparison.OrdinalIgnoreCase)).ToList();
        return Task.FromResult(result);
    }

    public Task<MenuModel?> GetByIdAsync(int id) =>
        Task.FromResult(_menus.FirstOrDefault(m => m.Id == id));

    public Task<ApiResult<MenuModel>> CreateAsync(MenuModel menu) =>
        Task.FromResult(new ApiResult<MenuModel>(false, "MockMenuService không hỗ trợ tạo mới."));

    public Task<ApiResult<MenuModel>> UpdateAsync(int id, MenuModel menu) =>
        Task.FromResult(new ApiResult<MenuModel>(false, "MockMenuService không hỗ trợ cập nhật."));

    public Task<ApiResult<bool>> DeleteAsync(int id) =>
        Task.FromResult(new ApiResult<bool>(false, "MockMenuService không hỗ trợ xóa."));
}
