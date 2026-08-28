using CTW_PMS_FE.Components.Components;
using CTW_PMS_FE.Enums;
using CTW_PMS_FE.Models.OperationLog;
using Microsoft.AspNetCore.Components;

namespace CTW_PMS_FE.Components.Pages.OperationLog;

public partial class OperationLogHistory : BasePageComponent
{
    [Parameter] public int FormTemplateId { get; set; }
    [Parameter] public string DateString { get; set; } = string.Empty;

    private DateOnly LogDate;
    private int PlantId;
    private string TemplateName = string.Empty;
    private IReadOnlyList<OperationLogHistoryEvent>? Events;

    protected override async Task OnInitializedAsync()
    {
        if (!DateOnly.TryParse(DateString, out var d))
        {
            ErrorMessage = "Ngày không hợp lệ.";
            return;
        }
        LogDate = d;
        await LoadData();
    }

    protected override async Task LoadData()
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
            PlantId = template.PlantId;

            Events = await OperationLogService.GetDayHistoryAsync(PlantId, FormTemplateId, LogDate);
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

    private void OnBack()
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
            _ => "bg-secondary-subtle text-secondary",
        };
    }
}
