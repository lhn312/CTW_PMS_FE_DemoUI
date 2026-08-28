using BootstrapBlazor.Components;
using CTW_PMS_FE.Components.Components;
using CTW_PMS_FE.Models.Plant;
using CTW_PMS_FE.Models.PlantCluster;
using CTW_PMS_FE.Services.Interfaces;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace CTW_PMS_FE.Components.Pages.PlantCluster;

public partial class PlantClusterList : BasePageComponent
{
    private IReadOnlyList<PlantClusterModel>? PlantClusters { get; set; } = [];
    private IReadOnlyList<PlantModel> Plants { get; set; } = [];
    private int? SelectedPlantId { get; set; } = 1;
    private int statusId = -1;

    protected override async Task OnInitializedAsync()
    {
        await base.OnInitializedAsync();
        try
        {
            LoadingService.IsLoading = true;
            await Task.WhenAll(LoadPlants(), LoadData());
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error initializing plant cluster list");
            await ToastService.Error("Không thể tải thông tin cụm nhà máy.");
        }
        finally
        {
            LoadingService.IsLoading = false;
        }
    }

    private async Task LoadPlants()
    {
        Plants = await PlantService.GetPlantsAsync(isActive: true);
    }

    protected override async Task LoadData()
    {
        try
        {
            LoadingService.IsLoading = true;
            var response = await PlantClusterService.GetAllAsync(
                Keyword,
                plantId: SelectedPlantId,
                statusId: statusId,
                pageIndex: CurrentPage,
                pageSize: PageSize);
            PlantClusters = response.Items;
            TotalItems = response.TotalCount;
            CurrentPage = response.PageIndex > 0 ? response.PageIndex : CurrentPage;
            PageSize = response.PageSize > 0 ? response.PageSize : PageSize;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error loading plant cluster data");
        }
        finally
        {
            LoadingService.IsLoading = false;
        }
    }

    private async Task HandleSearch()
    {
        CurrentPage = 1;
        await LoadData();
    }

    private async Task OnKeyPress(KeyboardEventArgs e)
    {
        if (e.Key == "Enter")
            await HandleSearch();
    }

    protected override async Task ClearFilters()
    {
        statusId = -1;
        await base.ClearFilters();
        await LoadData();
    }

    private void NavigateToCreate() => NavigationManager.NavigateTo("/plant-clusters/create");
    private void NavigateToEdit(int id) => NavigationManager.NavigateTo($"/plant-clusters/edit/{id}");

    private async Task DeletePlantCluster(int id)
    {
        try
        {
            if (await JSRuntime.InvokeAsync<bool>("confirm", new[] { "Bạn có chắc chắn muốn xóa cụm nhà máy này?" }))
            {
                var result = await PlantClusterService.DeleteAsync(id);
                if (result == null || !result.IsSucceeded)
                {
                    await ToastService.Error(result?.Message ?? "Không thể xóa cụm nhà máy.");
                    return;
                }

                await ToastService.Success(result.Message ?? "Xóa cụm nhà máy thành công.");
                await LoadData();
            }
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error deleting plant cluster");
            await ToastService.Error("Không thể xóa cụm nhà máy.");
        }
    }
}
