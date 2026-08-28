using CTW_PMS_FE.Enums;
using CTW_PMS_FE.Models.Field;
using CTW_PMS_FE.Models.FormTemplate;
using CTW_PMS_FE.Models.OperationLog;
using CTW_PMS_FE.Models.Shift;
using CTW_PMS_FE.Services.Interfaces;
using CTW_PMS_FE.Services.OperationLog;
using System.Globalization;

namespace CTW_PMS_FE.Services.Mock;

/// <summary>
/// Mock triển khai IOperationLogService theo flow production:
/// <code>
///   SCADA API → Backend scheduled job → OperationLogValue
///                                     → OperationLog API
///                                     → Blazor FE (chỉ đọc)
/// </code>
/// MockData mô phỏng bằng cách gọi <see cref="IPlantScadaService"/> trong
/// <see cref="Seed"/> một lần tại khởi tạo, ghi thẳng vào <c>_logs</c>.
/// KHÔNG được gọi <see cref="IPlantScadaService"/> trong
/// <see cref="GetByDayAsync"/> hoặc bất kỳ flow runtime nào —
/// FE chỉ đọc dữ liệu Nhật ký đã lưu.
/// </summary>
public class OperationLogMockService : IOperationLogService
{
    private readonly IFormTemplateService _formTemplateService;
    private readonly IFieldService _fieldService;
    private readonly IShiftService _shiftService;
    // Chỉ dùng trong Seed() — mô phỏng Backend đồng bộ SCADA vào OperationLogValue
    // tại thời điểm khởi tạo MockData. Không gọi khi load nhật ký.
    private readonly IPlantScadaService _plantScadaService;
    private readonly object _lock = new();

    // Key = (plantId, formTemplateId, logDate) → nhật ký ngày.
    private readonly Dictionary<(int PlantId, int FormTemplateId, DateOnly LogDate), OperationLogModel> _logs = new();
    // Key = (formTemplateId, shiftId, logDate) → lịch sử của ca.
    private readonly Dictionary<(int FormTemplateId, int ShiftId, DateOnly LogDate), List<OperationLogHistoryEvent>> _history = new();

    public OperationLogMockService(
        IFormTemplateService formTemplateService,
        IFieldService fieldService,
        IShiftService shiftService,
        IPlantScadaService plantScadaService)
    {
        _formTemplateService = formTemplateService;
        _fieldService = fieldService;
        _shiftService = shiftService;
        _plantScadaService = plantScadaService;

        Seed();
        RunSelfCheck();
    }

    public Task<OperationLogModel?> GetByDayAsync(
        int plantId, int formTemplateId, DateOnly date, CancellationToken ct = default)
    {
        var key = (plantId, formTemplateId, date);
            if (_logs.TryGetValue(key, out var log))
            {
                SyncFieldsWithTemplate(log, formTemplateId);
                return Task.FromResult<OperationLogModel?>(CloneDayLog(log));
            }

            var tpl = _formTemplateService.GetByIdAsync(formTemplateId).GetAwaiter().GetResult();
            if (tpl is null) return Task.FromResult<OperationLogModel?>(null);

            var shifts = _shiftService.GetShiftsAsync(plantId: plantId, isActive: true).GetAwaiter().GetResult();
            if (shifts.Count == 0) return Task.FromResult<OperationLogModel?>(null);

            var day = BuildEmptyDay(tpl, shifts.OrderBy(s => s.StartTime).ToList(), date);
            _logs[key] = day;
            return Task.FromResult<OperationLogModel?>(CloneDayLog(day));
    }

    public Task<(bool Success, string Message)> UpsertValueAsync(
        int plantId, int formTemplateId, int shiftId, DateOnly date,
        OperationLogValueModel value, string actor, CancellationToken ct = default)
    {
        lock (_lock)
        {
            var day = EnsureDay(plantId, formTemplateId, date);
            if (day is null) return Task.FromResult((false, "Không tìm thấy nhật ký."));

            var shift = day.Shifts.FirstOrDefault(s => s.ShiftId == shiftId);
            if (shift is null) return Task.FromResult((false, "Không tìm thấy ca."));
            if (shift.Status == OperationLogShiftStatus.Closed)
                return Task.FromResult((false, "Ca đã chốt, không thể cập nhật."));

            if (value.FieldScope == FieldScope.InShift && !value.RecordTime.HasValue)
                return Task.FromResult((false, "Chỉ số trong ca phải có mốc thời gian."));
            if (value.FieldScope == FieldScope.EndShift && value.RecordTime.HasValue)
                return Task.FromResult((false, "Chỉ số cuối ca không được có mốc thời gian."));

            OperationLogValueModel? existing = null;
            if (value.FieldScope == FieldScope.InShift)
            {
                // RecordTime = mốc nghiệp vụ, luôn on-the-hour — chuẩn hóa phòng client gửi lệch.
                var rt = value.RecordTime.HasValue
                    ? OperationLogTime.NormalizeRecordTime(value.RecordTime.Value)
                    : (DateTime?)null;
                value.RecordTime = rt;
                existing = shift.Values.FirstOrDefault(v =>
                    v.FieldId == value.FieldId && v.RecordTime == rt);
            }
            else
            {
                existing = shift.Values.FirstOrDefault(v =>
                    v.FieldId == value.FieldId && v.RecordTime == null);
            }

            var oldValue = existing?.Value;
            var now = DateTime.Now;

            // No-op update: field đã có value, gọi lại với cùng giá trị → bỏ qua,
            // không đụng DB, không ghi lịch sử.
            if (existing is not null && ValuesEqual(oldValue, value.Value))
            {
                return Task.FromResult((true, "Không có thay đổi."));
            }

            if (existing is null)
            {
                value.Id = shift.Values.Count == 0 ? 1 : shift.Values.Max(v => v.Id) + 1;
                value.OperationLogShiftId = shift.Id;
                value.CreatedBy = int.TryParse(actor, out var cb) ? cb : 0;
                value.CreatedByName = actor;
                value.RecordedAt = now;
                shift.Values.Add(value);
            }
            else
            {
                existing.Value = value.Value;
                existing.ValueSource = value.ValueSource;
                existing.JartestId = value.JartestId;
                existing.JartestCode = value.JartestCode;
                existing.OriginalScadaValue = value.OriginalScadaValue;
                existing.IsEdited = value.IsEdited;
                existing.EditReason = value.EditReason;
                existing.ScadaTagKey = value.ScadaTagKey;
                existing.ScadaReadAt = value.ScadaReadAt;
                existing.UpdatedBy = int.TryParse(actor, out var ub) ? ub : 0;
                existing.UpdatedByName = actor;
                existing.UpdatedAt = now;
                existing = value;
            }

            AppendHistory(formTemplateId, shiftId, date, new OperationLogHistoryEvent
            {
                At = now,
                Actor = actor,
                EventType = oldValue is null ? OperationLogHistoryEventType.Create : OperationLogHistoryEventType.Update,
                ValueSource = value.ValueSource,
                FieldId = value.FieldId,
                FieldName = value.FieldName,
                RecordTime = value.RecordTime,
                OldValue = oldValue,
                NewValue = value.Value,
                Reason = value.EditReason,
            });
            return Task.FromResult((true, "Đã lưu."));
        }
    }

    public Task<(bool Success, string Message)> UpdateShiftInfoAsync(
        int plantId, int formTemplateId, int shiftId, DateOnly date,
        string? shiftEvent, string? handoverContent, string actor, CancellationToken ct = default)
    {
        lock (_lock)
        {
            var day = EnsureDay(plantId, formTemplateId, date);
            if (day is null) return Task.FromResult((false, "Không tìm thấy nhật ký."));

            var shift = day.Shifts.FirstOrDefault(s => s.ShiftId == shiftId);
            if (shift is null) return Task.FromResult((false, "Không tìm thấy ca."));
            if (shift.Status == OperationLogShiftStatus.Closed)
                return Task.FromResult((false, "Ca đã chốt, không thể cập nhật."));

            shift.ShiftEvent = shiftEvent?.Trim();
            shift.HandoverContent = handoverContent?.Trim();
            return Task.FromResult((true, "Đã lưu diễn biến / bàn giao."));
        }
    }

    public Task<(bool Success, string Message)> CloseShiftAsync(
        int plantId, int formTemplateId, int shiftId, DateOnly date,
        string actor, CancellationToken ct = default)
    {
        lock (_lock)
        {
            var day = EnsureDay(plantId, formTemplateId, date);
            if (day is null) return Task.FromResult((false, "Không tìm thấy nhật ký."));

            var shift = day.Shifts.FirstOrDefault(s => s.ShiftId == shiftId);
            if (shift is null) return Task.FromResult((false, "Không tìm thấy ca."));
            if (shift.Status == OperationLogShiftStatus.Closed)
                return Task.FromResult((false, "Ca đã được chốt trước đó."));

            var now = DateTime.Now;
            shift.Status = OperationLogShiftStatus.Closed;
            shift.ClosedBy = int.TryParse(actor, out var cb) ? cb : 0;
            shift.ClosedByName = actor;
            shift.ClosedAt = now;

            AppendHistory(formTemplateId, shiftId, date, new OperationLogHistoryEvent
            {
                At = now,
                Actor = actor,
                EventType = OperationLogHistoryEventType.Close,
                NewStatus = OperationLogShiftStatus.Closed,
                Reason = shift.ShiftEvent,
            });
            return Task.FromResult((true, "Đã chốt ca."));
        }
    }

    public Task<(bool Success, string Message)> ReopenShiftAsync(
        int plantId, int formTemplateId, int shiftId, DateOnly date,
        string actor, string reason, CancellationToken ct = default)
    {
        lock (_lock)
        {
            var day = EnsureDay(plantId, formTemplateId, date);
            if (day is null) return Task.FromResult((false, "Không tìm thấy nhật ký."));

            var shift = day.Shifts.FirstOrDefault(s => s.ShiftId == shiftId);
            if (shift is null) return Task.FromResult((false, "Không tìm thấy ca."));
            if (shift.Status != OperationLogShiftStatus.Closed)
                return Task.FromResult((false, "Ca chưa được chốt."));

            var now = DateTime.Now;
            shift.Status = OperationLogShiftStatus.Reopened;
            shift.ReopenedBy = int.TryParse(actor, out var rb) ? rb : 0;
            shift.ReopenedByName = actor;
            shift.ReopenedAt = now;
            shift.ReopenReason = reason;

            AppendHistory(formTemplateId, shiftId, date, new OperationLogHistoryEvent
            {
                At = now,
                Actor = actor,
                EventType = OperationLogHistoryEventType.Reopen,
                NewStatus = OperationLogShiftStatus.Reopened,
                Reason = reason,
            });
            return Task.FromResult((true, "Đã mở lại ca."));
        }
    }

    public Task<IReadOnlyList<OperationLogHistoryEvent>> GetHistoryAsync(
        int formTemplateId, int shiftId, DateOnly date, CancellationToken ct = default)
    {
        lock (_lock)
        {
            var key = (formTemplateId, shiftId, date);
            if (!_history.TryGetValue(key, out var events))
                return Task.FromResult<IReadOnlyList<OperationLogHistoryEvent>>(Array.Empty<OperationLogHistoryEvent>());
            IReadOnlyList<OperationLogHistoryEvent> result = events.OrderByDescending(e => e.At).ToList();
            return Task.FromResult(result);
        }
    }

    public Task<IReadOnlyList<OperationLogHistoryEvent>> GetFieldHistoryAsync(
        int formTemplateId, int shiftId, DateOnly date,
        int fieldId, DateTime? recordTime, CancellationToken ct = default)
    {
        lock (_lock)
        {
            var key = (formTemplateId, shiftId, date);
            if (!_history.TryGetValue(key, out var events))
                return Task.FromResult<IReadOnlyList<OperationLogHistoryEvent>>(Array.Empty<OperationLogHistoryEvent>());

            var rt = recordTime.HasValue
                ? OperationLogTime.NormalizeRecordTime(recordTime.Value)
                : (DateTime?)null;
            var filtered = events
                .Where(e => e.FieldId == fieldId && (!rt.HasValue || e.RecordTime == rt))
                .OrderByDescending(e => e.At)
                .ToList();
            return Task.FromResult<IReadOnlyList<OperationLogHistoryEvent>>(filtered);
        }
    }

    public Task<IReadOnlyList<OperationLogHistoryEvent>> GetDayHistoryAsync(
        int plantId, int formTemplateId, DateOnly date, CancellationToken ct = default)
    {
        lock (_lock)
        {
            var day = EnsureDay(plantId, formTemplateId, date);
            var merged = new List<OperationLogHistoryEvent>();
            if (day is null) return Task.FromResult<IReadOnlyList<OperationLogHistoryEvent>>(merged);

            foreach (var shift in day.Shifts)
            {
                var key = (formTemplateId, shift.ShiftId, date);
                if (!_history.TryGetValue(key, out var events)) continue;
                foreach (var e in events)
                {
                    e.ShiftId = shift.ShiftId;
                    e.ShiftCode = shift.ShiftCode;
                    e.ShiftName = shift.ShiftName;
                    merged.Add(e);
                }
            }
            return Task.FromResult<IReadOnlyList<OperationLogHistoryEvent>>(
                merged.OrderByDescending(e => e.At).ToList());
        }
    }

    public Task<bool> CanEditAsync(int formTemplateId, int shiftId, DateOnly date, CancellationToken ct = default)
    {
        lock (_lock)
        {
            // Tìm tất cả nhật ký trùng (ft, shift, date).
            foreach (var log in _logs.Values)
            {
                var shift = log.Shifts.FirstOrDefault(s => s.ShiftId == shiftId);
                if (shift is not null && log.FormTemplateId == formTemplateId && log.LogDate == date)
                    return Task.FromResult(shift.Status != OperationLogShiftStatus.Closed);
            }
            return Task.FromResult(true);
        }
    }

    /// <summary>
    /// Đồng bộ SCADA cho 1 mốc nghiệp vụ: chỉ xử lý Field có <c>ScadaTagKey</c>
    /// trong FormTemplate, RecordTime khớp mốc.
    /// <list type="bullet">
    ///   <item><b>RecordTime</b> = mốc nghiệp vụ (input), giữ nguyên.</item>
    ///   <item><b>ScadaReadAt</b> = thời điểm thực tế gọi SCADA (audit).</item>
    ///   <item>Field đã user-edit (<c>IsEdited=true</c>) thì KHÔNG ghi đè value.</item>
    /// </list>
    /// </summary>
    public Task<(bool Success, string Message, DateTime? ScadaSyncedAt)> SyncScadaAsync(
        int plantId, int formTemplateId, DateOnly date,
        int shiftId, DateTime recordTime, string actor, CancellationToken ct = default)
    {
        lock (_lock)
        {
            var day = EnsureDay(plantId, formTemplateId, date);
            if (day is null)
                return Task.FromResult((false, "Không tìm thấy nhật ký.", (DateTime?)null));

            var shift = day.Shifts.FirstOrDefault(s => s.ShiftId == shiftId);
            if (shift is null)
                return Task.FromResult((false, "Không tìm thấy ca.", (DateTime?)null));
            if (shift.Status == OperationLogShiftStatus.Closed)
                return Task.FromResult((false, "Ca đã chốt, không thể đồng bộ SCADA.", (DateTime?)null));

            var rt = OperationLogTime.NormalizeRecordTime(recordTime);
            var syncedAt = DateTime.Now;
            var count = 0;

            var targets = shift.Values
                .Where(v => v.FieldScope == FieldScope.InShift
                            && v.RecordTime == rt
                            && !string.IsNullOrWhiteSpace(v.ScadaTagKey))
                .ToList();

            foreach (var v in targets)
            {
                var raw = _plantScadaService
                    .GetScadaValueAsync(plantId, v.ScadaTagKey!, rt)
                    .GetAwaiter().GetResult();
                if (!raw.HasValue) continue;

                var text = FormatNumber(raw.Value, v.DecimalPlaces);

                // Field đã user-edit (qua màn Chỉnh sửa SCADA) → KHÔNG ghi đè value,
                // vẫn cập nhật ScadaReadAt/UpdatedAt để audit lần đọc mới nhất.
                v.ScadaReadAt = syncedAt;
                v.UpdatedAt = syncedAt;
                v.UpdatedByName = actor;

                // Chỉ ghi đè value + lịch sử khi giá trị thực sự đổi (và chưa bị user-edit).
                // OriginalScadaValue chỉ set lần đầu — không ghi đè giá trị gốc.
                var valueChanged = !v.IsEdited && !ValuesEqual(v.Value, text);
                if (!v.IsEdited)
                {
                    v.Value = text;
                    v.OriginalScadaValue ??= text;
                    v.ValueSource = ValueSource.Scada;
                    count++;
                }

                if (valueChanged)
                {
                    AppendHistory(formTemplateId, shiftId, date, new OperationLogHistoryEvent
                    {
                        At = syncedAt,
                        Actor = actor,
                        EventType = OperationLogHistoryEventType.Update,
                        ValueSource = ValueSource.Scada,
                        FieldId = v.FieldId,
                        FieldName = v.FieldName,
                        RecordTime = rt,
                        OldValue = v.IsEdited ? v.Value : null,
                        NewValue = text,
                        Reason = "Đồng bộ SCADA",
                    });
                }
            }

            var msg = count == 0
                ? "Không có chỉ số SCADA nào để đồng bộ."
                : $"Đã đồng bộ {count} chỉ số SCADA.";
            return Task.FromResult((true, msg, (DateTime?)syncedAt));
        }
    }

    // ---- internals ----

    private OperationLogModel? EnsureDay(int plantId, int formTemplateId, DateOnly date)
    {
        var key = (plantId, formTemplateId, date);
        if (_logs.TryGetValue(key, out var existing))
        {
            SyncFieldsWithTemplate(existing, formTemplateId);
            return existing;
        }

        var tpl = _formTemplateService.GetByIdAsync(formTemplateId).GetAwaiter().GetResult();
        if (tpl is null) return null;

        var shifts = _shiftService.GetShiftsAsync(plantId: plantId, isActive: true).GetAwaiter().GetResult();
        if (shifts.Count == 0) return null;

        var day = BuildEmptyDay(tpl, shifts.OrderBy(s => s.StartTime).ToList(), date);
        _logs[key] = day;
        return day;
    }

    private OperationLogModel BuildEmptyDay(FormTemplateModel t, List<ShiftModel> shifts, DateOnly date)
    {
        var day = new OperationLogModel
        {
            Id = _logs.Count + 1,
            PlantId = t.PlantId,
            PlantName = t.PlantName,
            FormTemplateId = t.Id,
            FormTemplateCode = t.Code,
            FormTemplateName = t.Name,
            LogDate = date,
            Shifts = shifts.Select(s => BuildEmptyShift(t, s, date)).ToList(),
        };
        return day;
    }

    private OperationLogShiftModel BuildEmptyShift(FormTemplateModel t, ShiftModel s, DateOnly date)
    {
        var fields = _formTemplateService.GetFormFieldsAsync(t.Id).GetAwaiter().GetResult();
        var inShiftFields = fields.Where(f => f.FieldScope == FieldScope.InShift).OrderBy(f => f.DisplayOrder).ToList();
        var endShiftFields = fields.Where(f => f.FieldScope == FieldScope.EndShift).OrderBy(f => f.DisplayOrder).ToList();

        var values = new List<OperationLogValueModel>();
        // Seed empty InShift value cho mỗi Field × mốc giờ (để grid có khung sẵn).
        foreach (var rt in ComputeRecordTimes(s, date))
        {
            foreach (var f in inShiftFields)
            {
                values.Add(BuildEmptyValue(f, rt));
            }
        }
        // EndShift: mỗi Field có 1 record, RecordTime = null.
        foreach (var f in endShiftFields)
        {
            values.Add(BuildEmptyValue(f, null));
        }

        return new OperationLogShiftModel
        {
            Id = 0,
            OperationLogId = 0,
            ShiftId = s.Id,
            ShiftCode = s.Code,
            ShiftName = s.Name,
            StartTime = s.StartTime,
            EndTime = s.EndTime,
            Status = OperationLogShiftStatus.Draft,
            Values = values,
        };
    }

    private void SyncFieldsWithTemplate(OperationLogModel day, int formTemplateId)
    {
        var fields = _formTemplateService.GetFormFieldsAsync(formTemplateId).GetAwaiter().GetResult();
        var inShiftFields = fields.Where(f => f.FieldScope == FieldScope.InShift).OrderBy(f => f.DisplayOrder).ToList();
        var endShiftFields = fields.Where(f => f.FieldScope == FieldScope.EndShift).OrderBy(f => f.DisplayOrder).ToList();

        foreach (var shift in day.Shifts)
        {
            var existingIds = shift.Values.Select(v => v.FieldId).ToHashSet();

            // InShift: thêm record rỗng cho field mới × từng mốc giờ đã có.
            var recordTimes = shift.Values
                .Where(v => v.FieldScope == FieldScope.InShift && v.RecordTime.HasValue)
                .Select(v => v.RecordTime!.Value)
                .Distinct()
                .OrderBy(x => x)
                .ToList();
            // Nếu shift chưa có record time nào (cache trống), dùng ComputeRecordTimes để lấy.
            if (recordTimes.Count == 0)
            {
                var shiftDef = new ShiftModel { StartTime = shift.StartTime, EndTime = shift.EndTime };
                recordTimes = ComputeRecordTimes(shiftDef, day.LogDate);
            }
            foreach (var f in inShiftFields.Where(f => !existingIds.Contains(f.FieldId)))
            {
                foreach (var rt in recordTimes)
                {
                    shift.Values.Add(BuildEmptyValue(f, rt));
                }
            }

            // EndShift: thêm record rỗng cho field mới (RecordTime = null).
            var endShiftFieldIds = shift.Values
                .Where(v => v.FieldScope == FieldScope.EndShift)
                .Select(v => v.FieldId)
                .ToHashSet();
            foreach (var f in endShiftFields.Where(f => !endShiftFieldIds.Contains(f.FieldId)))
            {
                shift.Values.Add(BuildEmptyValue(f, null));
            }
        }
    }

    private OperationLogValueModel BuildEmptyValue(FormFieldModel f, DateTime? recordTime)
    {
        var meta = _fieldService.GetByIdAsync(f.FieldId).GetAwaiter().GetResult();
        return new OperationLogValueModel
        {
            FieldId = f.FieldId,
            FieldCode = f.FieldCode,
            FieldName = f.FieldName,
            FieldGroupId = meta?.FieldGroupId,
            FieldGroupName = meta?.FieldGroupName ?? f.FieldGroupName,
            Unit = f.Unit,
            DataType = meta?.DataType ?? FieldDataType.Number,
            DecimalPlaces = meta?.DecimalPlaces ?? 2,
            ScadaTagKey = meta?.ScadaTagKey,
            FieldScope = f.FieldScope,
            RecordTime = recordTime,
        };
    }

    // RecordTime = mốc giờ nghiệp vụ (on-the-hour) — xem OperationLogTime.
    private static List<DateTime> ComputeRecordTimes(ShiftModel s, DateOnly date)
        => OperationLogTime.BuildShiftMilestones(s, date).ToList();

    private static OperationLogModel CloneDayLog(OperationLogModel x) => new()
    {
        Id = x.Id,
        PlantId = x.PlantId,
        PlantName = x.PlantName,
        FormTemplateId = x.FormTemplateId,
        FormTemplateCode = x.FormTemplateCode,
        FormTemplateName = x.FormTemplateName,
        LogDate = x.LogDate,
        GeneralNote = x.GeneralNote,
        Shifts = x.Shifts.Select(CloneShift).ToList(),
    };

    private static OperationLogShiftModel CloneShift(OperationLogShiftModel x) => new()
    {
        Id = x.Id,
        OperationLogId = x.OperationLogId,
        ShiftId = x.ShiftId,
        ShiftCode = x.ShiftCode,
        ShiftName = x.ShiftName,
        StartTime = x.StartTime,
        EndTime = x.EndTime,
        ShiftAssignmentId = x.ShiftAssignmentId,
        LeaderId = x.LeaderId,
        LeaderName = x.LeaderName,
        Status = x.Status,
        ShiftEvent = x.ShiftEvent,
        HandoverContent = x.HandoverContent,
        ClosedBy = x.ClosedBy,
        ClosedByName = x.ClosedByName,
        ClosedAt = x.ClosedAt,
        ReopenedBy = x.ReopenedBy,
        ReopenedByName = x.ReopenedByName,
        ReopenedAt = x.ReopenedAt,
        ReopenReason = x.ReopenReason,
        Values = x.Values.Select(CloneValue).ToList(),
    };

    private void AppendHistory(int formTemplateId, int shiftId, DateOnly date, OperationLogHistoryEvent e)
    {
        var key = (formTemplateId, shiftId, date);
        if (!_history.TryGetValue(key, out var list))
        {
            list = new List<OperationLogHistoryEvent>();
            _history[key] = list;
        }
        list.Add(e);
    }

    /// <summary>
    /// So sánh 2 giá trị text — số thì so decimal (chuẩn hoá scale), còn lại so chuỗi trim.
    /// Dùng để phát hiện field không đổi trước khi ghi lịch sử.
    /// </summary>
    private static bool ValuesEqual(string? a, string? b)
    {
        var sa = (a ?? string.Empty).Trim();
        var sb = (b ?? string.Empty).Trim();
        if (decimal.TryParse(sa, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var da) &&
            decimal.TryParse(sb, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var db))
        {
            return da == db;
        }
        return string.Equals(sa, sb, StringComparison.Ordinal);
    }

    private static OperationLogValueModel CloneValue(OperationLogValueModel x) => new()
    {
        Id = x.Id,
        OperationLogShiftId = x.OperationLogShiftId,
        FieldId = x.FieldId,
        FieldCode = x.FieldCode,
        FieldName = x.FieldName,
        FieldGroupId = x.FieldGroupId,
        FieldGroupCode = x.FieldGroupCode,
        FieldGroupName = x.FieldGroupName,
        Unit = x.Unit,
        DataType = x.DataType,
        DecimalPlaces = x.DecimalPlaces,
        ScadaTagId = x.ScadaTagId,
        ScadaTagKey = x.ScadaTagKey,
        FieldScope = x.FieldScope,
        RecordTime = x.RecordTime,
        Value = x.Value,
        ValueSource = x.ValueSource,
        JartestId = x.JartestId,
        JartestCode = x.JartestCode,
        OriginalScadaValue = x.OriginalScadaValue,
        IsEdited = x.IsEdited,
        EditReason = x.EditReason,
        ScadaReadAt = x.ScadaReadAt,
        RecordedAt = x.RecordedAt,
        CreatedBy = x.CreatedBy,
        CreatedByName = x.CreatedByName,
        UpdatedBy = x.UpdatedBy,
        UpdatedByName = x.UpdatedByName,
        UpdatedAt = x.UpdatedAt,
    };

    // ---- seed ----

    private void Seed()
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var yesterday = today.AddDays(-1);

        // Plant 1 templates (seeded by FormTemplateMockService):
        // 1: FORM_CUM1   (Nhật ký vận hành Cụm 1)
        // 2: FORM_CUM2   (Nhật ký vận hành Cụm 2)
        // 3: FORM_CUM34  (Nhật ký vận hành Cụm 3-4)
        // 4: FORM_EPBUN  (Nhật ký vận hành Ép bùn)
        // Plant 1 shifts: id 1=CA01, 2=CA02, 3=CA03.
        // FillScadaPast=true → SeedDay() gọi PlantScadaService một lần tại khởi tạo
        // để tạo OperationLogValue SCADA. Closed/Reopened seed tất cả RecordTimes;
        // Draft chỉ seed RecordTimes <= now.

        // T1 yesterday — Draft, full SCADA + 1 manual + 1 SCADA edit (demo mất dữ liệu gốc).
        SeedDay(1, 1, yesterday, new[] {
            new SeedShift(1, OperationLogShiftStatus.Draft, FillScadaPast: true,
                ManualEntries: new[] {
                    (new TimeOnly(9, 0), "Nguyễn Văn A"),
                },
                ScadaEdit: ("RAW_FLOW", new TimeOnly(7, 0), 128.0m,
                            "Sensor hiệu chuẩn lại", "Nguyễn Văn A")),
        });

        // T1 today — Ca1/Ca2/Ca3 Draft, SCADA theo giờ đã qua.
        // Không seed EndShiftFill/ShiftInfo để test thao tác nhập cuối ca / chốt ca trên UI.
        SeedDay(1, 1, today, new[] {
            new SeedShift(1, OperationLogShiftStatus.Draft, FillScadaPast: true,
                ManualEntries: new[] {
                    (new TimeOnly(6, 0), "Nguyễn Văn A"),
                    (new TimeOnly(7, 0), "Nguyễn Văn A"),
                    (new TimeOnly(8, 0), "Nguyễn Văn A"),
                    (new TimeOnly(9, 0), "Nguyễn Văn A"),
                    (new TimeOnly(10, 0), "Trần Văn B"),
                    (new TimeOnly(11, 0), "Trần Văn B"),
                    (new TimeOnly(12, 0), "Trần Văn B"),
                    (new TimeOnly(13, 0), "Trần Văn B"),
                }),
            new SeedShift(2, OperationLogShiftStatus.Draft, FillScadaPast: true,
                ManualEntries: new[] {
                    (new TimeOnly(14, 0), "Trần Văn B"),
                    (new TimeOnly(15, 0), "Trần Văn B"),
                }),
            new SeedShift(3, OperationLogShiftStatus.Draft, FillScadaPast: true),
        });

        // T2,3,4 today Ca1 — Draft, SCADA theo giờ đã qua.
        SeedDay(1, 2, today, new[] { new SeedShift(1, OperationLogShiftStatus.Draft, FillScadaPast: true) });
        SeedDay(1, 3, today, new[] { new SeedShift(1, OperationLogShiftStatus.Draft, FillScadaPast: true) });
        SeedDay(1, 4, today, new[] { new SeedShift(1, OperationLogShiftStatus.Draft, FillScadaPast: true) });
    }

    private record SeedShift(
        int ShiftId,
        OperationLogShiftStatus Status,
        bool FillScadaPast = false,
        // Mốc người dùng đã nhập Manual (giá trị fake-gen theo FieldId+Time+Date).
        // Field Manual lấy từ FormTemplate (InShift, không có ScadaTagKey).
        (TimeOnly Time, string Actor)[]? ManualEntries = null,
        (string FieldCode, TimeOnly Time, decimal Edited, string Reason, string Actor)? ScadaEdit = null,
        bool EndShiftFill = false,
        (string DienBien, string BanGiao, string Closer)? ShiftInfo = null);

    /// <summary>
    /// Sinh giá trị Manual giả (deterministic) cho 1 Field tại 1 mốc giờ.
    /// 1.0 → 9.9.
    /// </summary>
    private static decimal GenerateManualValue(int fieldId, TimeOnly time, DateOnly date)
    {
        var seed = unchecked(fieldId * 31 + time.Hour * 17 + date.DayNumber * 7);
        var v = (Math.Abs(seed) % 90) + 10;
        return v / 10m;
    }

    private static string FormatNumber(decimal value, int? decimalPlaces)
    {
        var places = Math.Clamp(decimalPlaces ?? 2, 0, 10);
        return value.ToString($"F{places}", System.Globalization.CultureInfo.InvariantCulture);
    }

    private void SeedDay(int plantId, int formTemplateId, DateOnly date, SeedShift[] seeds)
    {
        var tpl = _formTemplateService.GetByIdAsync(formTemplateId).GetAwaiter().GetResult();
        if (tpl is null) return;
        var shifts = _shiftService.GetShiftsAsync(plantId: plantId, isActive: true).GetAwaiter().GetResult();
        var day = BuildEmptyDay(tpl, shifts.OrderBy(s => s.StartTime).ToList(), date);
        var key = (plantId, formTemplateId, date);

        foreach (var seed in seeds)
        {
            var shift = day.Shifts.FirstOrDefault(s => s.ShiftId == seed.ShiftId);
            if (shift is null) continue;
            shift.Status = seed.Status;

            var recordTimes = ComputeRecordTimes(
                new ShiftModel { StartTime = shift.StartTime, EndTime = shift.EndTime },
                date);
            var now = DateTime.Now;

            if (seed.FillScadaPast)
            {
                var includeFuture = seed.Status == OperationLogShiftStatus.Closed
                                    || seed.Status == OperationLogShiftStatus.Reopened;
                SimulateScadaSync(shift, plantId, includeFuture);
            }

            if (seed.ManualEntries is not null)
            {
                // Field Manual lấy từ FormTemplate (InShift, không có ScadaTagKey).
                // KHÔNG hardcode danh sách FieldCode.
                var manualFields = tpl.FormFields
                    .Where(f => f.FieldScope == FieldScope.InShift && !f.IsScada)
                    .ToList();

                foreach (var (time, actor) in seed.ManualEntries)
                {
                    // Milestone RecordTime khớp TimeOnly (đã on-the-hour).
                    var rt = recordTimes.FirstOrDefault(t => TimeOnly.FromDateTime(t) == time);
                    if (rt == default) continue;

                    // Hôm nay: ch� seed Manual tại mốc đã qua; mốc tương lai để trống.
                    // Ngày quá khứ: rt <= now luôn đúng → seed đầy đủ.
                    if (rt > now) continue;

                    foreach (var field in manualFields)
                    {
                        var existing = shift.Values.FirstOrDefault(v =>
                            v.FieldId == field.FieldId && v.RecordTime == rt);
                        if (existing is null) continue;

                        // Fake value deterministic theo (Field, Hour, Date).
                        var fakeVal = GenerateManualValue(field.FieldId, time, date);
                        existing.Value = fakeVal.ToString(System.Globalization.CultureInfo.InvariantCulture);
                        existing.ValueSource = ValueSource.Manual;
                        // RecordedAt = thời điểm user nhập thực tế (audit), có phút lẻ.
                        existing.RecordedAt = rt.AddMinutes(5 + (field.FieldId * 3) % 50);
                        existing.CreatedByName = actor;
                        existing.UpdatedByName = actor;
                        existing.UpdatedAt = DateTime.Now;
                    }
                }
            }

            if (seed.ScadaEdit is not null)
            {
                // OriginalScadaValue đã được SimulateScadaSync() ghi trước đó —
                // KHÔNG ghi đè. Chỉ cập nhật phần user sửa.
                var (code, time, edited, reason, actor) = seed.ScadaEdit.Value;
                var field = tpl.FormFields.FirstOrDefault(f =>
                    string.Equals(f.FieldCode, code, StringComparison.OrdinalIgnoreCase));
                if (field is null) continue;

                var rt = recordTimes.FirstOrDefault(t => TimeOnly.FromDateTime(t) == time);
                if (rt == default) continue;

                var existing = shift.Values.FirstOrDefault(v =>
                    v.FieldId == field.FieldId && v.RecordTime == rt);
                if (existing is null) continue;
                existing.Value = edited.ToString(System.Globalization.CultureInfo.InvariantCulture);
                existing.IsEdited = true;
                existing.EditReason = reason;
                existing.UpdatedByName = actor;
                existing.UpdatedAt = DateTime.Now;
            }

            if (seed.EndShiftFill)
            {
                foreach (var v in shift.Values.Where(x => x.FieldScope == FieldScope.EndShift))
                {
                    if (v.DataType == FieldDataType.Text) continue;
                    var val = v.FieldCode switch
                    {
                        "POWER_TOTAL" => 3450.0m,
                        "CHEMICAL_USED" => 120.0m,
                        "PUMP_RUNTIME" => 7.5m,
                        _ => 0m,
                    };
                    v.Value = val.ToString(System.Globalization.CultureInfo.InvariantCulture);
                    v.ValueSource = ValueSource.Manual;
                    v.RecordedAt = date.ToDateTime(shift.EndTime);
                    v.CreatedByName = "Trần Văn B";
                }
            }

            if (seed.ShiftInfo is not null)
            {
                var (dienBien, banGiao, closer) = seed.ShiftInfo.Value;
                shift.ShiftEvent = dienBien;
                shift.HandoverContent = banGiao;
                shift.ClosedByName = closer;
                shift.ClosedAt = DateTime.Now.AddHours(-3);
            }
        }

        _logs[key] = day;
    }

    /// <summary>
    /// Mô phỏng backend scheduled job đồng bộ SCADA:
    ///   Plant SCADA → Backend job → OperationLogValue
    ///
    /// Gọi <see cref="IPlantScadaService"/> một lần cho mỗi Field SCADA × RecordTime,
    /// ghi kết quả vào <see cref="OperationLogValueModel"/> đã build sẵn.
    /// Chỉ chạy trong <see cref="SeedDay"/>; KHÔNG gọi từ <see cref="GetByDayAsync"/>
    /// hoặc bất kỳ flow runtime nào của UI Nhật ký vận hành.
    /// </summary>
    private void SimulateScadaSync(
        OperationLogShiftModel shift, int plantId, bool includeFuture)
    {
        var now = DateTime.Now;
        var milestoneIdx = 0;
        foreach (var v in shift.Values.Where(v => v.FieldScope == FieldScope.InShift && v.IsScada))
        {
            if (!v.RecordTime.HasValue) continue;
            if (!includeFuture && v.RecordTime.Value > now) continue;
            if (string.IsNullOrWhiteSpace(v.ScadaTagKey)) continue;

            var raw = _plantScadaService
                .GetScadaValueAsync(plantId, v.ScadaTagKey!, v.RecordTime.Value)
                .GetAwaiter().GetResult();
            if (!raw.HasValue) continue;

            var text = FormatNumber(raw.Value, v.DecimalPlaces);
            v.Value = text;
            v.ValueSource = ValueSource.Scada;
            v.OriginalScadaValue = text;

            // RecordTime = mốc nghiệp vụ (đã on-the-hour).
            // ScadaReadAt = thời điểm Backend thực sự đọc (audit, có phút).
            // Offset deterministic từ milestone index để demo "đọc lúc 04:18".
            var readOffsetMin = 7 + ((milestoneIdx * 11) % 50); // 7..56 phút
            v.ScadaReadAt = v.RecordTime.Value.AddMinutes(2);
            v.RecordedAt = v.ScadaReadAt.Value;
            v.CreatedByName = "SCADA";
            milestoneIdx++;
        }
    }

    private void RunSelfCheck()
    {
        lock (_lock)
        {
            foreach (var day in _logs.Values)
            {
                foreach (var shift in day.Shifts)
                {
                    var startDt = day.LogDate.ToDateTime(shift.StartTime);
                    var endDt = shift.EndTime <= shift.StartTime
                        ? day.LogDate.AddDays(1).ToDateTime(shift.EndTime)
                        : day.LogDate.ToDateTime(shift.EndTime);
                    var hours = (int)Math.Round((endDt - startDt).TotalHours);
                    var expected = hours + 1;
                    var inShiftCount = shift.Values.Count(v => v.FieldScope == FieldScope.InShift && v.RecordTime.HasValue);
                    if (inShiftCount == 0) continue; // Chưa build → bỏ qua.

                    var recordTimesForShift = ComputeRecordTimes(
                        new ShiftModel { StartTime = shift.StartTime, EndTime = shift.EndTime },
                        day.LogDate);
                    if (recordTimesForShift.Count != expected)
                    {
                        throw new InvalidOperationException(
                            $"OperationLog seed assertion failed: shift {shift.ShiftCode} expected {expected} RecordTimes, got {recordTimesForShift.Count}.");
                    }

                    foreach (var v in shift.Values.Where(v => v.IsEdited))
                    {
                        if (string.IsNullOrWhiteSpace(v.OriginalScadaValue))
                        {
                            throw new InvalidOperationException(
                                $"OperationLog seed assertion failed: edited value on field {v.FieldCode} has no OriginalScadaValue.");
                        }
                    }
                }
            }
        }
    }
}
