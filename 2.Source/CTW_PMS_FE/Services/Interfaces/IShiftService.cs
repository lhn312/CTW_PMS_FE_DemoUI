using CTW_PMS_FE.Models;
using CTW_PMS_FE.Models.Common;
using CTW_PMS_FE.Models.Shift;

namespace CTW_PMS_FE.Services.Interfaces;

public interface IShiftService
{
    Task<PagedResult<ShiftModel>> GetAllAsync(
        string? keyword = null,
        int? plantId = null,
        int statusId = -1,
        int pageIndex = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ShiftModel>> GetShiftsAsync(
        string? search = null,
        int? plantId = null,
        bool? isActive = null,
        CancellationToken cancellationToken = default);

    Task<ShiftModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<(bool Success, string Message)> CreateAsync(ShiftModel model, CancellationToken cancellationToken = default);
    Task<(bool Success, string Message)> UpdateAsync(ShiftModel model, CancellationToken cancellationToken = default);
    Task<ApiResult<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
