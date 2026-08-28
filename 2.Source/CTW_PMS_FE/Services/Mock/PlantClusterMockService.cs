using CTW_PMS_FE.Models;
using CTW_PMS_FE.Models.Common;
using CTW_PMS_FE.Models.Plant;
using CTW_PMS_FE.Models.PlantCluster;
using CTW_PMS_FE.Services.Interfaces;

namespace CTW_PMS_FE.Services.Mock;

public class PlantClusterMockService : IPlantClusterService
{
    private readonly IReadOnlyList<PlantModel> _plants;
    private readonly List<PlantClusterModel> _seed;

    public PlantClusterMockService(IPlantService plantService)
    {
        _plants = plantService.GetPlantsAsync().GetAwaiter().GetResult();
        _seed = BuildSeedData();
    }

    public Task<PagedResult<PlantClusterModel>> GetAllAsync(
        string? keyword = null,
        int? plantId = null,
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

        var filtered = ApplyFilters(_seed, keyword, plantId, isActive)
            .OrderBy(x => x.PlantId)
            .ThenBy(x => x.Code, StringComparer.OrdinalIgnoreCase)
            .ThenBy(x => x.Id)
            .ToList();

        var totalCount = filtered.Count;
        var items = filtered
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .Select(Clone)
            .ToList();

        return Task.FromResult(new PagedResult<PlantClusterModel>
        {
            Items = items,
            TotalCount = totalCount,
            PageIndex = pageIndex,
            PageSize = pageSize
        });
    }

    public Task<IReadOnlyList<PlantClusterModel>> GetPlantClustersAsync(
        string? search = null,
        int? plantId = null,
        bool? isActive = null,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<PlantClusterModel> result = ApplyFilters(_seed, search, plantId, isActive)
            .OrderBy(x => x.PlantId)
            .ThenBy(x => x.Code, StringComparer.OrdinalIgnoreCase)
            .ThenBy(x => x.Id)
            .Select(Clone)
            .ToList();
        return Task.FromResult(result);
    }

    public Task<PlantClusterModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var item = _seed.FirstOrDefault(x => x.Id == id);
        return Task.FromResult(item is null ? null : Clone(item));
    }

    public Task<(bool Success, string Message)> CreateAsync(
        PlantClusterModel model, CancellationToken cancellationToken = default)
    {
        var item = Clone(model);
        item.Id = _seed.Count == 0 ? 1 : _seed.Max(x => x.Id) + 1;
        Normalize(item);
        _seed.Add(item);
        return Task.FromResult((true, "Thêm cụm nhà máy thành công."));
    }

    public Task<(bool Success, string Message)> UpdateAsync(
        PlantClusterModel model, CancellationToken cancellationToken = default)
    {
        var current = _seed.FirstOrDefault(x => x.Id == model.Id);
        if (current is null)
        {
            return Task.FromResult((false, "Không tìm thấy cụm nhà máy."));
        }

        current.PlantId = model.PlantId;
        current.Code = model.Code;
        current.Name = model.Name;
        current.Description = model.Description;
        current.IsActive = model.IsActive;
        Normalize(current);
        return Task.FromResult((true, "Cập nhật cụm nhà máy thành công."));
    }

    public Task<ApiResult<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var item = _seed.FirstOrDefault(x => x.Id == id);
        if (item is null)
        {
            return Task.FromResult(new ApiResult<bool>(false, false, "Không tìm thấy cụm nhà máy."));
        }

        _seed.Remove(item);
        return Task.FromResult(new ApiResult<bool>(true, true, "Xóa cụm nhà máy thành công."));
    }

    private static IEnumerable<PlantClusterModel> ApplyFilters(
        IEnumerable<PlantClusterModel> source,
        string? keyword,
        int? plantId,
        bool? isActive)
    {
        var query = source;
        if (plantId.HasValue)
        {
            query = query.Where(x => x.PlantId == plantId.Value);
        }

        if (isActive.HasValue)
        {
            query = query.Where(x => x.IsActive == isActive.Value);
        }

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var term = keyword.Trim();
            query = query.Where(x =>
                x.Code.Contains(term, StringComparison.OrdinalIgnoreCase)
                || x.Name.Contains(term, StringComparison.CurrentCultureIgnoreCase));
        }

        return query;
    }

    private void Normalize(PlantClusterModel model)
    {
        model.PlantName = _plants.FirstOrDefault(x => x.Id == model.PlantId)?.Name ?? string.Empty;
        model.Code = model.Code.Trim().ToUpperInvariant();
        model.Name = model.Name.Trim();
        model.Description = model.Description?.Trim();
    }

    private static PlantClusterModel Clone(PlantClusterModel x) => new()
    {
        Id = x.Id,
        PlantId = x.PlantId,
        PlantName = x.PlantName,
        Code = x.Code,
        Name = x.Name,
        Description = x.Description,
        IsActive = x.IsActive
    };

    private List<PlantClusterModel> BuildSeedData()
    {
        var clusterDefs = new[]
        {
            (Code: "CUM1", Name: "Cụm 1", Desc: "Cụm vận hành 1"),
            (Code: "CUM2", Name: "Cụm 2", Desc: "Cụm vận hành 2"),
            (Code: "CUM34", Name: "Cụm 34", Desc: "Cụm vận hành 3-4"),
            (Code: "EPBUN", Name: "Ép bùn", Desc: "Cụm ép bùn")
        };
        var id = 1;
        return _plants
            .SelectMany(plant => clusterDefs.Select(def => new PlantClusterModel
            {
                Id = id++,
                PlantId = plant.Id,
                PlantName = plant.Name,
                Code = $"{def.Code}_{plant.Id:00}",
                Name = def.Name,
                Description = def.Desc,
                IsActive = true
            }))
            .ToList();
    }
}
