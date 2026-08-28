using BootstrapBlazor.Components;
using CTW_PMS_FE.Components.Components;
using CTW_PMS_FE.Enums;
using CTW_PMS_FE.Models.Field;
using CTW_PMS_FE.Models.FormTemplate;
using CTW_PMS_FE.Models.OperationLog;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace CTW_PMS_FE.Components.Pages.OperationLog;

public partial class OperationLogEndShift : BasePageComponent
{
    protected override async Task LoadData() => await LoadDataAsync();

    [Parameter] public int FormTemplateId { get; set; }
    [Parameter] public int ShiftId { get; set; }
    [Parameter] public string DateString { get; set; } = string.Empty;

    private FormTemplateModel? Template;
    private OperationLogShiftModel? Shift;
    private List<OperationLogValueModel> EndShiftFields = new();
    private Dictionary<int, string> InputValues = new();
    private DateOnly LogDate;
    private int PlantId;
    private string ShiftCode = string.Empty;
    private bool IsLocked;
    private string? Success;

    protected override async Task OnInitializedAsync()
    {
        if (!DateOnly.TryParse(DateString, out var d))
        {
            ErrorMessage = "Ngày không hợp lệ.";
            return;
        }
        LogDate = d;
        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        IsLoading = true;
        ErrorMessage = string.Empty;
        Success = null;

        try
        {
            Template = await FormTemplateService.GetByIdAsync(FormTemplateId);
            if (Template is null) { IsLoading = false; return; }
            PlantId = Template.PlantId;

            var day = await OperationLogService.GetByDayAsync(PlantId, FormTemplateId, LogDate);
            Shift = day?.Shifts.FirstOrDefault(s => s.ShiftId == ShiftId);
            IsLocked = Shift?.Status == OperationLogShiftStatus.Closed;

            var fields = await FieldService.GetFieldsAsync(fieldScope: FieldScope.EndShift);
            var endShiftFormFields = Template.FormFields
                .Where(ff => ff.FieldScope == FieldScope.EndShift)
                .OrderBy(ff => ff.DisplayOrder)
                .ToList();

            EndShiftFields = endShiftFormFields
                .Select(ff =>
                {
                    var f = fields.FirstOrDefault(x => x.Id == ff.FieldId);
                    if (f is null) return null;
                    var existing = Shift?.Values.FirstOrDefault(v =>
                        v.FieldId == f.Id && v.RecordTime == null);
                    return existing ?? new OperationLogValueModel
                    {
                        FieldId = f.Id,
                        FieldCode = f.Code,
                        FieldName = f.Name,
                        FieldGroupId = f.FieldGroupId,
                        FieldGroupName = f.FieldGroupName,
                        Unit = f.Unit,
                        DataType = f.DataType,
                        DecimalPlaces = f.DecimalPlaces,
                        ScadaTagKey = f.ScadaTagKey,
                        FieldScope = FieldScope.EndShift,
                        RecordTime = null,
                    };
                })
                .Where(v => v is not null)
                .Cast<OperationLogValueModel>()
                .ToList();

            InputValues.Clear();
            foreach (var v in EndShiftFields)
            {
                InputValues[v.FieldId] = v.Value ?? string.Empty;
            }

            ShiftCode = Shift?.ShiftCode ?? $"Ca{ShiftId}";
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Lỗi tải dữ liệu: {ex.Message}";
        }
        finally
        {
            IsLoading = false;
        }
    }

    private RenderFragment RenderInput(OperationLogValueModel item) => builder => BuildInput(item, builder);

    private DateTime GetEndShiftRecordTime()
    {
        var endDate = Shift is not null && Shift.EndTime <= Shift.StartTime
            ? LogDate.AddDays(1)
            : LogDate;
        return endDate.ToDateTime(Shift?.EndTime ?? new TimeOnly(23, 59));
    }

    private void BuildInput(OperationLogValueModel item, RenderTreeBuilder __builder)
    {
        var key = item.FieldId;
        var currentValue = InputValues.TryGetValue(key, out var v) ? v : string.Empty;
        var disabled = IsLocked;

        switch (item.DataType)
        {
            case FieldDataType.Number:
                __builder.OpenElement(0, "input");
                __builder.AddAttribute(1, "type", "number");
                __builder.AddAttribute(2, "class", "form-control");
                __builder.AddAttribute(3, "step", Math.Pow(10, -(item.DecimalPlaces ?? 2)).ToString(System.Globalization.CultureInfo.InvariantCulture));
                __builder.AddAttribute(4, "value", currentValue);
                __builder.AddAttribute(5, "disabled", disabled);
                __builder.AddAttribute(6, "onchange", EventCallback.Factory.Create<ChangeEventArgs>(this, e => OnNumberChange(item, e)));
                __builder.CloseElement();
                break;
            case FieldDataType.Text:
                __builder.OpenElement(0, "textarea");
                __builder.AddAttribute(1, "class", "form-control");
                __builder.AddAttribute(2, "rows", 2);
                __builder.AddAttribute(3, "value", currentValue);
                __builder.AddAttribute(4, "disabled", disabled);
                __builder.AddAttribute(5, "onchange", EventCallback.Factory.Create<ChangeEventArgs>(this, e => OnTextChange(item, e)));
                __builder.CloseElement();
                break;
            case FieldDataType.Boolean:
                __builder.OpenElement(0, "div");
                __builder.AddAttribute(1, "class", "form-check form-switch");
                __builder.OpenElement(2, "input");
                __builder.AddAttribute(3, "class", "form-check-input");
                __builder.AddAttribute(4, "type", "checkbox");
                __builder.AddAttribute(5, "disabled", disabled);
                __builder.AddAttribute(6, "checked", currentValue is "1" or "true");
                __builder.AddAttribute(7, "onchange", EventCallback.Factory.Create<ChangeEventArgs>(this, e => OnBoolChange(item, e)));
                __builder.CloseElement();
                __builder.CloseElement();
                break;
            case FieldDataType.Date:
                __builder.OpenElement(0, "input");
                __builder.AddAttribute(1, "type", "date");
                __builder.AddAttribute(2, "class", "form-control");
                __builder.AddAttribute(3, "value", currentValue);
                __builder.AddAttribute(4, "disabled", disabled);
                __builder.AddAttribute(5, "onchange", EventCallback.Factory.Create<ChangeEventArgs>(this, e => InputValues[item.FieldId] = e.Value?.ToString() ?? string.Empty));
                __builder.CloseElement();
                break;
            case FieldDataType.DateTime:
                __builder.OpenElement(0, "input");
                __builder.AddAttribute(1, "type", "datetime-local");
                __builder.AddAttribute(2, "class", "form-control");
                __builder.AddAttribute(3, "value", currentValue);
                __builder.AddAttribute(4, "disabled", disabled);
                __builder.AddAttribute(5, "onchange", EventCallback.Factory.Create<ChangeEventArgs>(this, e => InputValues[item.FieldId] = e.Value?.ToString() ?? string.Empty));
                __builder.CloseElement();
                break;
            case FieldDataType.Time:
                __builder.OpenElement(0, "input");
                __builder.AddAttribute(1, "type", "time");
                __builder.AddAttribute(2, "class", "form-control");
                __builder.AddAttribute(3, "value", currentValue);
                __builder.AddAttribute(4, "disabled", disabled);
                __builder.AddAttribute(5, "onchange", EventCallback.Factory.Create<ChangeEventArgs>(this, e => InputValues[item.FieldId] = e.Value?.ToString() ?? string.Empty));
                __builder.CloseElement();
                break;
        }
    }

    private void OnNumberChange(OperationLogValueModel item, ChangeEventArgs e)
    {
        InputValues[item.FieldId] = e.Value?.ToString() ?? string.Empty;
    }
    private void OnTextChange(OperationLogValueModel item, ChangeEventArgs e)
    {
        InputValues[item.FieldId] = e.Value?.ToString() ?? string.Empty;
    }
    private void OnBoolChange(OperationLogValueModel item, ChangeEventArgs e)
    {
        InputValues[item.FieldId] = (e.Value is bool b && b) ? "1" : "0";
    }

    private async Task OnSave()
    {
        ErrorMessage = string.Empty;
        Success = null;
        if (IsLocked) { ErrorMessage = "Ca đã chốt, không thể lưu."; return; }

        var actor = await UserService.GetUserNameAsync();
        var allOk = true;
        var scadaSkipped = false;
        foreach (var field in EndShiftFields)
        {
            var raw = InputValues.TryGetValue(field.FieldId, out var val) ? val : string.Empty;
            if (string.IsNullOrWhiteSpace(raw)) continue;

            // SCADA được hệ thống tự ghi nhận tại EndTime; form chỉ ghi lại khi
            // giá trị không đổi so với SCADA gốc. Muốn sửa → "Chỉnh sửa SCADA".
            if (field.IsScada)
            {
                var original = field.OriginalScadaValue ?? field.Value ?? string.Empty;
                if (!NumericEqual(raw, original))
                {
                    scadaSkipped = true;
                    continue;
                }
            }

            var value = new OperationLogValueModel
            {
                FieldId = field.FieldId,
                FieldCode = field.FieldCode,
                FieldName = field.FieldName,
                FieldGroupId = field.FieldGroupId,
                FieldGroupName = field.FieldGroupName,
                Unit = field.Unit,
                DataType = field.DataType,
                DecimalPlaces = field.DecimalPlaces,
                ScadaTagKey = field.ScadaTagKey,
                FieldScope = FieldScope.EndShift,
                RecordTime = null,
                Value = raw,
                ValueSource = field.IsScada ? ValueSource.Scada : ValueSource.Manual,
                ScadaReadAt = field.IsScada ? GetEndShiftRecordTime() : null,
            };

            var (ok, msg) = await OperationLogService.UpsertValueAsync(
                PlantId, FormTemplateId, ShiftId, LogDate, value, actor);
            if (!ok) { allOk = false; ErrorMessage = msg; break; }
        }

        if (allOk)
        {
            if (scadaSkipped)
            {
                await ToastService.Error("Để sửa chỉ số SCADA cuối ca, vui lòng dùng nút \"Chỉnh sửa SCADA\" trên từng ô.");
            }
            Success = "Đã lưu cuối ca.";
            await Task.Delay(800);
            OnBack();
        }
    }

    private static bool NumericEqual(string a, string b) =>
        decimal.TryParse(a, System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture, out var da) &&
        decimal.TryParse(b, System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture, out var db) &&
        da == db;

    private void OnBack()
    {
        Navigation.NavigateTo($"/operation-log/{FormTemplateId}");
    }
}
