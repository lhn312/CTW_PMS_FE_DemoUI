using CTW_PMS_FE.Components.Components;
using Microsoft.AspNetCore.Components;

namespace CTW_PMS_FE.Components.Pages.OperationLog;

public partial class OperationLogCloseShift : BasePageComponent
{
    [Parameter] public int FormTemplateId { get; set; }
    [Parameter] public int ShiftId { get; set; }
    [Parameter] public string DateString { get; set; } = string.Empty;

    private DateOnly LogDate;
    private int PlantId;
    private string TemplateName = string.Empty;
    private string ShiftCode = string.Empty;
    private string DienBien = string.Empty;
    private string BanGiao = string.Empty;
    private string? Success;
    private int? PlantClusterId;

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

            var template = await FormTemplateService.GetByIdAsync(FormTemplateId);
            if (template is null)
            {
                ErrorMessage = "Không tìm thấy biểu mẫu vận hành.";
                return;
            }
            TemplateName = template.Name;
            PlantId = template.PlantId;
            PlantClusterId = template.PlantClusterId;

            var day = await OperationLogService.GetByDayAsync(PlantId, FormTemplateId, LogDate);
            var shift = day?.Shifts.FirstOrDefault(s => s.ShiftId == ShiftId);
            if (shift is null)
            {
                ErrorMessage = "Không tìm thấy ca.";
                return;
            }

            ShiftCode = shift.ShiftCode ?? $"Ca{ShiftId}";
            DienBien = shift.ShiftEvent ?? string.Empty;
            BanGiao = shift.HandoverContent ?? string.Empty;

            ErrorMessage = await GetClosePermissionError() ?? string.Empty;
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Lỗi tải dữ liệu: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task OnConfirm()
    {
        if (string.IsNullOrEmpty(ShiftCode)) return;

        ErrorMessage = string.Empty;
        Success = null;

        try
        {
            IsLoading = true;
            var permissionError = await GetClosePermissionError();
            if (permissionError is not null)
            {
                ErrorMessage = permissionError;
                return;
            }

            var actor = await UserService.GetUserNameAsync();

            var (infoOk, infoMsg) = await OperationLogService.UpdateShiftInfoAsync(
                PlantId, FormTemplateId, ShiftId, LogDate,
                DienBien, BanGiao, actor);
            if (!infoOk)
            {
                ErrorMessage = infoMsg;
                return;
            }

            var (closeOk, closeMsg) = await OperationLogService.CloseShiftAsync(
                PlantId, FormTemplateId, ShiftId, LogDate, actor);
            if (!closeOk)
            {
                ErrorMessage = closeMsg;
                return;
            }

            Success = "Đã chốt ca.";
            await Task.Delay(800);
            Navigation.NavigateTo($"/operation-log/{FormTemplateId}");
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Lỗi chốt ca: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    private async Task<string?> GetClosePermissionError()
    {
        var assignment = await ShiftAssignmentService.GetAssignmentAsync(PlantId, LogDate, ShiftId);
        if (assignment is null)
            return "Ca này chưa có phân công trực ca nên chưa thể chốt.";

        var assignedClusters = PlantClusterId.HasValue
            ? assignment.Clusters.Where(x => x.ClusterId == PlantClusterId.Value).ToList()
            : assignment.Clusters.ToList();

        if (assignedClusters.Count == 0)
            return "Không tìm thấy phân công cho cụm của biểu mẫu này.";

        return null;
    }

    private void OnBack()
    {
        Navigation.NavigateTo($"/operation-log/{FormTemplateId}");
    }
}
