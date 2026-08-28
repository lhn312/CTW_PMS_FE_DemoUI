using CTW_PMS_FE.Components.Components;
using CTW_PMS_FE.Enums;
using CTW_PMS_FE.Models.OperationLog;
using CTW_PMS_FE.Services.OperationLog;
using Microsoft.AspNetCore.Components;

namespace CTW_PMS_FE.Components.Pages.OperationLog;

public partial class OperationLogFieldHistory : BasePageComponent
{
    protected override async Task LoadData() => await Task.CompletedTask;

    [Parameter] public int FormTemplateId { get; set; }
    [Parameter] public string DateString { get; set; } = string.Empty;
    [Parameter] public int FieldId { get; set; }
    [Parameter] public int ShiftId { get; set; }
    [Parameter] public string RecordTimeString { get; set; } = string.Empty;

    private DateOnly LogDate;
    private DateTime RecordTime;
    private string TemplateName = string.Empty;
    private string FieldName = string.Empty;
    private string FieldCode = string.Empty;
    private string ShiftCode = string.Empty;
    private bool IsScada;
    private bool IsEdited;
    private string? EditReason;
    private IReadOnlyList<OperationLogHistoryEvent>? Events;

    protected override async Task OnInitializedAsync()
    {
        if (!DateOnly.TryParse(DateString, out var d))
        {
            ErrorMessage = "Ngày không hợp lệ.";
            return;
        }
        if (!DateTime.TryParseExact(RecordTimeString, "yyyy-MM-dd-HH-mm", null,
                System.Globalization.DateTimeStyles.None, out var dt))
        {
            ErrorMessage = "Mốc thời gian không hợp lệ.";
            return;
        }
        LogDate = d;
        RecordTime = OperationLogTime.NormalizeRecordTime(dt);
        await LoadFieldHistory();
    }

    private async Task LoadFieldHistory()
    {
        try
        {
            IsLoading = true;
            ErrorMessage = string.Empty;
            Events = null;

            var template = await FormTemplateService.GetByIdAsync(FormTemplateId);
            if (template is null)
            {
                ErrorMessage = "Không tìm thấy biểu mẫu vận hành.";
                return;
            }
            TemplateName = template.Name;

            var day = await OperationLogService.GetByDayAsync(template.PlantId, FormTemplateId, LogDate);
            var shift = day?.Shifts.FirstOrDefault(s => s.ShiftId == ShiftId);
            if (shift is null)
            {
                ErrorMessage = "Không tìm thấy ca.";
                return;
            }
            ShiftCode = shift.ShiftName ?? $"Ca{ShiftId}";

            var cell = shift.Values.FirstOrDefault(v =>
                v.FieldId == FieldId && v.RecordTime == RecordTime);
            if (cell is null)
            {
                ErrorMessage = "Không tìm thấy chỉ số tại mốc này.";
                return;
            }
            FieldName = cell.FieldName;
            FieldCode = cell.FieldCode;
            IsScada = cell.IsScada;
            IsEdited = cell.IsEdited;
            EditReason = cell.EditReason;

            Events = await OperationLogService.GetFieldHistoryAsync(
                FormTemplateId, ShiftId, LogDate, FieldId, RecordTime);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Lỗi tải lịch sử: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    private void OnBackToForm()
    {
        Navigation.NavigateTo(
            $"/operation-log/{FormTemplateId}/update/{ShiftId}/{RecordTimeString}");
    }

    private void OnBackToLog()
    {
        Navigation.NavigateTo($"/operation-log/{FormTemplateId}");
    }

    private static string GetEventLabel(OperationLogHistoryEvent e)
    {
        if (e.IsStatusEvent)
        {
            return e.EventType switch
            {
                OperationLogHistoryEventType.Close => "Chốt ca",
                OperationLogHistoryEventType.Reopen => "Mở lại ca",
                OperationLogHistoryEventType.Cancel => "Hủy ca",
                _ => "Sự kiện trạng thái",
            };
        }
        return (e.ValueSource ?? ValueSource.Manual) switch
        {
            ValueSource.Scada => "SCADA",
            ValueSource.Manual => "Nhập tay",
            ValueSource.Jartest => "Jartest",
            _ => "Cập nhật",
        };
    }

    private static string GetEventBadgeClass(OperationLogHistoryEvent e)
    {
        if (e.IsStatusEvent)
        {
            return e.EventType switch
            {
                OperationLogHistoryEventType.Close => "bg-success-subtle text-success",
                OperationLogHistoryEventType.Reopen => "bg-warning-subtle text-warning",
                OperationLogHistoryEventType.Cancel => "bg-danger-subtle text-danger",
                _ => "bg-secondary-subtle text-secondary",
            };
        }
        return (e.ValueSource ?? ValueSource.Manual) switch
        {
            ValueSource.Scada => "bg-info-subtle text-info",
            ValueSource.Jartest => "bg-primary-subtle text-primary",
            _ => "bg-secondary-subtle text-secondary",
        };
    }

    // ponytail: GetEventLabel/GetEventBadgeClass trùng với OperationLogHistory.razor.cs —
    // tách helper chung khi xuất hiện ở ≥ 3 chỗ.
}
