using BootstrapBlazor.Components;
using CTW_PMS_FE.Components.Components;
using CTW_PMS_FE.Enums;
using CTW_PMS_FE.Models.Field;
using CTW_PMS_FE.Models.FormTemplate;
using CTW_PMS_FE.Models.Plant;
using CTW_PMS_FE.Services.Interfaces;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace CTW_PMS_FE.Components.Pages.FormTemplate;

public partial class FormTemplateList : BasePageComponent
{
    private List<FormTemplateListItem>? all;
    private List<FormTemplateListItem>? Templates;
    private IReadOnlyList<PlantModel> Plants { get; set; } = [];
    private Dictionary<int, string> PlantNames { get; set; } = new();
    private int? SelectedPlantId { get; set; } = 1;
    private int statusId = -1;

    protected override async Task OnInitializedAsync()
    {
        await base.OnInitializedAsync();
        Plants = await PlantService.GetPlantsAsync(isActive: true);
        PlantNames = Plants.ToDictionary(p => p.Id, p => p.Name);
        await LoadData();
    }

    protected override async Task LoadData()
    {
        try
        {
            LoadingService.IsLoading = true;
            var response = await FormTemplateService.GetFormTemplatesAsync(
                search: Keyword, plantId: SelectedPlantId,
                isActive: statusId switch { 1 => true, 0 => false, _ => null });

            var fieldCounts = await BuildFieldCountsAsync(response.Select(t => t.Id));

            all = response.Select(t => new FormTemplateListItem
            {
                Id = t.Id,
                PlantId = t.PlantId,
                PlantName = string.IsNullOrEmpty(t.PlantName) && PlantNames.TryGetValue(t.PlantId, out var n) ? n : t.PlantName,
                Code = t.Code,
                Name = t.Name,
                DisplayOrder = t.DisplayOrder,
                IsActive = t.IsActive,
                InShiftCount = fieldCounts.TryGetValue((t.Id, FieldScope.InShift), out var inC) ? inC : 0,
                EndShiftCount = fieldCounts.TryGetValue((t.Id, FieldScope.EndShift), out var endC) ? endC : 0
            }).ToList();

            Templates = all.Skip((CurrentPage - 1) * PageSize).Take(PageSize).ToList();
            TotalItems = all.Count;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error loading form template data");
        }
        finally
        {
            LoadingService.IsLoading = false;
        }
    }

    private async Task<Dictionary<(int, FieldScope), int>> BuildFieldCountsAsync(IEnumerable<int> templateIds)
    {
        var result = new Dictionary<(int, FieldScope), int>();
        foreach (var id in templateIds)
        {
            var fields = await FormTemplateService.GetFormFieldsAsync(id);
            result[(id, FieldScope.InShift)] = fields.Count(f => f.FieldScope == FieldScope.InShift);
            result[(id, FieldScope.EndShift)] = fields.Count(f => f.FieldScope == FieldScope.EndShift);
        }
        return result;
    }

    private async Task HandleSearch() { CurrentPage = 1; await LoadData(); }

    protected override async Task ClearFilters()
    {
        statusId = -1;
        await base.ClearFilters();
        await LoadData();
    }

    private async Task OnKeyPress(KeyboardEventArgs e) { if (e.Key == "Enter") await HandleSearch(); }

    private void NavigateToCreate()
    {
        var plantQuery = SelectedPlantId.HasValue ? $"?plantId={SelectedPlantId.Value}" : string.Empty;
        NavigationManager.NavigateTo($"/forms/create{plantQuery}");
    }

    private void NavigateToEdit(int id) => NavigationManager.NavigateTo($"/forms/edit/{id}");

    private async Task DeleteTemplate(int id)
    {
        if (!await JSRuntime.InvokeAsync<bool>("confirm", new[] { "Bạn có chắc chắn muốn xóa biểu mẫu này?" })) return;
        var result = await FormTemplateService.DeleteAsync(id);
        if (!result.IsSucceeded) { await ToastService.Error(result.Message); return; }
        await ToastService.Success(result.Message);
        await LoadData();
    }

}
