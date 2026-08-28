using BootstrapBlazor.Components;
using CTW_PMS_FE.Components.Components;
using CTW_PMS_FE.Models.Plant;
using CTW_PMS_FE.Models.Shift;
using CTW_PMS_FE.Services.Interfaces;
using Microsoft.AspNetCore.Components.Web;

namespace CTW_PMS_FE.Components.Pages.Shift;

public partial class ShiftList : BasePageComponent
{
    private IReadOnlyList<ShiftModel>? Shifts { get; set; } = [];
    private IReadOnlyList<PlantModel> Plants = [];
    private int? PlantFilter = 1;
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
            Logger.LogError(ex, "Error initializing shift list");
            await ToastService.Error("Không thể tải thông tin nhà máy.");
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
            var response = await ShiftService.GetAllAsync(
                Keyword,
                plantId: PlantFilter,
                statusId: statusId,
                pageIndex: CurrentPage,
                pageSize: PageSize);
            Shifts = response.Items;
            TotalItems = response.TotalCount;
            CurrentPage = response.PageIndex > 0 ? response.PageIndex : CurrentPage;
            PageSize = response.PageSize > 0 ? response.PageSize : PageSize;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error loading shift data");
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

    private void NavigateToCreate() => NavigationManager.NavigateTo("/shifts/create");
    private void NavigateToEdit(int id) => NavigationManager.NavigateTo($"/shifts/edit/{id}");

    private async Task DeleteShift(int id)
    {
        try
        {
            if (await JSRuntime.InvokeAsync<bool>("confirm", new[] { "Bạn có chắc chắn muốn xóa ca trực này?" }))
            {
                var result = await ShiftService.DeleteAsync(id);
                if (result == null || !result.IsSucceeded)
                {
                    await ToastService.Error(result?.Message ?? "Không thể xóa ca trực.");
                    return;
                }

                await ToastService.Success(result.Message ?? "Xóa ca trực thành công.");
                await LoadData();
            }
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error deleting shift");
            await ToastService.Error("Không thể xóa ca trực.");
        }
    }

    private static string FormatTime(ShiftModel shift) =>
        $"{shift.StartTime:HH:mm} - {shift.EndTime:HH:mm}" +
        (shift.EndTime < shift.StartTime ? " (+1 ngày)" : string.Empty);
}
