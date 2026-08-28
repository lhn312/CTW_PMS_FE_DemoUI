using BootstrapBlazor.Components;
using CTW_PMS_FE.Components.Components;
using CTW_PMS_FE.Enums;
using CTW_PMS_FE.Models.Field;
using CTW_PMS_FE.Models.FormTemplate;
using CTW_PMS_FE.Models.OperationLog;
using CTW_PMS_FE.Models.Plant;
using CTW_PMS_FE.Services.OperationLog;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Rendering;

namespace CTW_PMS_FE.Components.Pages.OperationLog;

public partial class OperationLogInShift : BasePageComponent
{
    protected override async Task LoadData() => await LoadDataAsync();

    [Parameter] public int FormTemplateId { get; set; }
    [Parameter] public int ShiftId { get; set; }
    [Parameter] public string RecordTimeString { get; set; } = string.Empty;

    private FormTemplateModel? Template;
    private OperationLogShiftModel? Shift;
    private List<OperationLogValueModel> InShiftFields = new();
    private Dictionary<int, string> InputValues = new();
    // Snapshot giá trị gốc khi load — dùng để phát hiện field user thực sự sửa.
    private Dictionary<int, string> OriginalValues = new();
    private DateTime RecordTime;
    private DateOnly LogDate;
    private int PlantId;
    private string ShiftCode = string.Empty;
    private bool IsLocked;
    private string? Success;
    private bool IsSyncing;
    private DateTime? LastScadaSync;

    protected override async Task OnInitializedAsync()
    {
        if (!DateTime.TryParseExact(RecordTimeString, "yyyy-MM-dd-HH-mm", null,
                System.Globalization.DateTimeStyles.None, out var dt))
        {
            ErrorMessage = "Mốc thời gian không hợp lệ.";
            return;
        }
        // RecordTime = mốc nghiệp vụ, chuẩn hóa về on-the-hour.
        RecordTime = OperationLogTime.NormalizeRecordTime(dt);
        LogDate = DateOnly.FromDateTime(RecordTime);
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
            var plants = await PlantService.GetPlantsAsync();
            var plant = plants.FirstOrDefault(p => p.Id == PlantId);
            PlantId = plant?.Id ?? Template.PlantId;

            var day = await OperationLogService.GetByDayAsync(PlantId, FormTemplateId, LogDate);
            Shift = day?.Shifts.FirstOrDefault(s => s.ShiftId == ShiftId);
            IsLocked = Shift?.Status == OperationLogShiftStatus.Closed;

            var fields = await FieldService.GetFieldsAsync(fieldScope: FieldScope.InShift);
            var inShiftFormFields = Template.FormFields
                .Where(ff => ff.FieldScope == FieldScope.InShift)
                .OrderBy(ff => ff.DisplayOrder)
                .ToList();

            InShiftFields = inShiftFormFields
                .Select(ff =>
                {
                    var f = fields.FirstOrDefault(x => x.Id == ff.FieldId);
                    if (f is null) return null;
                    var existing = Shift?.Values.FirstOrDefault(v =>
                        v.FieldId == f.Id && v.RecordTime == RecordTime);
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
                        FieldScope = FieldScope.InShift,
                        RecordTime = RecordTime,
                    };
                })
                .Where(v => v is not null)
                .Cast<OperationLogValueModel>()
                .ToList();

            InputValues.Clear();
            OriginalValues.Clear();
            foreach (var v in InShiftFields)
            {
                var raw = v.Value ?? string.Empty;
                InputValues[v.FieldId] = raw;
                OriginalValues[v.FieldId] = raw;
            }

            // Thời điểm đồng bộ SCADA gần nhất = max ScadaReadAt của các Field tại mốc.
            LastScadaSync = InShiftFields
                .Where(v => v.RecordTime == RecordTime && v.ScadaReadAt.HasValue)
                .Select(v => (DateTime?)v.ScadaReadAt)
                .DefaultIfEmpty(null)
                .Max();

            ShiftCode = Shift?.ShiftName ?? $"Ca{ShiftId}";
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

    private IEnumerable<GroupedField> GroupedFields =>
        InShiftFields
            .GroupBy(v => string.IsNullOrWhiteSpace(v.FieldGroupName) ? "Khác" : v.FieldGroupName)
            .OrderBy(g => g.Key)
            .Select(g => new GroupedField { Key = g.Key, Items = g.OrderBy(v => v.FieldCode).ToList() });

    private RenderFragment RenderInput(OperationLogValueModel item) => builder => BuildInput(item, builder);

    private void BuildInput(OperationLogValueModel item, RenderTreeBuilder __builder)
    {
        var key = item.FieldId;
        var currentValue = InputValues.TryGetValue(key, out var v) ? v : string.Empty;
        var disabled = IsLocked || item.IsScada;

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
                __builder.AddAttribute(3, "disabled", disabled);
                __builder.AddAttribute(4, "value", currentValue);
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
        foreach (var field in InShiftFields)
        {
            var raw = InputValues.TryGetValue(field.FieldId, out var val) ? val : string.Empty;
            if (string.IsNullOrWhiteSpace(raw)) continue;

            // Bỏ qua field không đổi — tránh ghi lịch sử "ảo" cho toàn form.
            var prevValue = OriginalValues.TryGetValue(field.FieldId, out var orig) ? orig : string.Empty;
            if (ValuesEqual(raw, prevValue)) continue;

            // SCADA được hệ thống tự ghi nhận; form chính chỉ ghi lại khi giá trị
            // không đổi so với giá trị SCADA gốc. Muốn sửa SCADA phải qua màn
            // "Chỉnh sửa SCADA" để kèm lý do.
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
                FieldScope = FieldScope.InShift,
                RecordTime = RecordTime,
                Value = raw,
                ValueSource = field.IsScada ? ValueSource.Scada : ValueSource.Manual,
                // ScadaReadAt = thời điểm Backend đọc (audit), không trùng RecordTime.
                ScadaReadAt = field.IsScada ? DateTime.Now : null,
                RecordedAt = DateTime.Now,
            };

            var (ok, msg) = await OperationLogService.UpsertValueAsync(
                PlantId, FormTemplateId, ShiftId, LogDate, value, actor);
            if (!ok) { allOk = false; ErrorMessage = msg; break; }
        }

        if (allOk)
        {
            if (scadaSkipped)
            {
                await ToastService.Error("Để sửa chỉ số SCADA, vui lòng dùng nút \"Chỉnh sửa SCADA\" trên từng ô.");
            }
            await ToastService.Success("Lưu chỉ số vận hành thành công.");
            OnBack();
        }
    }

    private static bool NumericEqual(string a, string b) =>
        decimal.TryParse(a, System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture, out var da) &&
        decimal.TryParse(b, System.Globalization.NumberStyles.Any,
            System.Globalization.CultureInfo.InvariantCulture, out var db) &&
        da == db;

    /// <summary>
    /// So sánh 2 giá trị text — số thì so decimal (chuẩn hoá scale), còn lại so chuỗi trim.
    /// Dùng để phát hiện field không đổi trước khi ghi lịch sử.
    /// </summary>
    private static bool ValuesEqual(string? a, string? b)
    {
        var sa = (a ?? string.Empty).Trim();
        var sb = (b ?? string.Empty).Trim();
        if (decimal.TryParse(sa, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var da) &&
            decimal.TryParse(sb, System.Globalization.NumberStyles.Any,
                System.Globalization.CultureInfo.InvariantCulture, out var db))
        {
            return da == db;
        }
        return string.Equals(sa, sb, StringComparison.Ordinal);
    }

    private void OnEditScada(OperationLogValueModel item)
    {
        Navigation.NavigateTo(
            $"/operation-log/{FormTemplateId}/scada-edit/{ShiftId}/{RecordTimeString}/{item.FieldId}");
    }

    private void OnViewFieldHistory(OperationLogValueModel item)
    {
        Navigation.NavigateTo(
            $"/operation-log/{FormTemplateId}/history/{LogDate:yyyy-MM-dd}/field/{item.FieldId}/{ShiftId}/{RecordTimeString}");
    }

    private void OnBack()
    {
        Navigation.NavigateTo($"/operation-log/{FormTemplateId}");
    }

    private async Task OnSyncScada()
    {
        if (IsSyncing || IsLocked) return;
        IsSyncing = true;
        ErrorMessage = string.Empty;
        Success = null;
        try
        {
            var actor = await UserService.GetUserNameAsync();
            var (ok, msg, syncedAt) = await OperationLogService.SyncScadaAsync(
                PlantId, FormTemplateId, LogDate, ShiftId, RecordTime, actor);

            if (!ok)
            {
                ErrorMessage = msg;
                await ToastService.Error(msg);
                return;
            }

            await LoadDataAsync();
            if (syncedAt.HasValue) LastScadaSync = syncedAt;
            Success = msg;
            await ToastService.Success(msg);
        }
        catch (Exception ex)
        {
            ErrorMessage = $"Lỗi đồng bộ SCADA: {ex.Message}";
            await ToastService.Error(ErrorMessage);
        }
        finally
        {
            IsSyncing = false;
        }
    }

    private class GroupedField
    {
        public string Key { get; set; } = string.Empty;
        public List<OperationLogValueModel> Items { get; set; } = new();
    }
}
