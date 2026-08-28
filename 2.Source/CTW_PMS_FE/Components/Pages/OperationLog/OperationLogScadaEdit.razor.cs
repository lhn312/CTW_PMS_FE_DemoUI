using BootstrapBlazor.Components;
using CTW_PMS_FE.Components.Components;
using CTW_PMS_FE.Enums;
using CTW_PMS_FE.Models.Field;
using CTW_PMS_FE.Models.FormTemplate;
using CTW_PMS_FE.Models.OperationLog;
using CTW_PMS_FE.Services.OperationLog;
using Microsoft.AspNetCore.Components;

namespace CTW_PMS_FE.Components.Pages.OperationLog;

public partial class OperationLogScadaEdit : BasePageComponent
{
    protected override async Task LoadData() { await Task.CompletedTask; }

    [Parameter] public int FormTemplateId { get; set; }
    [Parameter] public int ShiftId { get; set; }
    [Parameter] public string RecordTimeString { get; set; } = string.Empty;
    [Parameter] public int FieldId { get; set; }

    private OperationLogValueModel? Value;
    private decimal? OriginalValue;
    private decimal? NewValue;
    private string Reason = string.Empty;
    private DateTime RecordTime;
    private DateOnly LogDate;
    private int PlantId;
    private bool IsLocked;
    private string? Success;

    protected override async Task OnInitializedAsync()
    {
        await base.OnInitializedAsync();
        if (!DateTime.TryParseExact(RecordTimeString, "yyyy-MM-dd-HH-mm", null,
                System.Globalization.DateTimeStyles.None, out var dt))
        {
            ErrorMessage = "Mốc thời gian không hợp lệ.";
            return;
        }
        // RecordTime = mốc nghiệp vụ, chuẩn hóa về on-the-hour.
        RecordTime = OperationLogTime.NormalizeRecordTime(dt);
        LogDate = DateOnly.FromDateTime(RecordTime);

        IsLoading = true;
        try
        {
            var template = await FormTemplateService.GetByIdAsync(FormTemplateId);
            PlantId = template?.PlantId ?? 0;

            var fields = await FieldService.GetFieldsAsync(fieldScope: FieldScope.InShift);
            var f = fields.FirstOrDefault(x => x.Id == FieldId);
            if (f is null || string.IsNullOrWhiteSpace(f.ScadaTagKey))
            {
                ErrorMessage = "Chỉ số không tồn tại hoặc không liên kết SCADA.";
                return;
            }

            var day = await OperationLogService.GetByDayAsync(PlantId, FormTemplateId, LogDate);
            var shift = day?.Shifts.FirstOrDefault(s => s.ShiftId == ShiftId);
            IsLocked = shift?.Status == OperationLogShiftStatus.Closed;

            var existing = shift?.Values.FirstOrDefault(v => v.FieldId == FieldId && v.RecordTime == RecordTime);
            Value = new OperationLogValueModel
            {
                FieldId = f.Id,
                FieldCode = f.Code,
                FieldName = f.Name,
                FieldGroupId = f.FieldGroupId,
                FieldGroupName = f.FieldGroupName,
                Unit = f.Unit,
                DataType = f.DataType,
                DecimalPlaces = f.DecimalPlaces,
                ScadaTagKey = f.ScadaTagKey,
                FieldScope = FieldScope.InShift,
                RecordTime = RecordTime,
                Value = existing?.Value,
                OriginalScadaValue = existing?.OriginalScadaValue,
                IsEdited = existing?.IsEdited ?? false,
                EditReason = existing?.EditReason,
                ScadaReadAt = existing?.ScadaReadAt,
            };

            // SCADA gốc lấy từ bảng OperationLogValue (Backend đồng bộ).
            OriginalValue = decimal.TryParse(existing?.OriginalScadaValue,
                System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var orig)
                ? orig : (decimal?)null;
            if (!decimal.TryParse(existing?.Value, System.Globalization.NumberStyles.Any,
                    System.Globalization.CultureInfo.InvariantCulture, out var existingDec))
            {
                NewValue = OriginalValue;
            }
            else
            {
                NewValue = existingDec;
            }
        }
        finally
        {
            IsLoading = false;
        }
    }

    private static string FormatValue(decimal? v, int decimals) =>
        v.HasValue ? v.Value.ToString($"F{decimals}") : "—";

    private async Task OnSave()
    {
        ErrorMessage = string.Empty;
        Success = null;
        if (IsLocked) { ErrorMessage = "Ca đã chốt, không thể lưu."; return; }
        if (string.IsNullOrWhiteSpace(Reason)) { ErrorMessage = "Lý do chỉnh sửa là bắt buộc."; return; }
        if (Value is null) { ErrorMessage = "Chỉ số không hợp lệ."; return; }

        var actor = await UserService.GetUserNameAsync();
        var payload = new OperationLogValueModel
        {
            FieldId = Value.FieldId,
            FieldCode = Value.FieldCode,
            FieldName = Value.FieldName,
            FieldGroupId = Value.FieldGroupId,
            FieldGroupName = Value.FieldGroupName,
            Unit = Value.Unit,
            DataType = Value.DataType,
            DecimalPlaces = Value.DecimalPlaces,
            ScadaTagKey = Value.ScadaTagKey,
            FieldScope = FieldScope.InShift,
            RecordTime = RecordTime,
            Value = NewValue?.ToString(System.Globalization.CultureInfo.InvariantCulture),
            ValueSource = ValueSource.Scada,
            OriginalScadaValue = OriginalValue?.ToString(System.Globalization.CultureInfo.InvariantCulture),
            IsEdited = true,
            EditReason = Reason,
            // ScadaReadAt gốc giữ từ Backend; chỉ cập nhật UpdatedAt = audit lúc user lưu.
            ScadaReadAt = RecordTime,
            UpdatedAt = DateTime.Now,
        };
        var (ok, msg) = await OperationLogService.UpsertValueAsync(
            PlantId, FormTemplateId, ShiftId, LogDate, payload, actor);
        if (!ok) { ErrorMessage = msg; return; }

        Success = "Đã lưu chỉnh sửa SCADA.";
        await Task.Delay(800);
        OnBack();
    }

    private void OnBack()
    {
        Navigation.NavigateTo(
            $"/operation-log/{FormTemplateId}/update/{ShiftId}/{RecordTimeString}");
    }
}
