using BootstrapBlazor.Components;
using CTW_PMS_FE.Components.Components;
using CTW_PMS_FE.Models.Plant;
using CTW_PMS_FE.Services.Interfaces;
using Microsoft.AspNetCore.Components.Web;

namespace CTW_PMS_FE.Components.Pages.Plant;

public partial class PlantList : BasePageComponent
{
    private IReadOnlyList<PlantModel>? Plants { get; set; } = [];
    private int statusId = -1;

    protected override async Task OnInitializedAsync()
    {
        await base.OnInitializedAsync();
        try
        {
            LoadingService.IsLoading = true;
            await LoadData();
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error initializing plant list");
            await ToastService.Error("Không thể tải thông tin nhà máy.");
        }
        finally
        {
            LoadingService.IsLoading = false;
        }
    }

    protected override async Task LoadData()
    {
        try
        {
            LoadingService.IsLoading = true;
            var response = await PlantService.GetAllAsync(
                Keyword,
                statusId: statusId,
                pageIndex: CurrentPage,
                pageSize: PageSize);
            Plants = response.Items;
            TotalItems = response.TotalCount;
            CurrentPage = response.PageIndex > 0 ? response.PageIndex : CurrentPage;
            PageSize = response.PageSize > 0 ? response.PageSize : PageSize;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error loading plant data");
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

    private void NavigateToCreate() => NavigationManager.NavigateTo("/plants/create");
    private void NavigateToEdit(int id) => NavigationManager.NavigateTo($"/plants/edit/{id}");

    private async Task DeletePlant(int id)
    {
        try
        {
            if (await JSRuntime.InvokeAsync<bool>("confirm", new[] { "Bạn có chắc chắn muốn xóa nhà máy này?" }))
            {
                var result = await PlantService.DeleteAsync(id);
                if (result == null || !result.IsSucceeded)
                {
                    await ToastService.Error(result?.Message ?? "Không thể xóa nhà máy.");
                    return;
                }

                await ToastService.Success(result.Message ?? "Xóa nhà máy thành công.");
                await LoadData();
            }
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error deleting plant");
            await ToastService.Error("Không thể xóa nhà máy.");
        }
    }
}
