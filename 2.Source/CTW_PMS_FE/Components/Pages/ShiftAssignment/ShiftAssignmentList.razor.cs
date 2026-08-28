using BootstrapBlazor.Components;
using CTW_PMS_FE.Components.Components;
using CTW_PMS_FE.Models.Plant;
using CTW_PMS_FE.Models.Shift;
using CTW_PMS_FE.Models.ShiftAssignment;
using Microsoft.AspNetCore.Components;

namespace CTW_PMS_FE.Components.Pages.ShiftAssignment;

public partial class ShiftAssignmentList : BasePageComponent
{
    private IReadOnlyList<PlantModel> plants = [];
    private IReadOnlyList<ShiftModel>? shifts = [];
    private IReadOnlyList<ShiftAssignmentModel> weekAssignments = [];
    private int plantId = 1;
    private int totalActiveClusters;
    private DateOnly weekStart;
    private DateOnly today;
    private static readonly string[] DayLabels = ["Thứ 2", "Thứ 3", "Thứ 4", "Thứ 5", "Thứ 6", "Thứ 7", "CN"];

    protected override async Task OnInitializedAsync()
    {
        await base.OnInitializedAsync();
        today = DateOnly.FromDateTime(DateTime.Today);
        weekStart = GetMonday(today);
        plants = await PlantService.GetPlantsAsync(isActive: true);
        await LoadWeek();
    }

    protected override Task LoadData() => LoadWeek();

    private async Task LoadWeek()
    {
        try
        {
            shifts = null;
            LoadingService.IsLoading = true;
            var weekEnd = weekStart.AddDays(6);
            shifts = await ShiftService.GetShiftsAsync(plantId: plantId, isActive: true);
            var clusters = await ClusterService.GetPlantClustersAsync(plantId: plantId, isActive: true);
            totalActiveClusters = clusters.Count;
            weekAssignments = await AssignmentService.GetWeekAssignmentsAsync(plantId, weekStart, weekEnd);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error loading week assignments");
            shifts = [];
            weekAssignments = [];
            await ToastService.Error("Không thể tải lịch phân công trực ca.");
        }
        finally
        {
            LoadingService.IsLoading = false;
        }
    }

    private async Task HandlePlantChanged()
    {
        await LoadWeek();
    }

    private async Task PrevWeek() { weekStart = weekStart.AddDays(-7); await LoadWeek(); }
    private async Task NextWeek() { weekStart = weekStart.AddDays(7); await LoadWeek(); }
    private async Task CurrentWeek() { weekStart = GetMonday(today); await LoadWeek(); }
    private ShiftAssignmentModel? GetAssignment(DateOnly date, int shiftId) =>
        weekAssignments.FirstOrDefault(a => a.AssignmentDate == date && a.ShiftId == shiftId);
    private void NavigateToForm(DateOnly date, int shiftId) =>
        NavigationManager.NavigateTo($"/shift-assignments/{date:yyyy-MM-dd}/{shiftId}");
    private static DateOnly GetMonday(DateOnly date)
    {
        var dayOfWeek = (int)date.DayOfWeek;
        return date.AddDays(-(dayOfWeek == 0 ? 6 : dayOfWeek - 1));
    }
    private string GetWeekRangeLabel() => $"{weekStart:dd/MM/yyyy} – {weekStart.AddDays(6):dd/MM/yyyy}";
    private bool IsCurrentWeek() => GetMonday(today) == weekStart;
    private int GetTotalMembers(ShiftAssignmentModel assignment) => assignment.Clusters.Sum(c => c.Members.Count);
    private int GetAssignedClusterCount(ShiftAssignmentModel assignment) => assignment.Clusters.Count(c => c.Members.Any());
    private bool IsFullyAssigned(ShiftAssignmentModel assignment) =>
        totalActiveClusters > 0 && GetAssignedClusterCount(assignment) == totalActiveClusters;

}
