using BootstrapBlazor.Components;
using CTW_PMS_FE.Components.Components;
using CTW_PMS_FE.Enums;
using CTW_PMS_FE.Models.Jartest;
using CTW_PMS_FE.Models.Plant;
using CTW_PMS_FE.Models.PlantCluster;
using CTW_PMS_FE.Services.Interfaces;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace CTW_PMS_FE.Components.Pages.Jartest;

public partial class JartestList : BasePageComponent
{
    private List<JartestListItem>? all;
    private List<JartestListItem>? Items;
    private IReadOnlyList<PlantModel> Plants { get; set; } = [];
    private IReadOnlyList<PlantClusterModel> AllClusters { get; set; } = [];

    private int? SelectedPlantId { get; set; } = 1;
    private int? SelectedClusterId { get; set; }
    private int statusId = -1;
    private DateOnly? LogDate { get; set; }

    private IReadOnlyList<PlantClusterModel> AvailableClusters =>
        SelectedPlantId.HasValue
            ? AllClusters.Where(c => c.PlantId == SelectedPlantId.Value).ToList()
            : AllClusters;


    protected override async Task OnInitializedAsync()
    {
        await base.OnInitializedAsync();
        Plants = await PlantService.GetPlantsAsync(isActive: true);
        AllClusters = await PlantClusterService.GetPlantClustersAsync(isActive: null);
        await LoadData();
    }

    protected override async Task LoadData()
    {
        try
        {
            LoadingService.IsLoading = true;
            var response = await JartestService.GetJartestsAsync(
                search: Keyword,
                logDate: LogDate,
                plantId: SelectedPlantId,
                clusterId: SelectedClusterId,
                status: statusId > 0 ? (JartestStatus)statusId : null);

            all = response.Select(j => new JartestListItem
            {
                Id = j.Id,
                Code = j.Code,
                LogDate = j.LogDate,
                ShiftId = j.ShiftId,
                ShiftName = j.ShiftName,
                RecordTime = j.RecordTime,
                JartestTemplateName = j.JartestTemplateName,
                ClusterName = j.ClusterName,
                PerformedByName = j.PerformedByName,
                Status = j.Status,
                SyncStatus = j.SyncStatus,
            }).ToList();

            Items = all.Skip((CurrentPage - 1) * PageSize).Take(PageSize).ToList();
            TotalItems = all.Count;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error loading jartest list");
        }
        finally
        {
            LoadingService.IsLoading = false;
        }
    }

    private async Task HandleSearch() { CurrentPage = 1; await LoadData(); }
    private async Task OnKeyPress(KeyboardEventArgs e) { if (e.Key == "Enter") await HandleSearch(); }

    private async Task HandlePlantChanged()
    {
        SelectedClusterId = null;
        await HandleSearch();
    }

    protected override async Task ClearFilters()
    {
        SelectedClusterId = null;
        statusId = -1;
        LogDate = null;
        await base.ClearFilters();
        await LoadData();
    }

    private async Task ResyncAsync(int id)
    {
        try
        {
            LoadingService.IsLoading = true;
            var actor = await UserService.GetUserNameAsync() ?? "system";
            var result = await JartestService.SyncToOperationLogAsync(id, actor);
            if (result.Success)
                await ToastService.Success(result.Message);
            else
                await ToastService.Error(result.Message);
            await LoadData();
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error resyncing jartest");
            await ToastService.Error("Không thể đồng bộ lại phiếu Jartest.");
        }
        finally
        {
            LoadingService.IsLoading = false;
        }
    }

    private void NavigateToCreate() => NavigationManager.NavigateTo("/jartests/create");
    private void NavigateToEdit(int id) => NavigationManager.NavigateTo($"/jartests/edit/{id}");

    private async Task DeleteJartest(int id)
    {
        if (!await JSRuntime.InvokeAsync<bool>("confirm", new[] { "Bạn có chắc chắn muốn xóa phiếu Jartest này?" })) return;
        var result = await JartestService.DeleteAsync(id);
        if (!result.IsSucceeded) { await ToastService.Error(result.Message); return; }
        await ToastService.Success(result.Message);
        await LoadData();
    }
}
