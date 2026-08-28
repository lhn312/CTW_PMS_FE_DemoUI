using CTW_PMS_FE.Models;
using CTW_PMS_FE.Models.Common;
using CTW_PMS_FE.Models.Plant;
using CTW_PMS_FE.Services.Interfaces;

namespace CTW_PMS_FE.Services.Mock;

public class PlantMockService : IPlantService
{
    private readonly List<PlantModel> _seed;

    public PlantMockService()
    {
        _seed = BuildSeedData();
    }

    public Task<PagedResult<PlantModel>> GetAllAsync(
        string? keyword = null,
        int? statusId = -1,
        int pageIndex = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        pageIndex = pageIndex < 1 ? 1 : pageIndex;
        pageSize = pageSize < 1 ? 10 : pageSize;

        var isActive = statusId switch
        {
            1 => true,
            0 => false,
            _ => (bool?)null
        };

        var filtered = ApplyFilters(_seed, keyword, isActive)
            .OrderBy(x => x.Code, StringComparer.OrdinalIgnoreCase)
            .ThenBy(x => x.Id)
            .ToList();

        var totalCount = filtered.Count;
        var items = filtered
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .Select(Clone)
            .ToList();

        return Task.FromResult(new PagedResult<PlantModel>
        {
            Items = items,
            TotalCount = totalCount,
            PageIndex = pageIndex,
            PageSize = pageSize
        });
    }

    public Task<IReadOnlyList<PlantModel>> GetPlantsAsync(
        string? search = null,
        bool? isActive = null,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<PlantModel> result = ApplyFilters(_seed, search, isActive)
            .OrderBy(x => x.Code, StringComparer.OrdinalIgnoreCase)
            .ThenBy(x => x.Id)
            .Select(Clone)
            .ToList();
        return Task.FromResult(result);
    }

    public Task<PlantModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var item = _seed.FirstOrDefault(x => x.Id == id);
        return Task.FromResult(item is null ? null : Clone(item));
    }

    public Task<(bool Success, string Message)> CreateAsync(
        PlantModel model, CancellationToken cancellationToken = default)
    {
        var item = Clone(model);
        item.Id = _seed.Count == 0 ? 1 : _seed.Max(x => x.Id) + 1;
        Normalize(item);
        _seed.Add(item);
        return Task.FromResult((true, "Thêm nhà máy thành công."));
    }

    public Task<(bool Success, string Message)> UpdateAsync(
        PlantModel model, CancellationToken cancellationToken = default)
    {
        var current = _seed.FirstOrDefault(x => x.Id == model.Id);
        if (current is null)
        {
            return Task.FromResult((false, "Không tìm thấy nhà máy."));
        }

        current.Code = model.Code;
        current.Name = model.Name;
        current.Address = model.Address;
        current.IsActive = model.IsActive;
        Normalize(current);
        return Task.FromResult((true, "Cập nhật nhà máy thành công."));
    }

    public Task<ApiResult<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var item = _seed.FirstOrDefault(x => x.Id == id);
        if (item is null)
        {
            return Task.FromResult(new ApiResult<bool>(false, false, "Không tìm thấy nhà máy."));
        }

        _seed.Remove(item);
        return Task.FromResult(new ApiResult<bool>(true, true, "Xóa nhà máy thành công."));
    }

    private static IEnumerable<PlantModel> ApplyFilters(
        IEnumerable<PlantModel> source,
        string? keyword,
        bool? isActive)
    {
        var query = source;

        if (isActive.HasValue)
        {
            query = query.Where(x => x.IsActive == isActive.Value);
        }

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var term = keyword.Trim();
            query = query.Where(x =>
                x.Code.Contains(term, StringComparison.OrdinalIgnoreCase)
                || x.Name.Contains(term, StringComparison.CurrentCultureIgnoreCase)
                || (x.Address != null && x.Address.Contains(term, StringComparison.CurrentCultureIgnoreCase)));
        }

        return query;
    }

    private static void Normalize(PlantModel model)
    {
        model.Code = model.Code.Trim().ToUpperInvariant();
        model.Name = model.Name.Trim();
        model.Address = model.Address?.Trim();
    }

    private static PlantModel Clone(PlantModel x) => new()
    {
        Id = x.Id,
        Code = x.Code,
        Name = x.Name,
        Address = x.Address,
        IsActive = x.IsActive
    };

    private static List<PlantModel> BuildSeedData()
    {
        var id = 1;
        return
        [
            new() { Id = id++, Code = "CTW01", Name = "Nhà máy nước Cần Thơ 1", Address = "Đường 30/4, Q. Ninh Kiều, TP. Cần Thơ", IsActive = true },
            new() { Id = id++, Code = "CTW02", Name = "Nhà máy nước Hưng Phú", Address = "Hưng Phú, TP. Cần Thơ", IsActive = true },
            new() { Id = id++, Code = "CTW03", Name = "Nhà máy nước Bông Vang", Address = "Bông Vang, TP. Cần Thơ", IsActive = true }
        ];
    }
}
