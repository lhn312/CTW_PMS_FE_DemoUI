using BootstrapBlazor.Components;
using CTW_PMS_FE.Components.Components;
using CTW_PMS_FE.Enums;
using CTW_PMS_FE.Models.Field;
using CTW_PMS_FE.Models.FieldGroup;
using CTW_PMS_FE.Models.ScadaTag;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace CTW_PMS_FE.Components.Pages.Field;

public partial class FieldForm : BasePageComponent
{
    [Parameter] public int? Id { get; set; }

    private FieldModel? Field;
    private IReadOnlyList<FieldGroupModel> FieldGroups { get; set; } = [];
    private IReadOnlyList<ScadaTagModel> ScadaTags { get; set; } = [];

    private FluentValidation.Results.ValidationResult? validationResult;

    private ScadaTagModel? SelectedScadaTag => ScadaTags.FirstOrDefault(x =>
        string.Equals(x.TagKey, Field?.ScadaTagKey, StringComparison.OrdinalIgnoreCase));
    private IEnumerable<SelectedItem> FieldGroupSelectItems =>
        new[] { new SelectedItem(string.Empty, "-- Không thuộc nhóm --") }
            .Concat(FieldGroups.Select(x => new SelectedItem(x.Id.ToString(), x.Name)));
    private static IEnumerable<SelectedItem> DataTypeSelectItems =>
    [
        new("0", "-- Chọn kiểu dữ liệu --"),
        new(((int)FieldDataType.Number).ToString(), "Số"),
        new(((int)FieldDataType.Text).ToString(), "Văn bản"),
        new(((int)FieldDataType.Boolean).ToString(), "Có/Không")
    ];
    private static IEnumerable<SelectedItem> FieldScopeSelectItems =>
    [
        new("0", "-- Chọn loại chỉ số --"),
        new(((int)FieldScope.InShift).ToString(), "Trong ca"),
        new(((int)FieldScope.EndShift).ToString(), "Cuối ca")
    ];
    private IEnumerable<SelectedItem> ScadaTagSelectItems =>
        new[] { new SelectedItem(string.Empty, "-- Không chọn (nhập thủ công) --") }
            .Concat(ScadaTags.Select(x => new SelectedItem(x.TagKey, x.TagKey)));

    private bool IsScada => !string.IsNullOrWhiteSpace(Field?.ScadaTagKey);
    private string DataSourceLabel => IsScada ? "SCADA" : "Nhập thủ công";
    private string DataSourceBadgeClass => IsScada
        ? "bg-info-subtle text-info"
        : "bg-secondary-subtle text-secondary";

    protected override async Task OnInitializedAsync()
    {
        await base.OnInitializedAsync();
        await LoadData();
    }

    protected override async Task LoadData()
    {
        try
        {
            LoadingService.IsLoading = true;
            Field = null;
            ErrorMessage = string.Empty;
            validationResult = null;

            FieldGroups = await FieldGroupService.GetFieldGroupsAsync(isActive: true);
            ScadaTags = await ScadaTagService.GetScadaTagsAsync(isActive: true);

            if (Id.HasValue)
            {
                var item = await FieldService.GetByIdAsync(Id.Value);
                if (item is null)
                {
                    await ToastService.Error("Không tìm thấy chỉ số.");
                    NavigateBack();
                    return;
                }
                Field = item;
                if (Field.FieldGroupId == 0) Field.FieldGroupId = null;
            }
            else
            {
                Field = new FieldModel
                {
                    DataType = FieldDataType.Number,
                    FieldScope = FieldScope.InShift,
                    DecimalPlaces = 2,
                    IsActive = true
                };
            }
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error loading field data");
            await ToastService.Error("Không thể tải thông tin chỉ số.");
        }
        finally
        {
            LoadingService.IsLoading = false;
        }
    }

    private async Task ValidateAndSubmit()
    {
        if (Field is null)
        {
            await ToastService.Error("Không tìm thấy thông tin chỉ số.");
            NavigateBack();
            return;
        }

        ErrorMessage = string.Empty;
        validationResult = await FieldValidator.ValidateAsync(Field);
        if (!validationResult.IsValid)
        {
            return;
        }

        try
        {
            LoadingService.IsLoading = true;
            var response = Id.HasValue
                ? await FieldService.UpdateAsync(Field)
                : await FieldService.CreateAsync(Field);

            if (!response.Success)
            {
                ErrorMessage = response.Message;
                await ToastService.Error(response.Message);
                return;
            }

            await ToastService.Success(response.Message);
            NavigateBack();
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error saving field data");
            await ToastService.Error("Không thể lưu thông tin chỉ số.");
        }
        finally
        {
            LoadingService.IsLoading = false;
        }
    }

    private void NavigateBack() => NavigationManager.NavigateTo("/fields");
}
