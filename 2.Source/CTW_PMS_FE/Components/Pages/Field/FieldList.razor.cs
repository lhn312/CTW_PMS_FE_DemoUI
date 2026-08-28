using BootstrapBlazor.Components;
using CTW_PMS_FE.Components.Components;
using CTW_PMS_FE.Enums;
using CTW_PMS_FE.Models.Field;
using CTW_PMS_FE.Models.FieldGroup;
using CTW_PMS_FE.Services.Interfaces;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace CTW_PMS_FE.Components.Pages.Field;

public partial class FieldList : BasePageComponent
{
    private IReadOnlyList<FieldModel>? Fields { get; set; } = [];
    private IReadOnlyList<FieldGroupModel> FieldGroups { get; set; } = [];

    private int? SelectedFieldGroupId;
    private FieldScope? SelectedFieldScope;
    private int statusId = -1;

    private FieldImportModal? _importModal;
    private bool _showImport;


    protected override async Task OnInitializedAsync()
    {
        await base.OnInitializedAsync();
        FieldGroups = await FieldGroupService.GetFieldGroupsAsync(isActive: true);
        await LoadData();
    }

    protected override async Task LoadData()
    {
        try
        {
            Fields = null;
            LoadingService.IsLoading = true;
            var response = await FieldService.GetAllAsync(
                Keyword,
                SelectedFieldGroupId,
                SelectedFieldScope,
                isActive: statusId switch { 1 => true, 0 => false, _ => null },
                pageNumber: CurrentPage,
                pageSize: PageSize);
            Fields = response.Items;
            TotalItems = response.TotalCount;
            CurrentPage = response.PageIndex > 0 ? response.PageIndex : CurrentPage;
            PageSize = response.PageSize > 0 ? response.PageSize : PageSize;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error loading field data");
            Fields = [];
            TotalItems = 0;
            await ToastService.Error("Không thể tải danh sách chỉ số.");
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
        SelectedFieldGroupId = null;
        SelectedFieldScope = null;
        statusId = -1;
        await base.ClearFilters();
        await LoadData();
    }

    private void NavigateToCreate() => NavigationManager.NavigateTo("/fields/create");

    private void NavigateToEdit(int id) => NavigationManager.NavigateTo($"/fields/edit/{id}");

    private async Task DeleteField(int id)
    {
        if (await JSRuntime.InvokeAsync<bool>("confirm", new[] { "Bạn có chắc chắn muốn xóa chỉ số này?" }))
        {
            var result = await FieldService.DeleteAsync(id);
            if (result == null || !result.IsSucceeded)
            {
                await ToastService.Error(result?.Message ?? "Không thể xóa chỉ số.");
                return;
            }
            await ToastService.Success(result.Message ?? "Xóa chỉ số thành công.");
            await LoadData();
        }
    }

    private static string GetDataTypeLabel(FieldDataType type) => type switch
    {
        FieldDataType.Number => "Số",
        FieldDataType.Text => "Văn bản",
        FieldDataType.Boolean => "Có/Không",
        _ => type.ToString()
    };

    private static string GetDataSourceLabel(FieldModel item) =>
        !string.IsNullOrWhiteSpace(item.ScadaTagKey) ? "SCADA" : "Nhập thủ công";

    private static string GetDataSourceBadgeClass(FieldModel item) =>
        !string.IsNullOrWhiteSpace(item.ScadaTagKey) ? "bg-info-subtle text-info" : "bg-secondary-subtle text-secondary";

    private async Task OpenImportAsync()
    {
        _showImport = true;
        if (_importModal is not null)
        {
            await _importModal.OpenAsync();
        }
    }

    private async Task OnImportedAsync()
    {
        CurrentPage = 1;
        await LoadData();
    }
}
