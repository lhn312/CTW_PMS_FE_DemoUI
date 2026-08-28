using CTW_PMS_FE.MockData;
using CTW_PMS_FE.Models;
using CTW_PMS_FE.Models.Common;
using CTW_PMS_FE.Models.Shift;
using CTW_PMS_FE.Services.Interfaces;

namespace CTW_PMS_FE.Services.Mock;

public class ShiftMockService : IShiftService
{
    private readonly ShiftMockData _data;
    private const int CurrentPlantId = 1;

    public ShiftMockService(ShiftMockData data)
    {
        _data = data;
    }

    public async Task<PagedResult<ShiftModel>> GetAllAsync(
        string? keyword = null,
        int? plantId = null,
        int statusId = -1,
        int pageIndex = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        pageIndex = pageIndex < 1 ? 1 : pageIndex;
        pageSize = pageSize < 1 ? 10 : pageSize;
        var source = await _data.GetListAsync();
        var effectivePlantId = plantId ?? CurrentPlantId;

        var isActive = statusId switch
        {
            1 => true,
            0 => false,
            _ => (bool?)null
        };

        var filtered = ApplyFilters(source, keyword, effectivePlantId, isActive)
            .OrderBy(x => x.PlantId)
            .ThenBy(x => x.StartTime)
            .ThenBy(x => x.Id)
            .ToList();

        var totalCount = filtered.Count;
        var items = filtered
            .Skip((pageIndex - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return new PagedResult<ShiftModel>
        {
            Items = items,
            TotalCount = totalCount,
            PageIndex = pageIndex,
            PageSize = pageSize
        };
    }

    public async Task<IReadOnlyList<ShiftModel>> GetShiftsAsync(
        string? search = null,
        int? plantId = null,
        bool? isActive = null,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var source = await _data.GetListAsync();
        var effectivePlantId = plantId ?? CurrentPlantId;
        return ApplyFilters(source, search, effectivePlantId, isActive)
            .OrderBy(x => x.PlantId)
            .ThenBy(x => x.StartTime)
            .ThenBy(x => x.Id)
            .ToList();
    }

    public async Task<ShiftModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var item = await _data.GetByIdAsync(id);
        return item is not null && item.PlantId == CurrentPlantId ? item : null;
    }

    public async Task<(bool Success, string Message)> CreateAsync(
        ShiftModel model, CancellationToken cancellationToken = default)
    {
        model.PlantId = CurrentPlantId;
        return await _data.AddAsync(model);
    }

    public async Task<(bool Success, string Message)> UpdateAsync(
        ShiftModel model, CancellationToken cancellationToken = default)
    {
        var current = await _data.GetByIdAsync(model.Id);
        if (current is null || current.PlantId != CurrentPlantId)
            return (false, "Không tìm thấy ca trực hoặc bạn không có quyền cập nhật.");

        model.PlantId = current.PlantId;

        return await _data.UpdateAsync(model);
    }

    public async Task<ApiResult<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var current = await _data.GetByIdAsync(id);
        if (current is null || current.PlantId != CurrentPlantId)
            return new ApiResult<bool>(false, false, "Không tìm thấy ca trực hoặc bạn không có quyền xóa.");

        var deleted = await _data.DeleteAsync(id);
        return deleted
            ? new ApiResult<bool>(true, true, "Xóa ca trực thành công.")
            : new ApiResult<bool>(false, false, "Không tìm thấy ca trực.");
    }

    private static IEnumerable<ShiftModel> ApplyFilters(
        IEnumerable<ShiftModel> source,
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
}
