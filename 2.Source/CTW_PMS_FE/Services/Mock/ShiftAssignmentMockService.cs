using CTW_PMS_FE.MockData;
using CTW_PMS_FE.Models;
using CTW_PMS_FE.Models.ShiftAssignment;
using CTW_PMS_FE.Services.Interfaces;

namespace CTW_PMS_FE.Services.Mock;

public class ShiftAssignmentMockService : IShiftAssignmentService
{
    private readonly ShiftAssignmentMockData _data;

    public ShiftAssignmentMockService(ShiftAssignmentMockData data)
    {
        _data = data;
    }

    public Task<IReadOnlyList<ShiftAssignmentModel>> GetWeekAssignmentsAsync(
        int plantId, DateOnly from, DateOnly to,
        CancellationToken cancellationToken = default) =>
        _data.GetWeekAsync(plantId, from, to);

    public Task<ShiftAssignmentModel?> GetAssignmentAsync(
        int plantId, DateOnly date, int shiftId,
        CancellationToken cancellationToken = default) =>
        _data.GetAsync(plantId, date, shiftId);

    public Task<(bool Success, string Message)> SaveAssignmentAsync(
        ShiftAssignmentModel model,
        CancellationToken cancellationToken = default) =>
        _data.SaveAsync(model);

    public async Task<ApiResult<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var deleted = await _data.DeleteAsync(id);
        return deleted
            ? new ApiResult<bool>(true, true, "Xóa phân công trực ca thành công.")
            : new ApiResult<bool>(false, false, "Không tìm thấy phân công trực ca.");
    }
}
