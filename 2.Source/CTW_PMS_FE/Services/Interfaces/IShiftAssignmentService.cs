using CTW_PMS_FE.Models;
using CTW_PMS_FE.Models.ShiftAssignment;

namespace CTW_PMS_FE.Services.Interfaces;

public interface IShiftAssignmentService
{
    Task<IReadOnlyList<ShiftAssignmentModel>> GetWeekAssignmentsAsync(
        int plantId,
        DateOnly from,
        DateOnly to,
        CancellationToken cancellationToken = default);

    Task<ShiftAssignmentModel?> GetAssignmentAsync(
        int plantId,
        DateOnly date,
        int shiftId,
        CancellationToken cancellationToken = default);

    Task<(bool Success, string Message)> SaveAssignmentAsync(
        ShiftAssignmentModel model,
        CancellationToken cancellationToken = default);

    Task<ApiResult<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
