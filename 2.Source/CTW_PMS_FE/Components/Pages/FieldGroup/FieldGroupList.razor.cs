using BootstrapBlazor.Components;
using CTW_PMS_FE.Components.Components;
using CTW_PMS_FE.Models.FieldGroup;
using CTW_PMS_FE.Services.Interfaces;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace CTW_PMS_FE.Components.Pages.FieldGroup;

public partial class FieldGroupList : BasePageComponent
{
    private IReadOnlyList<FieldGroupModel>? FieldGroups { get; set; } = [];
    private int statusId = -1;

    protected override async Task OnInitializedAsync()
    {
        await base.OnInitializedAsync();
        await LoadData();
    }

    protected override async Task LoadData()
    {
        try
        {
            FieldGroups = null;
            LoadingService.IsLoading = true;
            var response = await FieldGroupService.GetAllAsync(
                Keyword,
                isActive: statusId switch { 1 => true, 0 => false, _ => null },
                pageNumber: CurrentPage,
                pageSize: PageSize);
            FieldGroups = response.Items;
            TotalItems = response.TotalCount;
            CurrentPage = response.PageIndex > 0 ? response.PageIndex : CurrentPage;
            PageSize = response.PageSize > 0 ? response.PageSize : PageSize;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error loading field group data");
            FieldGroups = [];
            TotalItems = 0;
            await ToastService.Error("Không thể tải danh sách nhóm chỉ số.");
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
        {
            await HandleSearch();
        }
    }

    protected override async Task ClearFilters()
    {
        statusId = -1;
        await base.ClearFilters();
        await LoadData();
    }

    private void NavigateToCreate() => NavigationManager.NavigateTo("/field-groups/create");

    private void NavigateToEdit(int id) => NavigationManager.NavigateTo($"/field-groups/edit/{id}");

    private async Task DeleteFieldGroup(int id)
    {
        if (await JSRuntime.InvokeAsync<bool>("confirm", new[] { "Bạn có chắc chắn muốn xóa nhóm chỉ số này?" }))
        {
            var result = await FieldGroupService.DeleteAsync(id);
            if (result == null || !result.IsSucceeded)
            {
                await ToastService.Error(result?.Message ?? "Không thể xóa nhóm chỉ số.");
                return;
            }
            await ToastService.Success(result.Message ?? "Xóa nhóm chỉ số thành công.");
            await LoadData();
        }
    }
}
