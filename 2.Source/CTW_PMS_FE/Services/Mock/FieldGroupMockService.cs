using CTW_PMS_FE.Models;
using CTW_PMS_FE.Models.Common;
using CTW_PMS_FE.Models.FieldGroup;
using CTW_PMS_FE.Services.Interfaces;

namespace CTW_PMS_FE.Services.Mock;

public class FieldGroupMockService : IFieldGroupService
{
    private readonly List<FieldGroupModel> _seed;
    public FieldGroupMockService()
    {
        _seed = BuildSeedData();
    }

    public Task<PagedResult<FieldGroupModel>> GetAllAsync(
        string? keyword = null,
        bool? isActive = null,
        int pageNumber = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var filtered = ApplyFilters(_seed, keyword, isActive)
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.Code, StringComparer.OrdinalIgnoreCase)
            .ThenBy(x => x.Id)
            .ToList();

        var totalCount = filtered.Count;
        var items = filtered
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(Clone)
            .ToList();

        return Task.FromResult(new PagedResult<FieldGroupModel>
        {
            Items = items,
            TotalCount = totalCount,
            PageIndex = pageNumber,
            PageSize = pageSize
        });
    }

    public Task<IReadOnlyList<FieldGroupModel>> GetFieldGroupsAsync(
        string? search = null,
        bool? isActive = null,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<FieldGroupModel> result = ApplyFilters(_seed, search, isActive)
            .OrderBy(x => x.DisplayOrder)
            .ThenBy(x => x.Code, StringComparer.OrdinalIgnoreCase)
            .ThenBy(x => x.Id)
            .Select(Clone)
            .ToList();
        return Task.FromResult(result);
    }

    public Task<FieldGroupModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var item = _seed.FirstOrDefault(x => x.Id == id);
        return Task.FromResult(item is null ? null : Clone(item));
    }

    public Task<(bool Success, string Message)> CreateAsync(
        FieldGroupModel model, CancellationToken cancellationToken = default)
    {
        var item = Clone(model);
        item.Id = _seed.Count == 0 ? 1 : _seed.Max(x => x.Id) + 1;
        Normalize(item);
        _seed.Add(item);
        return Task.FromResult((true, "Thêm nhóm chỉ số thành công."));
    }

    public Task<(bool Success, string Message)> UpdateAsync(
        FieldGroupModel model, CancellationToken cancellationToken = default)
    {
        var current = _seed.FirstOrDefault(x => x.Id == model.Id);
        if (current is null) return Task.FromResult((false, "Không tìm thấy nhóm chỉ số."));
        current.Code = model.Code;
        current.Name = model.Name;
        current.Description = model.Description;
        current.DisplayOrder = model.DisplayOrder;
        current.IsActive = model.IsActive;
        Normalize(current);
        return Task.FromResult((true, "Cập nhật nhóm chỉ số thành công."));
    }

    public Task<ApiResult<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var item = _seed.FirstOrDefault(x => x.Id == id);
        if (item is null) return Task.FromResult(new ApiResult<bool>(false, false, "Không tìm thấy nhóm chỉ số."));
        _seed.Remove(item);
        return Task.FromResult(new ApiResult<bool>(true, true, "Xóa nhóm chỉ số thành công."));
    }

    private static IEnumerable<FieldGroupModel> ApplyFilters(
        IEnumerable<FieldGroupModel> source,
        string? search,
        bool? isActive)
    {
        IEnumerable<FieldGroupModel> query = source;
        if (isActive.HasValue) query = query.Where(x => x.IsActive == isActive.Value);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim();
            query = query.Where(x => x.Code.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                                  || x.Name.Contains(keyword, StringComparison.CurrentCultureIgnoreCase));
        }

        return query;
    }

    private static void Normalize(FieldGroupModel model)
    {
        model.Code = model.Code.Trim().ToUpperInvariant();
        model.Name = model.Name.Trim();
        model.Description = model.Description?.Trim();
    }

    private static FieldGroupModel Clone(FieldGroupModel x) => new()
    {
        Id = x.Id,
        Code = x.Code,
        Name = x.Name,
        Description = x.Description,
        DisplayOrder = x.DisplayOrder,
        IsActive = x.IsActive
    };

    private List<FieldGroupModel> BuildSeedData()
    {
        var id = 1;
        return new List<FieldGroupModel>
        {
            new() { Id = id++, Code = "WATER_RAW",   Name = "Nước thô",         Description = "Chỉ số về nước thô đầu vào",     DisplayOrder = 1, IsActive = true },
            new() { Id = id++, Code = "WATER_TREATED", Name = "Nước sạch",       Description = "Chỉ số về nước sạch đầu ra",     DisplayOrder = 2, IsActive = true },
            new() { Id = id++, Code = "QUALITY",    Name = "Chất lượng nước",  Description = "Chỉ số chất lượng nước",         DisplayOrder = 3, IsActive = true },
            new() { Id = id++, Code = "CHEMICAL",   Name = "Hóa chất",         Description = "Liều lượng và lượng hóa chất",   DisplayOrder = 4, IsActive = true },
            new() { Id = id++, Code = "ELECTRIC",   Name = "Điện năng",        Description = "Tiêu hao điện năng",             DisplayOrder = 5, IsActive = true },
            new() { Id = id++, Code = "PUMP",       Name = "Thiết bị bơm",     Description = "Thông số vận hành thiết bị bơm", DisplayOrder = 6, IsActive = true },
            new() { Id = id++, Code = "FILTER",     Name = "Bể lọc",           Description = "Chỉ số vận hành bể lọc",         DisplayOrder = 7, IsActive = true },
            new() { Id = id++, Code = "HANDOVER",   Name = "Bàn giao ca",      Description = "Thông tin bàn giao giữa các ca", DisplayOrder = 8, IsActive = true },
        };
    }
}
