using BootstrapBlazor.Components;
using CTW_PMS_FE.Components.Components;
using CTW_PMS_FE.Models.PlantCluster;
using CTW_PMS_FE.Models.Shift;
using CTW_PMS_FE.Models.ShiftAssignment;
using CTW_PMS_FE.Models.Team;
using Microsoft.AspNetCore.Components;

namespace CTW_PMS_FE.Components.Pages.ShiftAssignment;

public partial class ShiftAssignmentForm : BasePageComponent
{
    [Parameter] public string DateStr { get; set; } = string.Empty;
    [Parameter] public int ShiftId { get; set; }
    private DateOnly date;
    private int plantId;
    private string plantName = string.Empty;
    private IReadOnlyList<ShiftModel> shifts = [];
    private IReadOnlyList<PlantClusterModel> clusters = [];
    private IReadOnlyList<TeamModel> teams = [];
    private int activeShiftId;
    private ShiftAssignmentModel? currentAssignment;
    private bool referenceDataLoaded;
    private readonly Dictionary<int, string> clusterValidationErrors = [];

    protected override async Task OnInitializedAsync()
    {
        await base.OnInitializedAsync();
        var plants = await PlantService.GetPlantsAsync();
        if (plants.Any())
        {
            plantId = plants[0].Id;
            plantName = plants[0].Name;
        }
        shifts = await ShiftService.GetShiftsAsync(plantId: plantId, isActive: true);
        clusters = await ClusterService.GetPlantClustersAsync(plantId: plantId, isActive: true);
        teams = await TeamService.GetTeamsAsync(plantId: plantId, isActive: true);
        referenceDataLoaded = true;
        await LoadFromParametersAsync();
    }

    protected override async Task OnParametersSetAsync()
    {
        if (referenceDataLoaded) await LoadFromParametersAsync();
    }

    protected override Task LoadData() => LoadShiftData(activeShiftId);

    private async Task LoadFromParametersAsync()
    {
        date = DateOnly.TryParseExact(DateStr, "yyyy-MM-dd", out var parsedDate)
            ? parsedDate : DateOnly.FromDateTime(DateTime.Today);
        activeShiftId = ShiftId == 0 ? shifts.FirstOrDefault()?.Id ?? 0 : ShiftId;
        await LoadShiftData(activeShiftId);
    }

    private async Task LoadShiftData(int shiftId)
    {
        try
        {
            LoadingService.IsLoading = true;
            currentAssignment = null;
            ErrorMessage = string.Empty;
            clusterValidationErrors.Clear();
            var existing = await AssignmentService.GetAssignmentAsync(plantId, date, shiftId);
            var shift = shifts.FirstOrDefault(s => s.Id == shiftId);
            currentAssignment = existing ?? new ShiftAssignmentModel
            {
                PlantId = plantId, PlantName = plantName, AssignmentDate = date, ShiftId = shiftId,
                ShiftCode = shift?.Code ?? string.Empty, ShiftName = shift?.Name ?? string.Empty
            };
            currentAssignment.Clusters = clusters.Select(cluster =>
                currentAssignment.Clusters.FirstOrDefault(x => x.ClusterId == cluster.Id)
                ?? new ShiftAssignmentClusterModel { ClusterId = cluster.Id, ClusterName = cluster.Name }).ToList();
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error loading shift assignment data");
            await ToastService.Error("Không thể tải thông tin phân công trực ca.");
        }
        finally
        {
            LoadingService.IsLoading = false;
        }
    }

    private void OnClusterChanged(ShiftAssignmentClusterModel updated)
    {
        if (currentAssignment is null) return;
        var index = currentAssignment.Clusters.FindIndex(c => c.ClusterId == updated.ClusterId);
        if (index >= 0) currentAssignment.Clusters[index] = updated;
        clusterValidationErrors.Remove(updated.ClusterId);
    }
    private string? ValidateAssignment()
    {
        if (currentAssignment is null) return "Không tìm thấy thông tin phân công trực ca.";
        clusterValidationErrors.Clear();
        foreach (var cluster in currentAssignment.Clusters.Where(c => c.Members.Any()))
        {
            if (cluster.Members.GroupBy(m => m.UserId).Any(g => g.Count() > 1))
                clusterValidationErrors[cluster.ClusterId] = "Có nhân viên bị trùng.";
            else if (string.IsNullOrEmpty(cluster.LeaderUserId))
                clusterValidationErrors[cluster.ClusterId] = "Bắt buộc chọn Trưởng ca.";
            else if (!cluster.Members.Any(m => m.UserId == cluster.LeaderUserId))
                clusterValidationErrors[cluster.ClusterId] = "Trưởng ca phải thuộc danh sách nhân viên.";
        }
        return clusterValidationErrors.Count > 0 ? "Vui lòng kiểm tra thông tin tại các cụm được đánh dấu." : null;
    }
    private async Task Save()
    {
        if (currentAssignment is null) return;
        ErrorMessage = ValidateAssignment() ?? string.Empty;
        if (!string.IsNullOrWhiteSpace(ErrorMessage)) { await ToastService.Error(ErrorMessage); return; }
        try
        {
            LoadingService.IsLoading = true;
            var (success, message) = await AssignmentService.SaveAssignmentAsync(currentAssignment);
            if (!success) { await ToastService.Error(message); return; }
            await ToastService.Success(message);
            GoBack();
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error saving shift assignment");
            await ToastService.Error("Lỗi khi lưu phân công.");
        }
        finally { LoadingService.IsLoading = false; }
    }
    private void GoBack() => NavigationManager.NavigateTo("/shift-assignments");
    private string GetShiftLabel(ShiftModel shift) => $"{shift.Name} ({shift.StartTime:HH\\:mm} - {shift.EndTime:HH\\:mm})";
    private IReadOnlyList<TeamModel> GetTeamsForPlant() => teams;
    private async Task OnShiftTabChanged(int newShiftId)
    {
        if (activeShiftId == newShiftId) return;
        activeShiftId = newShiftId;
        await LoadShiftData(newShiftId);
    }
}
