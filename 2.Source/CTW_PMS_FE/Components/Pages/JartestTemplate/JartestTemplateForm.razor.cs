using BootstrapBlazor.Components;
using CTW_PMS_FE.Components.Components;
using CTW_PMS_FE.Enums;
using CTW_PMS_FE.Models.Field;
using CTW_PMS_FE.Models.JartestTemplate;
using CTW_PMS_FE.Models.Plant;
using CTW_PMS_FE.Models.PlantCluster;
using CTW_PMS_FE.Services.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace CTW_PMS_FE.Components.Pages.JartestTemplate;

public partial class JartestTemplateForm : BasePageComponent
{
    [Parameter] public int? Id { get; set; }

    [SupplyParameterFromQuery(Name = "plantId")]
    public int? QueryPlantId { get; set; }

    private JartestTemplateModel? Template;
    private IReadOnlyList<PlantModel> Plants { get; set; } = [];
    private Dictionary<int, string> PlantNames { get; set; } = new();
    private IReadOnlyList<FieldModel> AllFields { get; set; } = [];
    private IReadOnlyList<PlantClusterModel> AllClusters { get; set; } = [];
    private Dictionary<int, string> ClusterNames { get; set; } = new();

    private List<SelectedJartestField> SelectedFields { get; set; } = new();

    private string SearchText { get; set; } = string.Empty;
    private bool DropdownVisible { get; set; } = false;
    private ElementReference InputRef;

    private FluentValidation.Results.ValidationResult? validationResult;

    // Field catalogue chỉ tải FieldScope = InShift.
    private IEnumerable<FieldModel> Catalogue =>
        AllFields.Where(f => f.FieldScope == FieldScope.InShift && f.IsActive);

    private IEnumerable<FieldModel> FilteredFields =>
        Catalogue
            .Where(f => !SelectedFields.Any(s => s.FieldId == f.Id))
            .Where(f => string.IsNullOrWhiteSpace(SearchText)
                || f.Code.Contains(SearchText, StringComparison.OrdinalIgnoreCase)
                || f.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase))
            .Take(10);

    private IEnumerable<PlantClusterModel> AvailableClusters =>
        Template is null
            ? Enumerable.Empty<PlantClusterModel>()
            : AllClusters.Where(c => c.PlantId == Template.PlantId && c.IsActive)
            .OrderBy(c => c.Code);

    private int? ClusterValue
    {
        get => Template?.ClusterId;
        set { if (Template is not null) Template.ClusterId = value; }
    }

    protected override async Task OnInitializedAsync()
    {
        await base.OnInitializedAsync();
        Plants = await PlantService.GetPlantsAsync();
        PlantNames = Plants.ToDictionary(p => p.Id, p => p.Name);
        AllFields = await FieldService.GetFieldsAsync(fieldScope: FieldScope.InShift, isActive: true);
        AllClusters = await PlantClusterService.GetPlantClustersAsync(isActive: null);
        ClusterNames = AllClusters.ToDictionary(c => c.Id, c => c.Name);
        await LoadData();
    }

    protected override async Task LoadData()
    {
        try
        {
            LoadingService.IsLoading = true;
            Template = null;

            if (Id.HasValue)
            {
                var item = await JartestTemplateService.GetByIdAsync(Id.Value);
                if (item is null)
                {
                    await ToastService.Error("Không tìm thấy biểu mẫu Jartest.");
                    NavigateBack();
                    return;
                }

                Template = item;
                if (string.IsNullOrEmpty(Template.PlantName) && PlantNames.TryGetValue(Template.PlantId, out var pn))
                    Template.PlantName = pn;
                if (Template.ClusterId.HasValue
                    && string.IsNullOrEmpty(Template.ClusterName)
                    && ClusterNames.TryGetValue(Template.ClusterId.Value, out var cn))
                    Template.ClusterName = cn;

                SelectedFields = item.Fields
                    .OrderBy(f => f.DisplayOrder)
                    .Select(ToSelected)
                    .ToList();
            }
            else
            {
                Template = new JartestTemplateModel
                {
                    PlantId = QueryPlantId ?? Plants.FirstOrDefault()?.Id ?? 0,
                    ClusterId = null,
                    DisplayOrder = 1,
                    IsActive = true
                };
                if (Template.PlantId > 0 && PlantNames.TryGetValue(Template.PlantId, out var plantName))
                    Template.PlantName = plantName;

                SelectedFields = new();
            }
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error loading jartest template data");
            await ToastService.Error("Không thể tải thông tin biểu mẫu Jartest.");
        }
        finally
        {
            LoadingService.IsLoading = false;
        }
    }

    private static SelectedJartestField ToSelected(JartestTemplateFieldModel f) => new()
    {
        FieldId = f.FieldId,
        FieldGroupId = f.FieldGroupId,
        FieldGroupName = f.FieldGroupName,
        FieldCode = f.FieldCode,
        FieldName = f.FieldName,
        DataType = f.DataType,
        Unit = f.Unit
    };

    private static SelectedJartestField FromField(FieldModel f) => new()
    {
        FieldId = f.Id,
        FieldGroupId = f.FieldGroupId,
        FieldGroupName = f.FieldGroupName,
        FieldCode = f.Code,
        FieldName = f.Name,
        DataType = f.DataType,
        Unit = f.Unit
    };

    private void AddField(FieldModel field)
    {
        if (SelectedFields.Any(x => x.FieldId == field.Id)) return;

        SelectedFields.Add(FromField(field));
        SearchText = string.Empty;
        DropdownVisible = false;
    }

    private void RemoveField(SelectedJartestField field)
    {
        SelectedFields.RemoveAll(x => x.FieldId == field.FieldId);
    }

    private static string GetFieldTooltip(SelectedJartestField field) => field.FieldName;

    private Task OnFieldsReordered(SortableEvent args)
    {
        if (args.OldIndex < 0 || args.OldIndex >= SelectedFields.Count) return Task.CompletedTask;
        if (args.NewIndex < 0 || args.NewIndex >= SelectedFields.Count) return Task.CompletedTask;
        if (args.OldIndex == args.NewIndex) return Task.CompletedTask;

        var item = SelectedFields[args.OldIndex];
        SelectedFields.RemoveAt(args.OldIndex);
        SelectedFields.Insert(args.NewIndex, item);

        StateHasChanged();
        return Task.CompletedTask;
    }

    private void OnPlantChanged()
    {
        if (Template is null) return;
        // Khi đổi nhà máy, reset cụm.
        Template.ClusterId = null;
        Template.ClusterName = null;
        if (PlantNames.TryGetValue(Template.PlantId, out var pn)) Template.PlantName = pn;
    }

    private async Task ValidateAndSubmit()
    {
        if (Template is null)
        {
            await ToastService.Error("Không tìm thấy thông tin biểu mẫu Jartest.");
            return;
        }

        ErrorMessage = string.Empty;
        validationResult = await JartestTemplateValidator.ValidateAsync(Template);
        if (!validationResult.IsValid) return;

        if (SelectedFields.GroupBy(x => x.FieldId).Any(g => g.Count() > 1))
        {
            ErrorMessage = "Không được chọn trùng chỉ số trong biểu mẫu.";
            return;
        }

        await HandleValidSubmit();
    }

    private async Task HandleValidSubmit()
    {
        try
        {
            LoadingService.IsLoading = true;
            if (PlantNames.TryGetValue(Template!.PlantId, out var pn)) Template.PlantName = pn;
            if (Template.ClusterId.HasValue && ClusterNames.TryGetValue(Template.ClusterId.Value, out var cn))
                Template.ClusterName = cn;

            var fields = new List<JartestTemplateFieldModel>();
            var order = 1;
            foreach (var f in SelectedFields)
                fields.Add(ToPersisted(f, order++));

            var result = Id.HasValue
                ? await JartestTemplateService.UpdateAsync(Template, fields)
                : await JartestTemplateService.CreateAsync(Template, fields);

            if (!result.Success)
            {
                ErrorMessage = result.Message;
                return;
            }

            await ToastService.Success(result.Message);
            NavigateBack();
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error saving jartest template data");
            await ToastService.Error("Không thể lưu thông tin biểu mẫu Jartest.");
        }
        finally
        {
            LoadingService.IsLoading = false;
        }
    }

    private static JartestTemplateFieldModel ToPersisted(SelectedJartestField f, int order) => new()
    {
        FieldId = f.FieldId,
        FieldGroupId = f.FieldGroupId,
        FieldGroupName = f.FieldGroupName,
        FieldCode = f.FieldCode,
        FieldName = f.FieldName,
        DataType = f.DataType,
        Unit = f.Unit,
        DisplayOrder = order,
        IsActive = true
    };

    private void NavigateBack() => NavigationManager.NavigateTo("/jartest-templates");
}
