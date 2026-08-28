using CTW_PMS_FE.Enums;
using CTW_PMS_FE.Models;
using CTW_PMS_FE.Models.Field;
using CTW_PMS_FE.Models.FormTemplate;
using CTW_PMS_FE.Models.Jartest;
using CTW_PMS_FE.Models.JartestTemplate;
using CTW_PMS_FE.Models.OperationLog;
using CTW_PMS_FE.Models.Shift;
using CTW_PMS_FE.Services.Interfaces;
using CTW_PMS_FE.Services.OperationLog;

namespace CTW_PMS_FE.Services.Mock;

public class JartestMockService : IJartestService
{
    private readonly IJartestTemplateService _jartestTemplateService;
    private readonly IFieldService _fieldService;
    private readonly IShiftService _shiftService;
    private readonly IFormTemplateService _formTemplateService;
    private readonly IOperationLogService _operationLogService;

    private readonly List<JartestModel> _seed = new();
    private readonly object _lock = new();

    public JartestMockService(
        IJartestTemplateService jartestTemplateService,
        IFieldService fieldService,
        IShiftService shiftService,
        IFormTemplateService formTemplateService,
        IOperationLogService operationLogService)
    {
        _jartestTemplateService = jartestTemplateService;
        _fieldService = fieldService;
        _shiftService = shiftService;
        _formTemplateService = formTemplateService;
        _operationLogService = operationLogService;

        BuildSeedData();
    }

    public Task<IReadOnlyList<JartestModel>> GetJartestsAsync(
        string? search = null,
        DateOnly? logDate = null,
        int? plantId = null,
        int? clusterId = null,
        JartestStatus? status = null,
        CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            IEnumerable<JartestModel> query = _seed;
            if (plantId.HasValue) query = query.Where(x => x.PlantId == plantId.Value);
            if (clusterId.HasValue) query = query.Where(x => x.ClusterId == clusterId.Value);
            if (status.HasValue) query = query.Where(x => x.Status == status.Value);
            if (logDate.HasValue) query = query.Where(x => x.LogDate == logDate.Value);
            if (!string.IsNullOrWhiteSpace(search))
            {
                var kw = search.Trim();
                query = query.Where(x =>
                    x.Code.Contains(kw, StringComparison.OrdinalIgnoreCase)
                    || x.PerformedByName.Contains(kw, StringComparison.CurrentCultureIgnoreCase));
            }

            IReadOnlyList<JartestModel> result = query
                .OrderByDescending(x => x.LogDate)
                .ThenByDescending(x => x.RecordTime)
                .Select(Clone)
                .ToList();
            return Task.FromResult(result);
        }
    }

    public Task<JartestModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            var item = _seed.FirstOrDefault(x => x.Id == id);
            return Task.FromResult(item is null ? null : Clone(item));
        }
    }

    public Task<string> GenerateCodeAsync(DateOnly date, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            var prefix = $"JT-{date:yyMMdd}-";
            var dayCount = _seed.Count(x => x.LogDate == date) + 1;
            return Task.FromResult($"{prefix}{dayCount:00}");
        }
    }

    public Task<(bool Success, string Message)> CreateAsync(
        JartestModel model, string actor, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            var shift = _shiftService.GetByIdAsync(model.ShiftId).GetAwaiter().GetResult();
            if (shift is null)
                return Task.FromResult((false, "Không tìm thấy ca trực."));

            if (!IsRecordTimeInShift(model.RecordTime, shift))
                return Task.FromResult((false, "Mốc giờ áp dụng không thuộc ca đã chọn."));

            var template = _jartestTemplateService.GetByIdAsync(model.JartestTemplateId).GetAwaiter().GetResult();
            if (template is null)
                return Task.FromResult((false, "Không tìm thấy biểu mẫu Jartest."));

            var now = DateTime.Now;
            var item = Clone(model);
            item.Id = _seed.Count == 0 ? 1 : _seed.Max(x => x.Id) + 1;
            item.Code = BuildAutoCode(model.LogDate);
            item.PlantName = template.PlantName;
            item.ClusterId = template.ClusterId;
            item.ClusterName = template.ClusterName;
            item.JartestTemplateName = template.Name;
            item.ShiftName = shift.Name;
            item.ShiftStartTime = shift.StartTime;
            item.ShiftEndTime = shift.EndTime;
            item.RecordTime = OperationLogTime.NormalizeRecordTime(item.RecordTime);
            item.CreatedAt = now;
            item.UpdatedAt = now;
            item.CreatedBy = actor;
            item.UpdatedBy = actor;
            item.SyncStatus = JartestSyncStatus.NotSynced;
            _seed.Add(item);

            return Task.FromResult((true, "Thêm phiếu Jartest thành công."));
        }
    }

    public Task<(bool Success, string Message)> UpdateAsync(
        JartestModel model, string actor, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            var current = _seed.FirstOrDefault(x => x.Id == model.Id);
            if (current is null) return Task.FromResult((false, "Không tìm thấy phiếu Jartest."));

            var shift = _shiftService.GetByIdAsync(model.ShiftId).GetAwaiter().GetResult();
            if (shift is null)
                return Task.FromResult((false, "Không tìm thấy ca trực."));

            if (!IsRecordTimeInShift(model.RecordTime, shift))
                return Task.FromResult((false, "Mốc giờ áp dụng không thuộc ca đã chọn."));

            var template = _jartestTemplateService.GetByIdAsync(model.JartestTemplateId).GetAwaiter().GetResult();
            if (template is null)
                return Task.FromResult((false, "Không tìm thấy biểu mẫu Jartest."));

            current.PlantId = model.PlantId;
            current.JartestTemplateId = model.JartestTemplateId;
            current.JartestTemplateName = template.Name;
            current.ClusterId = template.ClusterId;
            current.ClusterName = template.ClusterName;
            current.LogDate = model.LogDate;
            current.ShiftId = model.ShiftId;
            current.ShiftName = shift.Name;
            current.ShiftStartTime = shift.StartTime;
            current.ShiftEndTime = shift.EndTime;
            current.RecordTime = OperationLogTime.NormalizeRecordTime(model.RecordTime);
            current.PerformedById = model.PerformedById;
            current.PerformedByName = model.PerformedByName;
            current.GeneralNote = model.GeneralNote;
            current.Status = model.Status;
            current.Results = new(model.Results);
            current.Attachments = new(model.Attachments);
            current.UpdatedAt = DateTime.Now;
            current.UpdatedBy = actor;

            // Đổi status → reset trạng thái đồng bộ để ép re-sync.
            if (model.Status == JartestStatus.Draft)
            {
                current.SyncStatus = JartestSyncStatus.NotSynced;
                current.SyncedAt = null;
                current.SyncError = null;
            }

            return Task.FromResult((true, "Cập nhật phiếu Jartest thành công."));
        }
    }

    public Task<(bool Success, string Message)> SaveDraftAsync(
        JartestModel model, string actor, CancellationToken cancellationToken = default)
    {
        model.Status = JartestStatus.Draft;
        if (model.Id == 0) return CreateAsync(model, actor, cancellationToken);
        return UpdateAsync(model, actor, cancellationToken);
    }

    public Task<ApiResult<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            var item = _seed.FirstOrDefault(x => x.Id == id);
            if (item is null) return Task.FromResult(new ApiResult<bool>(false, false, "Không tìm thấy phiếu Jartest."));
            _seed.Remove(item);
            return Task.FromResult(new ApiResult<bool>(true, true, "Xóa phiếu Jartest thành công."));
        }
    }

    public async Task<(bool Success, string Message)> SyncToOperationLogAsync(
        int id, string actor, CancellationToken cancellationToken = default)
    {
        JartestModel? snapshot;
        lock (_lock)
        {
            snapshot = _seed.FirstOrDefault(x => x.Id == id);
            if (snapshot is null) return (false, "Không tìm thấy phiếu Jartest.");
            if (snapshot.Status != JartestStatus.Completed)
                return (false, "Chỉ phiếu ở trạng thái Hoàn thành mới được đồng bộ.");

            snapshot.SyncStatus = JartestSyncStatus.Pending;
            snapshot.SyncError = null;
        }

        try
        {
            var formTemplateId = ResolveFormTemplateId(snapshot);
            if (formTemplateId is null)
                return FinalizeSync(snapshot.Id, false, "Không tìm thấy biểu mẫu vận hành tương ứng để đồng bộ.");

            foreach (var r in snapshot.Results)
            {
                if (string.IsNullOrWhiteSpace(r.Value)) continue;

                var valueModel = new OperationLogValueModel
                {
                    FieldId = r.FieldId,
                    FieldCode = r.FieldCode,
                    FieldName = r.FieldName,
                    Unit = r.Unit,
                    DataType = r.DataType,
                    FieldScope = FieldScope.InShift,
                    RecordTime = snapshot.RecordTime,
                    Value = r.Value,
                    ValueSource = ValueSource.Jartest,
                    JartestId = snapshot.Id,
                    JartestCode = snapshot.Code,
                    EditReason = r.Note,
                };

                var upsert = await _operationLogService.UpsertValueAsync(
                    snapshot.PlantId, formTemplateId.Value, snapshot.ShiftId,
                    snapshot.LogDate, valueModel, actor, cancellationToken);

                if (!upsert.Success)
                    return FinalizeSync(snapshot.Id, false, $"Đồng bộ thất bại: {upsert.Message}");
            }

            return FinalizeSync(snapshot.Id, true, "Đồng bộ vào Nhật ký vận hành thành công.");
        }
        catch (Exception ex)
        {
            return FinalizeSync(snapshot.Id, false, $"Lỗi đồng bộ: {ex.Message}");
        }
    }

    private (bool Success, string Message) FinalizeSync(int id, bool success, string message)
    {
        lock (_lock)
        {
            var item = _seed.FirstOrDefault(x => x.Id == id);
            if (item is null) return (success, message);

            item.SyncStatus = success ? JartestSyncStatus.Synced : JartestSyncStatus.Failed;
            item.SyncedAt = success ? DateTime.Now : null;
            item.SyncError = success ? null : message;
            item.UpdatedAt = DateTime.Now;
            return (success, message);
        }
    }

    /// <summary>
    /// Map JartestTemplate → FormTemplate bằng (PlantId, ClusterId) để ghi vào OperationLog.
    /// </summary>
    private int? ResolveFormTemplateId(JartestModel jartest)
    {
        var templates = _formTemplateService.GetFormTemplatesAsync(
            plantId: jartest.PlantId, isActive: true).GetAwaiter().GetResult();
        return templates.FirstOrDefault(t => t.PlantClusterId == jartest.ClusterId)?.Id;
    }

    private static bool IsRecordTimeInShift(DateTime recordTime, ShiftModel shift)
    {
        var rt = OperationLogTime.NormalizeRecordTime(recordTime);
        var date = DateOnly.FromDateTime(rt);
        var start = date.ToDateTime(shift.StartTime);
        var end = shift.EndTime <= shift.StartTime
            ? date.AddDays(1).ToDateTime(shift.EndTime)
            : date.ToDateTime(shift.EndTime);
        return rt >= start && rt <= end;
    }

    private string BuildAutoCode(DateOnly date)
    {
        var prefix = $"JT-{date:yyMMdd}-";
        var dayCount = _seed.Count(x => x.LogDate == date) + 1;
        return $"{prefix}{dayCount:00}";
    }

    private static JartestModel Clone(JartestModel x) => new()
    {
        Id = x.Id,
        Code = x.Code,
        PlantId = x.PlantId,
        PlantName = x.PlantName,
        JartestTemplateId = x.JartestTemplateId,
        JartestTemplateName = x.JartestTemplateName,
        ClusterId = x.ClusterId,
        ClusterName = x.ClusterName,
        LogDate = x.LogDate,
        ShiftId = x.ShiftId,
        ShiftName = x.ShiftName,
        ShiftStartTime = x.ShiftStartTime,
        ShiftEndTime = x.ShiftEndTime,
        RecordTime = x.RecordTime,
        PerformedById = x.PerformedById,
        PerformedByName = x.PerformedByName,
        GeneralNote = x.GeneralNote,
        Status = x.Status,
        SyncStatus = x.SyncStatus,
        SyncedAt = x.SyncedAt,
        SyncError = x.SyncError,
        CreatedAt = x.CreatedAt,
        CreatedBy = x.CreatedBy,
        UpdatedAt = x.UpdatedAt,
        UpdatedBy = x.UpdatedBy,
        Results = x.Results.Select(r => new JartestResultModel
        {
            Id = r.Id,
            JartestId = r.JartestId,
            FieldId = r.FieldId,
            FieldCode = r.FieldCode,
            FieldName = r.FieldName,
            FieldGroupName = r.FieldGroupName,
            DataType = r.DataType,
            DecimalPlaces = r.DecimalPlaces,
            Unit = r.Unit,
            DisplayOrder = r.DisplayOrder,
            Value = r.Value,
            Note = r.Note,
        }).ToList(),
        Attachments = x.Attachments.Select(a => new JartestAttachmentModel
        {
            Id = a.Id,
            JartestId = a.JartestId,
            FileName = a.FileName,
            FileType = a.FileType,
            FileSize = a.FileSize,
            PreviewUrl = a.PreviewUrl,
            AttachmentType = a.AttachmentType,
        }).ToList(),
    };

    private void BuildSeedData()
    {
        var templates = _jartestTemplateService.GetJartestTemplatesAsync(isActive: true)
            .GetAwaiter().GetResult();
        var firstTemplate = templates.FirstOrDefault();
        if (firstTemplate is null) return;

        var shifts = _shiftService.GetShiftsAsync(plantId: firstTemplate.PlantId, isActive: true)
            .GetAwaiter().GetResult();
        var firstShift = shifts.FirstOrDefault();
        if (firstShift is null) return;

        var fields = _fieldService.GetFieldsAsync(fieldScope: FieldScope.InShift, isActive: true)
            .GetAwaiter().GetResult()
            .OrderBy(f => f.Id)
            .Take(5)
            .ToList();

        if (fields.Count == 0) return;

        var today = DateOnly.FromDateTime(DateTime.Today);
        var recordTime = new DateTime(today.Year, today.Month, today.Day, 9, 0, 0);

        var item = new JartestModel
        {
            Id = 1,
            Code = BuildAutoCode(today),
            PlantId = firstTemplate.PlantId,
            PlantName = firstTemplate.PlantName,
            JartestTemplateId = firstTemplate.Id,
            JartestTemplateName = firstTemplate.Name,
            ClusterId = firstTemplate.ClusterId,
            ClusterName = firstTemplate.ClusterName,
            LogDate = today,
            ShiftId = firstShift.Id,
            ShiftName = firstShift.Name,
            ShiftStartTime = firstShift.StartTime,
            ShiftEndTime = firstShift.EndTime,
            RecordTime = recordTime,
            PerformedById = 1,
            PerformedByName = "Nguyễn Văn A",
            GeneralNote = "Mẫu seed.",
            Status = JartestStatus.Completed,
            SyncStatus = JartestSyncStatus.Synced,
            SyncedAt = DateTime.Now.AddHours(-2),
            CreatedAt = DateTime.Now.AddHours(-3),
            UpdatedAt = DateTime.Now.AddHours(-2),
            CreatedBy = "Nguyễn Văn A",
            UpdatedBy = "Nguyễn Văn A",
        };

        for (var i = 0; i < fields.Count; i++)
        {
            var f = fields[i];
            item.Results.Add(new JartestResultModel
            {
                Id = i + 1,
                JartestId = 1,
                FieldId = f.Id,
                FieldCode = f.Code,
                FieldName = f.Name,
                FieldGroupName = f.FieldGroupName,
                DataType = f.DataType,
                DecimalPlaces = f.DecimalPlaces,
                Unit = f.Unit,
                DisplayOrder = i + 1,
                Value = (15.5m - i * 0.7m).ToString(System.Globalization.CultureInfo.InvariantCulture),
            });
        }

        _seed.Add(item);
    }
}
