using CTW_PMS_FE.Models.OperationLog;

namespace CTW_PMS_FE.Services.Interfaces;

public interface IOperationLogService
{
    /// <summary>Một nhật ký ngày (nhà máy + biểu mẫu + ngày) kèm tất cả ca.</summary>
    Task<OperationLogModel?> GetByDayAsync(
        int plantId, int formTemplateId, DateOnly date, CancellationToken ct = default);

    /// <summary>Upsert một <see cref="OperationLogValueModel"/>.</summary>
    Task<(bool Success, string Message)> UpsertValueAsync(
        int plantId, int formTemplateId, int shiftId, DateOnly date,
        OperationLogValueModel value, string actor,
        CancellationToken ct = default);

    /// <summary>Cập nhật diễn biến / bàn giao của ca.</summary>
    Task<(bool Success, string Message)> UpdateShiftInfoAsync(
        int plantId, int formTemplateId, int shiftId, DateOnly date,
        string? shiftEvent, string? handoverContent, string actor,
        CancellationToken ct = default);

    /// <summary>Chốt ca.</summary>
    Task<(bool Success, string Message)> CloseShiftAsync(
        int plantId, int formTemplateId, int shiftId, DateOnly date,
        string actor, CancellationToken ct = default);

    /// <summary>Mở lại ca (kèm lý do).</summary>
    Task<(bool Success, string Message)> ReopenShiftAsync(
        int plantId, int formTemplateId, int shiftId, DateOnly date,
        string actor, string reason, CancellationToken ct = default);

    /// <summary>Lịch sử giá trị + trạng thái của ca.</summary>
    Task<IReadOnlyList<OperationLogHistoryEvent>> GetHistoryAsync(
        int formTemplateId, int shiftId, DateOnly date,
        CancellationToken ct = default);

    /// <summary>Lịch sử cả ngày (gộp tất cả ca), sắp xếp mới nhất trước.</summary>
    Task<IReadOnlyList<OperationLogHistoryEvent>> GetDayHistoryAsync(
        int plantId, int formTemplateId, DateOnly date,
        CancellationToken ct = default);

    /// <summary>Lịch sử của riêng 1 chỉ số (Field × ca × mốc giờ).</summary>
    Task<IReadOnlyList<OperationLogHistoryEvent>> GetFieldHistoryAsync(
        int formTemplateId, int shiftId, DateOnly date,
        int fieldId, DateTime? recordTime,
        CancellationToken ct = default);

    /// <summary>Ca có đang cho phép sửa hay không.</summary>
    Task<bool> CanEditAsync(
        int formTemplateId, int shiftId, DateOnly date,
        CancellationToken ct = default);

    /// <summary>
    /// Đồng bộ SCADA cho một mốc giờ: lấy tất cả Field có <c>ScadaTagKey</c> của
    /// biểu m�u và gọi SCADA để ghi <see cref="OperationLogValueModel"/>.
    /// Trả về thời điểm đồng bộ thực tế (audit) để hiển thị "Đồng bộ gần nhất".
    /// </summary>
    Task<(bool Success, string Message, DateTime? ScadaSyncedAt)> SyncScadaAsync(
        int plantId, int formTemplateId, DateOnly date,
        int shiftId, DateTime recordTime, string actor,
        CancellationToken ct = default);
}
