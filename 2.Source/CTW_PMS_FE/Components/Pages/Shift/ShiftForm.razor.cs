using BootstrapBlazor.Components;
using CTW_PMS_FE.Components.Components;
using CTW_PMS_FE.Models.Plant;
using CTW_PMS_FE.Models.PlantCluster;
using CTW_PMS_FE.Models.Shift;
using CTW_PMS_FE.Models.Team;
using CTW_PMS_FE.Services.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;

namespace CTW_PMS_FE.Components.Pages.Shift;

public partial class ShiftForm : BasePageComponent
{
    [Parameter] public int? Id { get; set; }

    private ShiftModel? Shift;
    private const int CurrentPlantId = 1;
    private IReadOnlyList<PlantModel> Plants = [];
    private FluentValidation.Results.ValidationResult? validationResult;

    protected override async Task OnInitializedAsync()
    {
        try
        {
            LoadingService.IsLoading = true;
            await base.OnInitializedAsync();
            await LoadData();
            await InitializeShift();
        }
        catch (Exception ex)
        {
            await ToastService.Error(ex.Message);
            Logger.LogError(ex, "Error loading shift form");
        }
        finally
        {
            LoadingService.IsLoading = false;
        }
    }

    protected override async Task LoadData()
    {
        try
        {
            Plants = await PlantService.GetPlantsAsync(isActive: true);
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error loading reference data");
            await ToastService.Error("Không thể tải thông tin nhà máy.");
        }
    }

    private async Task InitializeShift()
    {
        if (Id.HasValue)
        {
            try
            {
                var item = await ShiftService.GetByIdAsync(Id.Value);
                if (item is null)
                {
                    ErrorMessage = "Không tìm thấy ca trực.";
                    await ToastService.Error(ErrorMessage);
                    NavigateBack();
                    return;
                }

                Shift = item;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error loading shift");
                NavigateBack();
                return;
            }
        }
        else
        {
            Shift = new ShiftModel
            {
                PlantId = CurrentPlantId,
                StartTime = new(0, 0),
                EndTime = new(0, 0),
                IsActive = true
            };
        }

    }

    private async Task ValidateAndSubmit()
    {
        try
        {
            if (Shift == null)
            {
                await ToastService.Error("Không tìm thấy thông tin ca trực.");
                NavigateBack();
                return;
            }

            LoadingService.IsLoading = true;

            ErrorMessage = string.Empty;
            validationResult = await ShiftValidator.ValidateAsync(Shift);
            if (!validationResult.IsValid)
                return;

            await HandleValidSubmit();
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error saving shift data");
            await ToastService.Error("Không thể lưu thông tin ca trực.");
        }
        finally
        {
            LoadingService.IsLoading = false;
        }
    }

    private async Task HandleValidSubmit()
    {
        try
        {
            LoadingService.IsLoading = true;
            if (Shift == null)
            {
                await ToastService.Error("Không tìm thấy thông tin ca trực.");
                NavigateBack();
                return;
            }

            var result = Id.HasValue ? await ShiftService.UpdateAsync(Shift) : await ShiftService.CreateAsync(Shift);
            if (!result.Success)
            {
                ErrorMessage = result.Message;
                await ToastService.Error(result.Message);
                return;
            }

            await ToastService.Success(result.Message);
            NavigateBack();
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error submitting shift form");
        }
        finally
        {
            LoadingService.IsLoading = false;
        }
    }

    private void NavigateBack() => NavigationManager.NavigateTo("/shifts");
}
