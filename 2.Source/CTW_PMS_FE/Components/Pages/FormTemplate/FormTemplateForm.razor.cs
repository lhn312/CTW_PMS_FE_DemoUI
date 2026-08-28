using BootstrapBlazor.Components;
using CTW_PMS_FE.Components.Components;
using CTW_PMS_FE.Enums;
using CTW_PMS_FE.Models.Field;
using CTW_PMS_FE.Models.FormTemplate;
using CTW_PMS_FE.Models.Plant;
using CTW_PMS_FE.Models.PlantCluster;
using CTW_PMS_FE.Services.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace CTW_PMS_FE.Components.Pages.FormTemplate;

public partial class FormTemplateForm : BasePageComponent
{
    [Parameter] public int? Id { get; set; }

    [SupplyParameterFromQuery(Name = "plantId")]
    public int? QueryPlantId { get; set; }

    private FormTemplateModel? Template;
    private IReadOnlyList<PlantModel> Plants { get; set; } = [];
    private Dictionary<int, string> PlantNames { get; set; } = new();
    private IReadOnlyList<FieldModel> AllFields { get; set; } = [];
    private IReadOnlyList<PlantClusterModel> AllClusters { get; set; } = [];

    private List<SelectedFormField> InShiftFields { get; set; } = new();
    private List<SelectedFormField> EndShiftFields { get; set; } = new();

    private string InShiftSearchText { get; set; } = string.Empty;
    private string EndShiftSearchText { get; set; } = string.Empty;

    private bool InShiftDropdownVisible { get; set; } = false;
    private bool EndShiftDropdownVisible { get; set; } = false;

    private ElementReference InShiftInputRef;
    private ElementReference EndShiftInputRef;

    private FluentValidation.Results.ValidationResult? validationResult;

    private IEnumerable<FieldModel> InShiftCatalogue =>
        AllFields.Where(f => f.FieldScope == FieldScope.InShift && f.IsActive);

    private IEnumerable<FieldModel> EndShiftCatalogue =>
        AllFields.Where(f => f.FieldScope == FieldScope.EndShift && f.IsActive);

    private IEnumerable<FieldModel> FilteredInShiftFields =>
        InShiftCatalogue
            .Where(f => !InShiftFields.Any(selected => selected.FieldId == f.Id))
            .Where(f => string.IsNullOrWhiteSpace(InShiftSearchText)
                || f.Code.Contains(InShiftSearchText, StringComparison.OrdinalIgnoreCase)
                || f.Name.Contains(InShiftSearchText, StringComparison.OrdinalIgnoreCase))
            .Take(10);

    private IEnumerable<FieldModel> FilteredEndShiftFields =>
        EndShiftCatalogue
            .Where(f => !EndShiftFields.Any(selected => selected.FieldId == f.Id))
            .Where(f => string.IsNullOrWhiteSpace(EndShiftSearchText)
                || f.Code.Contains(EndShiftSearchText, StringComparison.OrdinalIgnoreCase)
                || f.Name.Contains(EndShiftSearchText, StringComparison.OrdinalIgnoreCase))
            .Take(10);

    private IEnumerable<PlantClusterModel> AvailableClusters =>
        Template is null
            ? Enumerable.Empty<PlantClusterModel>()
            : AllClusters.Where(c => c.PlantId == Template.PlantId && c.IsActive)
            .OrderBy(c => c.Code);

    protected override async Task OnInitializedAsync()
    {
        await base.OnInitializedAsync();
        Plants = await PlantService.GetPlantsAsync();
        PlantNames = Plants.ToDictionary(p => p.Id, p => p.Name);
        AllFields = await FieldService.GetFieldsAsync(isActive: true);
        AllClusters = await PlantClusterService.GetPlantClustersAsync(isActive: null);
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
                var item = await FormTemplateService.GetByIdAsync(Id.Value);
                if (item is null)
                {
                    await ToastService.Error("Không tìm thấy biểu mẫu.");
                    NavigateBack();
                    return;
                }

                Template = item;
                if (string.IsNullOrEmpty(Template.PlantName) && PlantNames.TryGetValue(Template.PlantId, out var pn))
                    Template.PlantName = pn;

                InShiftFields = item.FormFields
                    .Where(f => f.FieldScope == FieldScope.InShift)
                    .OrderBy(f => f.DisplayOrder)
                    .Select(ToSelected)
                    .ToList();
                EndShiftFields = item.FormFields
                    .Where(f => f.FieldScope == FieldScope.EndShift)
                    .OrderBy(f => f.DisplayOrder)
                    .Select(ToSelected)
                    .ToList();
            }
            else
            {
                Template = new FormTemplateModel
                {
                    PlantId = QueryPlantId ?? Plants.FirstOrDefault()?.Id ?? 0,
                    DisplayOrder = 1,
                    IsActive = true
                };
                if (Template.PlantId > 0 && PlantNames.TryGetValue(Template.PlantId, out var plantName))
                    Template.PlantName = plantName;

                InShiftFields = new();
                EndShiftFields = new();
            }
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error loading form template data");
            await ToastService.Error("Không thể tải thông tin biểu mẫu.");
        }
        finally
        {
            LoadingService.IsLoading = false;
        }
    }

    private static SelectedFormField ToSelected(FormFieldModel f) => new()
    {
        FieldId = f.FieldId,
        FieldCode = f.FieldCode,
        FieldName = f.FieldName,
        FieldGroupName = f.FieldGroupName,
        Unit = f.Unit,
        FieldScope = f.FieldScope,
        IsScada = f.IsScada
    };

    private static SelectedFormField FromField(FieldModel f) => new()
    {
        FieldId = f.Id,
        FieldCode = f.Code,
        FieldName = f.Name,
        FieldGroupName = f.FieldGroupName,
        Unit = f.Unit,
        FieldScope = f.FieldScope,
        IsScada = !string.IsNullOrWhiteSpace(f.ScadaTagKey)
    };

    private void AddInShiftField(FieldModel field)
    {
        if (InShiftFields.Any(x => x.FieldId == field.Id)) return;
        if (EndShiftFields.Any(x => x.FieldId == field.Id)) return;
        
        InShiftFields.Add(FromField(field));
        InShiftSearchText = string.Empty;
        InShiftDropdownVisible = false;
    }

    private void AddEndShiftField(FieldModel field)
    {
        if (EndShiftFields.Any(x => x.FieldId == field.Id)) return;
        if (InShiftFields.Any(x => x.FieldId == field.Id)) return;
        
        EndShiftFields.Add(FromField(field));
        EndShiftSearchText = string.Empty;
        EndShiftDropdownVisible = false;
    }

    private void ToggleInShiftField(FieldModel field)
    {
        if (InShiftFields.Any(x => x.FieldId == field.Id))
        {
            InShiftFields.RemoveAll(x => x.FieldId == field.Id);
            return;
        }
        if (EndShiftFields.Any(x => x.FieldId == field.Id)) return;
        InShiftFields.Add(FromField(field));
    }

    private void ToggleEndShiftField(FieldModel field)
    {
        if (EndShiftFields.Any(x => x.FieldId == field.Id))
        {
            EndShiftFields.RemoveAll(x => x.FieldId == field.Id);
            return;
        }
        if (InShiftFields.Any(x => x.FieldId == field.Id)) return;
        EndShiftFields.Add(FromField(field));
    }

    private static void ClearFields(List<SelectedFormField> target) => target.Clear();

    private void RemoveInShiftField(SelectedFormField field)
    {
        InShiftFields.RemoveAll(x => x.FieldId == field.FieldId);
    }

    private void RemoveEndShiftField(SelectedFormField field)
    {
        EndShiftFields.RemoveAll(x => x.FieldId == field.FieldId);
    }

    private static string GetFieldTooltip(SelectedFormField field)
    {
        return field.FieldName;
    }

    private async Task FocusInShiftInput()
    {
        try
        {
            await InShiftInputRef.FocusAsync();
        }
        catch { }
    }

    private async Task FocusEndShiftInput()
    {
        try
        {
            await EndShiftInputRef.FocusAsync();
        }
        catch { }
    }

    private Task OnInShiftReordered(SortableEvent args)
    {
        if (args.OldIndex < 0 || args.OldIndex >= InShiftFields.Count) return Task.CompletedTask;
        if (args.NewIndex < 0 || args.NewIndex >= InShiftFields.Count) return Task.CompletedTask;
        if (args.OldIndex == args.NewIndex) return Task.CompletedTask;
        
        var item = InShiftFields[args.OldIndex];
        InShiftFields.RemoveAt(args.OldIndex);
        InShiftFields.Insert(args.NewIndex, item);
        
        StateHasChanged();
        return Task.CompletedTask;
    }

    private Task OnEndShiftReordered(SortableEvent args)
    {
        if (args.OldIndex < 0 || args.OldIndex >= EndShiftFields.Count) return Task.CompletedTask;
        if (args.NewIndex < 0 || args.NewIndex >= EndShiftFields.Count) return Task.CompletedTask;
        if (args.OldIndex == args.NewIndex) return Task.CompletedTask;
        
        var item = EndShiftFields[args.OldIndex];
        EndShiftFields.RemoveAt(args.OldIndex);
        EndShiftFields.Insert(args.NewIndex, item);
        
        StateHasChanged();
        return Task.CompletedTask;
    }

    private async Task ValidateAndSubmit()
    {
        if (Template is null)
        {
            await ToastService.Error("Không tìm thấy thông tin biểu mẫu.");
            return;
        }

        ErrorMessage = string.Empty;
        validationResult = await FormTemplateValidator.ValidateAsync(Template);
        if (!validationResult.IsValid) return;

        if (InShiftFields.GroupBy(x => x.FieldId).Any(g => g.Count() > 1)
            || EndShiftFields.GroupBy(x => x.FieldId).Any(g => g.Count() > 1)
            || InShiftFields.Select(x => x.FieldId).Intersect(EndShiftFields.Select(x => x.FieldId)).Any())
        {
            ErrorMessage = "Không được chọn trùng chỉ số giữa các nhóm trong ca và cuối ca.";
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

            var allFields = new List<FormFieldModel>();
            var order = 1;
            foreach (var f in InShiftFields)
                allFields.Add(ToPersisted(f, order++));
            foreach (var f in EndShiftFields)
                allFields.Add(ToPersisted(f, order++));

            var result = Id.HasValue
                ? await FormTemplateService.UpdateAsync(Template, allFields)
                : await FormTemplateService.CreateAsync(Template, allFields);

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
            Logger.LogError(ex, "Error saving form template data");
            await ToastService.Error("Không thể lưu thông tin biểu mẫu.");
        }
        finally
        {
            LoadingService.IsLoading = false;
        }
    }

    private static FormFieldModel ToPersisted(SelectedFormField f, int order) => new()
    {
        FieldId = f.FieldId,
        DisplayOrder = order,
        FieldCode = f.FieldCode,
        FieldName = f.FieldName,
        FieldGroupName = f.FieldGroupName,
        Unit = f.Unit,
        FieldScope = f.FieldScope,
        IsScada = f.IsScada
    };

    private void NavigateBack() => NavigationManager.NavigateTo("/forms");

}
