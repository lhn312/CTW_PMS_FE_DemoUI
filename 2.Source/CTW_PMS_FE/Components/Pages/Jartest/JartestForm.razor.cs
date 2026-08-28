using BootstrapBlazor.Components;
using CTW_PMS_FE.Components.Components;
using CTW_PMS_FE.Enums;
using CTW_PMS_FE.Models.Jartest;
using CTW_PMS_FE.Models.JartestTemplate;
using CTW_PMS_FE.Models.Plant;
using CTW_PMS_FE.Models.Shift;
using CTW_PMS_FE.Services.Interfaces;
using CTW_PMS_FE.Services.OperationLog;
using FluentValidation;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.JSInterop;

namespace CTW_PMS_FE.Components.Pages.Jartest;

public partial class JartestForm : BasePageComponent
{
    [Parameter] public int? Id { get; set; }

    private JartestModel? Model { get; set; }
    private IReadOnlyList<JartestTemplateModel> AvailableTemplates { get; set; } = [];
    private IReadOnlyList<ShiftModel> AllShifts { get; set; } = [];
    private Dictionary<int, ShiftModel> ShiftLookup { get; set; } = new();

    private IReadOnlyList<ShiftModel> AvailableShifts => Model is { PlantId: > 0 }
        ? AllShifts.Where(s => s.PlantId == Model.PlantId && s.IsActive).OrderBy(s => s.StartTime).ToList()
        : Array.Empty<ShiftModel>();

    private IReadOnlyList<DateTime> ShiftMilestones { get; set; } = [];
    private string ModelCode { get; set; } = string.Empty;
    private FluentValidation.Results.ValidationResult? validationResult;

    private string LogDateText => Model?.LogDate != default ? Model!.LogDate.ToString("yyyy-MM-dd") : string.Empty;
    private string RecordTimeText => Model?.RecordTime != default
        ? Model!.RecordTime.ToString("yyyy-MM-ddTHH:mm:ss")
        : string.Empty;

    private bool ImageUploading { get; set; }
    private bool DocumentUploading { get; set; }

    private int CurrentPlantId { get; set; }
    private string CurrentActor { get; set; } = "system";

    [Inject] private IJSRuntime JsRuntime { get; set; } = default!;

    protected override async Task OnInitializedAsync()
    {
        await base.OnInitializedAsync();
        CurrentActor = await UserService.GetUserNameAsync() ?? "system";

        var plants = await PlantService.GetPlantsAsync();
        CurrentPlantId = plants.FirstOrDefault()?.Id ?? 0;

        AllShifts = await ShiftService.GetShiftsAsync(isActive: true);
        ShiftLookup = AllShifts.ToDictionary(s => s.Id);
        AvailableTemplates = await JartestTemplateService.GetJartestTemplatesAsync(
            plantId: CurrentPlantId, isActive: true);

        await LoadData();
    }

    protected override async Task LoadData()
    {
        try
        {
            LoadingService.IsLoading = true;
            Model = null;
            ErrorMessage = string.Empty;

            if (Id.HasValue)
            {
                var item = await JartestService.GetByIdAsync(Id.Value);
                if (item is null)
                {
                    await ToastService.Error("Không tìm thấy phiếu Jartest.");
                    NavigateBack();
                    return;
                }

                Model = item;
                ModelCode = item.Code;
                RebuildMilestones();
            }
            else
            {
                Model = new JartestModel
                {
                    PlantId = CurrentPlantId,
                    LogDate = DateOnly.FromDateTime(DateTime.Today),
                    PerformedById = 0,
                    PerformedByName = CurrentActor,
                    Status = JartestStatus.Draft,
                    SyncStatus = JartestSyncStatus.NotSynced,
                };
                ModelCode = await JartestService.GenerateCodeAsync(Model.LogDate);
                ModelCode = $"{ModelCode} (hệ thống tự sinh khi lưu)";
            }
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error loading jartest form data");
            await ToastService.Error("Không thể tải phiếu Jartest.");
        }
        finally
        {
            LoadingService.IsLoading = false;
        }
    }

    private static string FormatShift(ShiftModel s)
        => $"{s.Code} ({s.StartTime:HH\\:mm} - {s.EndTime:HH\\:mm})";

    private static string FormatSize(long bytes)
    {
        if (bytes < 1024) return $"{bytes} B";
        if (bytes < 1024 * 1024) return $"{bytes / 1024.0:0.0} KB";
        return $"{bytes / (1024.0 * 1024.0):0.0} MB";
    }

    private async Task OnLogDateChanged(ChangeEventArgs e)
    {
        if (DateOnly.TryParse(e.Value?.ToString(), out var d))
        {
            Model!.LogDate = d;
            if (!Id.HasValue)
            {
                ModelCode = await JartestService.GenerateCodeAsync(d);
                ModelCode = $"{ModelCode} (hệ thống tự sinh khi lưu)";
            }
        }
        RebuildMilestones();
    }

    private void OnShiftChanged()
    {
        // Khi đổi ca, reset mốc giờ và validate lại.
        Model!.RecordTime = default;
        RebuildMilestones();
    }

    private void OnRecordTimeChanged(ChangeEventArgs e)
    {
        if (DateTime.TryParse(e.Value?.ToString(), out var dt))
        {
            Model!.RecordTime = OperationLogTime.NormalizeRecordTime(dt);
        }
    }

    private async Task OnTemplateChanged()
    {
        if (Model!.JartestTemplateId <= 0)
        {
            Model.ClusterId = null;
            Model.ClusterName = null;
            Model.PlantName = string.Empty;
            Model.Results.Clear();
            return;
        }

        var existingResults = Model.Results.ToList();
        if (existingResults.Any(r => !string.IsNullOrWhiteSpace(r.Value) || !string.IsNullOrWhiteSpace(r.Note)))
        {
            var confirmed = await JsRuntime.InvokeAsync<bool>("confirm",
                "Đổi biểu mẫu sẽ xóa các kết quả đang nhập. Tiếp tục?");
            if (!confirmed)
            {
                Model.JartestTemplateId = 0;
                return;
            }
        }

        var template = await JartestTemplateService.GetByIdAsync(Model.JartestTemplateId);
        if (template is null) return;

        Model.PlantId = template.PlantId;
        Model.PlantName = template.PlantName;
        Model.ClusterId = template.ClusterId;
        Model.ClusterName = template.ClusterName;
        Model.JartestTemplateName = template.Name;

        Model.Results.Clear();
        var order = 1;
        foreach (var f in template.Fields.OrderBy(f => f.DisplayOrder))
        {
            Model.Results.Add(new JartestResultModel
            {
                JartestId = Model.Id,
                FieldId = f.FieldId,
                FieldCode = f.FieldCode,
                FieldName = f.FieldName,
                FieldGroupName = f.FieldGroupName,
                DataType = f.DataType,
                DecimalPlaces = 0,
                Unit = f.Unit,
                DisplayOrder = order++,
            });
        }

        RebuildMilestones();
        StateHasChanged();
    }

    private void RebuildMilestones()
    {
        ShiftMilestones = Array.Empty<DateTime>();
        if (Model!.ShiftId > 0 && ShiftLookup.TryGetValue(Model.ShiftId, out var shift))
        {
            ShiftMilestones = OperationLogTime.BuildShiftMilestones(shift, Model.LogDate);
        }
    }

    private void OnResultValueChanged(JartestResultModel row, ChangeEventArgs e)
        => row.Value = e.Value?.ToString();

    private void OnResultNoteChanged(JartestResultModel row, ChangeEventArgs e)
        => row.Note = e.Value?.ToString();

    private async Task OnImageSelected(InputFileChangeEventArgs e)
    {
        await UploadAttachmentAsync(e.File, JartestAttachmentType.Image, 5L * 1024 * 1024);
    }

    private async Task OnDocumentSelected(InputFileChangeEventArgs e)
    {
        await UploadAttachmentAsync(e.File, JartestAttachmentType.Document, 10L * 1024 * 1024);
    }

    private async Task UploadAttachmentAsync(IBrowserFile file, JartestAttachmentType type, long maxBytes)
    {
        if (file is null) return;
        if (file.Size > maxBytes)
        {
            await ToastService.Error($"Tệp \"{file.Name}\" vượt quá dung lượng cho phép.");
            return;
        }

        try
        {
            if (type == JartestAttachmentType.Image) ImageUploading = true;
            else DocumentUploading = true;

            // Mock: không lưu file thật, chỉ giữ metadata + preview URL object.
            var buffer = new byte[Math.Min((int)file.Size, 256 * 1024)];
            await using var stream = file.OpenReadStream(maxBytes);
            await stream.ReadAsync(buffer);

            Model!.Attachments.Add(new JartestAttachmentModel
            {
                JartestId = Model.Id,
                FileName = file.Name,
                FileType = file.ContentType,
                FileSize = file.Size,
                AttachmentType = type,
                PreviewUrl = $"mock://{Guid.NewGuid():N}",
            });

            await ToastService.Success($"Đã đính kèm {file.Name}");
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Upload failed");
            await ToastService.Error("Không thể tải tệp lên.");
        }
        finally
        {
            ImageUploading = false;
            DocumentUploading = false;
            StateHasChanged();
        }
    }

    private void RemoveAttachment(JartestAttachmentModel a)
        => Model!.Attachments.Remove(a);

    private async Task ValidateAndSubmit()
    {
        if (Model is null)
        {
            await ToastService.Error("Không tìm thấy thông tin phiếu Jartest.");
            return;
        }

        ErrorMessage = string.Empty;
        validationResult = await JartestValidator.ValidateAsync(Model);
        if (!validationResult.IsValid) return;
    }

    private async Task SaveDraft()
    {
        if (Model is null) return;
        await ValidateAndSubmit();
        if (validationResult is { IsValid: false }) return;

        if (!ShiftLookup.TryGetValue(Model.ShiftId, out var shift))
        {
            ErrorMessage = "Không tìm thấy ca trực.";
            return;
        }

        Model.PerformedByName = CurrentActor;
        Model.Status = JartestStatus.Draft;

        var result = Model.Id == 0
            ? await JartestService.SaveDraftAsync(Model, CurrentActor)
            : await JartestService.SaveDraftAsync(Model, CurrentActor);

        if (!result.Success)
        {
            ErrorMessage = result.Message;
            return;
        }

        await ToastService.Success(result.Message);
        NavigateBack();
    }

    private async Task SaveAndSync()
    {
        if (Model is null) return;
        await ValidateAndSubmit();
        if (validationResult is { IsValid: false }) return;

        if (!ShiftLookup.TryGetValue(Model.ShiftId, out var shift))
        {
            ErrorMessage = "Không tìm thấy ca trực.";
            return;
        }

        Model.PerformedByName = CurrentActor;
        Model.Status = JartestStatus.Completed;

        var upsert = Model.Id == 0
            ? await JartestService.CreateAsync(Model, CurrentActor)
            : await JartestService.UpdateAsync(Model, CurrentActor);

        if (!upsert.Success)
        {
            ErrorMessage = upsert.Message;
            return;
        }

        var newId = upsert.Success ? Model.Id : 0;
        if (Model.Id == 0 && !string.IsNullOrWhiteSpace(upsert.Message))
        {
            // lấy id từ message không khả thi — load lại qua code.
            var existing = await JartestService.GetJartestsAsync(search: ModelCode.Split(' ')[0]);
            newId = existing.FirstOrDefault()?.Id ?? 0;
        }

        var sync = await JartestService.SyncToOperationLogAsync(newId, CurrentActor);
        if (!sync.Success)
        {
            ErrorMessage = $"Lưu thành công nhưng đồng bộ thất bại: {sync.Message}";
            return;
        }

        await ToastService.Success(upsert.Message + " / " + sync.Message);
        NavigateBack();
    }

    private void NavigateBack() => NavigationManager.NavigateTo("/jartests");
}
