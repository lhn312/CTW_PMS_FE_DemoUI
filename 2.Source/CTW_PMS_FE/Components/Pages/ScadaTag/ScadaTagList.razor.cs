using BootstrapBlazor.Components;
using CTW_PMS_FE.Components.Components;
using CTW_PMS_FE.Models.ScadaTag;
using CTW_PMS_FE.Services.Interfaces;
using Microsoft.AspNetCore.Components.Web;

namespace CTW_PMS_FE.Components.Pages.ScadaTag;

public partial class ScadaTagList : BasePageComponent
{
    private IReadOnlyList<ScadaTagModel>? Tags { get; set; } = [];
    private ScadaTagModel? SelectedTag { get; set; }
    private Modal? DetailModal { get; set; }

    protected override async Task OnInitializedAsync()
    {
        await base.OnInitializedAsync();
        await LoadData();
    }

    protected override async Task LoadData()
    {
        try
        {
            Tags = null;
            LoadingService.IsLoading = true;
            var response = await ScadaTagService.GetAllAsync(
                Keyword,
                pageNumber: CurrentPage,
                pageSize: PageSize);
            Tags = response.Items;
            TotalItems = response.TotalCount;
            CurrentPage = response.PageIndex > 0 ? response.PageIndex : CurrentPage;
            PageSize = response.PageSize > 0 ? response.PageSize : PageSize;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error loading scada tag data");
            Tags = [];
            TotalItems = 0;
            await ToastService.Error("Không thể tải danh sách SCADA Tag.");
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
        await base.ClearFilters();
        await LoadData();
    }

    private async Task OpenDetailAsync(ScadaTagModel tag)
    {
        SelectedTag = await ScadaTagService.GetByIdAsync(tag.Id) ?? tag;
        if (DetailModal is not null)
        {
            await DetailModal.Show();
        }
    }

    private async Task CloseDetailAsync()
    {
        if (DetailModal is not null)
        {
            await DetailModal.Close();
        }

        SelectedTag = null;
    }

}
