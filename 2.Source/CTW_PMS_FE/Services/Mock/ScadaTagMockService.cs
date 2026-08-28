using CTW_PMS_FE.Models;
using CTW_PMS_FE.Models.Common;
using CTW_PMS_FE.Models.ScadaTag;
using CTW_PMS_FE.Services.Interfaces;

namespace CTW_PMS_FE.Services.Mock;

public class ScadaTagMockService : IScadaTagService
{
    private readonly List<ScadaTagModel> _seed;
    public ScadaTagMockService()
    {
        _seed = BuildSeedData();
    }

    public Task<PagedResult<ScadaTagModel>> GetAllAsync(
        string? keyword = null,
        bool? isActive = null,
        int pageNumber = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        pageNumber = pageNumber < 1 ? 1 : pageNumber;
        pageSize = pageSize < 1 ? 10 : pageSize;

        var filtered = ApplyFilters(_seed, keyword, isActive)
            .OrderBy(x => x.TagKey, StringComparer.OrdinalIgnoreCase)
            .ThenBy(x => x.Id)
            .ToList();

        var totalCount = filtered.Count;
        var items = filtered
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(Clone)
            .ToList();

        return Task.FromResult(new PagedResult<ScadaTagModel>
        {
            Items = items,
            TotalCount = totalCount,
            PageIndex = pageNumber,
            PageSize = pageSize
        });
    }

    public Task<IReadOnlyList<ScadaTagModel>> GetScadaTagsAsync(
        string? search = null,
        bool? isActive = null,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<ScadaTagModel> result = ApplyFilters(_seed, search, isActive)
            .OrderBy(x => x.TagKey, StringComparer.OrdinalIgnoreCase)
            .ThenBy(x => x.Id)
            .Select(Clone)
            .ToList();
        return Task.FromResult(result);
    }

    public Task<ScadaTagModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var item = _seed.FirstOrDefault(x => x.Id == id);
        return Task.FromResult(item is null ? null : Clone(item));
    }

    public Task<ApiResult<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var item = _seed.FirstOrDefault(x => x.Id == id);
        if (item is null) return Task.FromResult(new ApiResult<bool>(false, false, "Không tìm thấy SCADA Tag."));
        _seed.Remove(item);
        return Task.FromResult(new ApiResult<bool>(true, true, "Xóa SCADA Tag thành công."));
    }

    private static IEnumerable<ScadaTagModel> ApplyFilters(
        IEnumerable<ScadaTagModel> source,
        string? search,
        bool? isActive)
    {
        IEnumerable<ScadaTagModel> query = source;
        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim();
            query = query.Where(x => x.TagKey.Contains(keyword, StringComparison.OrdinalIgnoreCase));
        }

        return query;
    }

    private static ScadaTagModel Clone(ScadaTagModel x) => new()
    {
        Id = x.Id,
        TagKey = x.TagKey
    };

    private List<ScadaTagModel> BuildSeedData()
    {
        var id = 1;
        ScadaTagModel Create(string tagKey) => new()
        {
            Id = id++, TagKey = tagKey
        };

        return
        [
            Create("RAW_WATER_FLOW"),
            Create("RAW_WATER_PRESSURE"),
            Create("CLEAN_WATER_FLOW"),
            Create("CLEAN_WATER_PRESSURE"),
            Create("RAW_WATER_TURBIDITY"),
            Create("SETTLED_WATER_TURBIDITY"),
            Create("CLEAN_WATER_CHLORINE"),
            Create("CLEAN_WATER_PH"),
            Create("POWER_CONSUMPTION"),
            Create("RESERVOIR_LEVEL"),
            Create("FILTER_DP"),
            Create("BACKWASH_FLOW"),
            Create("PUMP01_CURRENT"),
            Create("PUMP02_CURRENT"),
            Create("PUMP_VIBRATION"),
            Create("CHLORINATOR_OUTPUT"),
            Create("RESERVOIR_VOLUME"),
            Create("CLEAN_WATER_HARDNESS")
        ];
    }
}
