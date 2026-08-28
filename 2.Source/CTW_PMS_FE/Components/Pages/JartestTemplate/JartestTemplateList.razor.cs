using BootstrapBlazor.Components;
using CTW_PMS_FE.Components.Components;
using CTW_PMS_FE.Models.JartestTemplate;
using CTW_PMS_FE.Models.Plant;
using CTW_PMS_FE.Models.PlantCluster;
using CTW_PMS_FE.Services.Interfaces;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace CTW_PMS_FE.Components.Pages.JartestTemplate;

public partial class JartestTemplateList : BasePageComponent
{
    private List<JartestTemplateListItem>? all;
    private List<JartestTemplateListItem>? Templates;
    private IReadOnlyList<PlantModel> Plants { get; set; } = [];
    private IReadOnlyList<PlantClusterModel> AllClusters { get; set; } = [];
    private Dictionary<int, string> PlantNames { get; set; } = new();
    private Dictionary<int, string> ClusterNames { get; set; } = new();

    private int? SelectedPlantId { get; set; } = 1;
    private int? SelectedClusterId { get; set; }
    private int statusId = -1;

    private IEnumerable<PlantClusterModel> AvailableClusters =>
        SelectedPlantId.HasValue
            ? AllClusters.Where(c => c.PlantId == SelectedPlantId.Value && c.IsActive).OrderBy(c => c.Code)
            : Enumerable.Empty<PlantClusterModel>();

    protected override async Task OnInitializedAsync()
    {
        await base.OnInitializedAsync();
        Plants = await PlantService.GetPlantsAsync(isActive: true);
        AllClusters = await PlantClusterService.GetPlantClustersAsync(isActive: null);
        PlantNames = Plants.ToDictionary(p => p.Id, p => p.Name);
        ClusterNames = AllClusters.ToDictionary(c => c.Id, c => c.Name);
        await LoadData();
    }

    protected override async Task LoadData()
    {
        try
        {
            LoadingService.IsLoading = true;
            var response = await JartestTemplateService.GetJartestTemplatesAsync(
                search: Keyword,
                plantId: SelectedPlantId,
                clusterId: SelectedClusterId,
                isActive: statusId switch { 1 => true, 0 => false, _ => null });

            var fieldCounts = await BuildFieldCountsAsync(response.Select(t => t.Id));

            all = response.Select(t => new JartestTemplateListItem
            {
                Id = t.Id,
                PlantId = t.PlantId,
                PlantName = string.IsNullOrEmpty(t.PlantName) && PlantNames.TryGetValue(t.PlantId, out var pn) ? pn : t.PlantName,
                ClusterId = t.ClusterId,
                ClusterName = t.ClusterName is not null && !string.IsNullOrEmpty(t.ClusterName)
                    ? t.ClusterName
                    : (t.ClusterId.HasValue && ClusterNames.TryGetValue(t.ClusterId.Value, out var cn) ? cn : null),
                Code = t.Code,
                Name = t.Name,
                FieldCount = fieldCounts.TryGetValue(t.Id, out var c) ? c : 0,
                DisplayOrder = t.DisplayOrder,
                IsActive = t.IsActive
            }).ToList();

            Templates = all.Skip((CurrentPage - 1) * PageSize).Take(PageSize).ToList();
            TotalItems = all.Count;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error loading jartest template data");
        }
        finally
        {
            LoadingService.IsLoading = false;
        }
    }

    private async Task<Dictionary<int, int>> BuildFieldCountsAsync(IEnumerable<int> templateIds)
    {
        var result = new Dictionary<int, int>();
        foreach (var id in templateIds)
        {
            var fields = await JartestTemplateService.GetFieldsAsync(id);
            result[id] = fields.Count;
        }
        return result;
    }

    private async Task HandleSearch() { CurrentPage = 1; await LoadData(); }

    private async Task HandlePlantChanged()
    {
        SelectedClusterId = null;
        await HandleSearch();
    }

    protected override async Task ClearFilters()
    {
        SelectedClusterId = null;
        statusId = -1;
        await base.ClearFilters();
        await LoadData();
    }

    private async Task OnKeyPress(KeyboardEventArgs e) { if (e.Key == "Enter") await HandleSearch(); }

    private void NavigateToCreate()
    {
        var plantQuery = SelectedPlantId.HasValue ? $"?plantId={SelectedPlantId.Value}" : string.Empty;
        NavigationManager.NavigateTo($"/jartest-templates/create{plantQuery}");
    }

    private void NavigateToEdit(int id) => NavigationManager.NavigateTo($"/jartest-templates/edit/{id}");

    private async Task DeleteTemplate(int id)
    {
        if (!await JSRuntime.InvokeAsync<bool>("confirm", new[] { "Bạn có chắc chắn muốn xóa biểu mẫu Jartest này?" })) return;
        var result = await JartestTemplateService.DeleteAsync(id);
        if (!result.IsSucceeded) { await ToastService.Error(result.Message); return; }
        await ToastService.Success(result.Message);
        await LoadData();
    }
}
