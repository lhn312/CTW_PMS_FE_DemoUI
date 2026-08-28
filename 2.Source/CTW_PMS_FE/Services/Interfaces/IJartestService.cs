using CTW_PMS_FE.Enums;
using CTW_PMS_FE.Models;
using CTW_PMS_FE.Models.Jartest;

namespace CTW_PMS_FE.Services.Interfaces;

public interface IJartestService
{
    Task<IReadOnlyList<JartestModel>> GetJartestsAsync(
        string? search = null,
        DateOnly? logDate = null,
        int? plantId = null,
        int? clusterId = null,
        JartestStatus? status = null,
        CancellationToken cancellationToken = default);

    Task<JartestModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<string> GenerateCodeAsync(DateOnly date, CancellationToken cancellationToken = default);

    Task<(bool Success, string Message)> CreateAsync(
        JartestModel model, string actor, CancellationToken cancellationToken = default);

    Task<(bool Success, string Message)> UpdateAsync(
        JartestModel model, string actor, CancellationToken cancellationToken = default);

    Task<(bool Success, string Message)> SaveDraftAsync(
        JartestModel model, string actor, CancellationToken cancellationToken = default);

    Task<ApiResult<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default);

    /// <summary>
    /// Đồng bộ kết quả vào Nhật ký vận hành (OperationLog).
    /// Trả về trạng thái đồng bộ sau khi xử lý.
    /// </summary>
    Task<(bool Success, string Message)> SyncToOperationLogAsync(
        int id, string actor, CancellationToken cancellationToken = default);
}
