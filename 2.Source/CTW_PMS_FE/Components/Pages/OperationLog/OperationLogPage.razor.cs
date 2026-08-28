using BootstrapBlazor.Components;
using CTW_PMS_FE.Components.Components;
using CTW_PMS_FE.Enums;
using CTW_PMS_FE.Models.FormTemplate;
using CTW_PMS_FE.Models.OperationLog;
using CTW_PMS_FE.Models.Plant;
using CTW_PMS_FE.Models.ShiftAssignment;
using CTW_PMS_FE.Services.Interfaces;
using Microsoft.AspNetCore.Components;

namespace CTW_PMS_FE.Components.Pages.OperationLog;

public partial class OperationLogPage : BasePageComponent
{
    [Parameter] public int FormTemplateId { get; set; }

    private FormTemplateModel? Template { get; set; }
    private IReadOnlyList<PlantModel> Plants { get; set; } = [];
    private OperationLogModel? Day { get; set; }
    private Dictionary<int, ShiftAssignmentModel?> ShiftAssignments { get; set; } = new();

    private int? SelectedPlantId { get; set; }
    private DateOnly SelectedDate { get; set; } = DateOnly.FromDateTime(DateTime.Today);

    private string SelectedDateString => SelectedDate.ToString("yyyy-MM-dd");

    private List<OperationLogShiftModel> OrderedShifts =>
        Day?.Shifts.OrderBy(s => s.StartTime).ToList() ?? new();

    private string HistoryUrl => $"/operation-log/{FormTemplateId}/history/{SelectedDateString}";

    protected override async Task OnInitializedAsync()
    {
        await base.OnInitializedAsync();
        Plants = await PlantService.GetPlantsAsync();
        if (SelectedPlantId is null && Plants.Count > 0)
            SelectedPlantId = Plants[0].Id;
    }

    protected override async Task OnParametersSetAsync()
    {
        await LoadData();
    }

    protected override async Task LoadData()
    {
        try
        {
            IsLoading = true;
            Template = await FormTemplateService.GetByIdAsync(FormTemplateId);
            if (Template is null)
            {
                await ToastService.Error("Không tìm thấy biểu mẫu vận hành.");
                return;
            }

            if (SelectedPlantId is null) SelectedPlantId = Template.PlantId;

            Day = await OperationLogService.GetByDayAsync(SelectedPlantId!.Value, FormTemplateId, SelectedDate);
            ShiftAssignments = new();

            if (Day is null) return;

            var allowedClusterId = Template.PlantClusterId;
            var assignmentTasks = Day.Shifts.Select(async shift =>
            {
                var assignment = await ShiftAssignmentService.GetAssignmentAsync(
                    SelectedPlantId.Value, SelectedDate, shift.ShiftId);
                if (assignment is not null && allowedClusterId.HasValue)
                    assignment.Clusters = assignment.Clusters
                        .Where(c => c.ClusterId == allowedClusterId.Value)
                        .ToList();
                return KeyValuePair.Create(shift.ShiftId, assignment);
            });
            ShiftAssignments = (await Task.WhenAll(assignmentTasks))
                .ToDictionary(x => x.Key, x => x.Value);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error loading operation log");
            await ToastService.Error("Không thể tải nhật ký vận hành.");
        }
        finally
        {
            IsLoading = false;
        }
    }

    private void NavigateUpdate(OperationLogShiftModel shift, DateTime recordTime)
    {
        var rt = recordTime.ToString("yyyy-MM-dd-HH-mm");
        NavigationManager.NavigateTo($"/operation-log/{FormTemplateId}/update/{shift.ShiftId}/{rt}");
    }

    private void NavigateEndShift(OperationLogShiftModel shift)
    {
        NavigationManager.NavigateTo($"/operation-log/{FormTemplateId}/end-shift/{shift.ShiftId}/{SelectedDateString}");
    }

    private void NavigateCloseShift(OperationLogShiftModel shift)
    {
        NavigationManager.NavigateTo($"/operation-log/{FormTemplateId}/close-shift/{shift.ShiftId}/{SelectedDateString}");
    }

    private void NavigateFieldHistory(int fieldId, int shiftId, DateTime recordTime)
    {
        var rt = recordTime.ToString("yyyy-MM-dd-HH-mm");
        NavigationManager.NavigateTo(
            $"/operation-log/{FormTemplateId}/history/{SelectedDateString}/field/{fieldId}/{shiftId}/{rt}");
    }
}
