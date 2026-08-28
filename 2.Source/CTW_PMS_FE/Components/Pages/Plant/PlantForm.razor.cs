using BootstrapBlazor.Components;
using CTW_PMS_FE.Components.Components;
using CTW_PMS_FE.Models.Plant;
using CTW_PMS_FE.Services.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace CTW_PMS_FE.Components.Pages.Plant;

public partial class PlantForm : BasePageComponent
{
    [Parameter] public int? Id { get; set; }

    private PlantModel? Plant;
    private FluentValidation.Results.ValidationResult? validationResult;

    protected override async Task OnInitializedAsync()
    {
        try
        {
            LoadingService.IsLoading = true;
            await base.OnInitializedAsync();
            await LoadData();
        }
        catch (Exception ex)
        {
            await ToastService.Error(ex.Message);
            Logger.LogError(ex, "Error loading plant form");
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
            Plant = null;
            if (Id.HasValue)
            {
                var item = await PlantService.GetByIdAsync(Id.Value);
                if (item is null)
                {
                    ErrorMessage = "Không tìm thấy nhà máy.";
                    await ToastService.Error(ErrorMessage);
                    NavigateBack();
                    return;
                }

                Plant = item;
            }
            else
            {
                Plant = new PlantModel
                {
                    IsActive = true
                };
            }
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error loading plant data");
            await ToastService.Error("Không thể tải thông tin nhà máy.");
        }
    }

    private async Task ValidateAndSubmit()
    {
        try
        {
            if (Plant == null)
            {
                await ToastService.Error("Không tìm thấy thông tin nhà máy.");
                NavigateBack();
                return;
            }

            LoadingService.IsLoading = true;

            ErrorMessage = string.Empty;
            validationResult = await PlantValidator.ValidateAsync(Plant);
            if (!validationResult.IsValid)
                return;

            await HandleValidSubmit();
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error saving plant data");
            await ToastService.Error("Không thể lưu thông tin nhà máy.");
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
            if (Plant == null)
            {
                await ToastService.Error("Không tìm thấy thông tin nhà máy.");
                NavigateBack();
                return;
            }

            var result = Id.HasValue ? await PlantService.UpdateAsync(Plant) : await PlantService.CreateAsync(Plant);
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
            Logger.LogError(ex, "Error submitting plant form");
        }
        finally
        {
            LoadingService.IsLoading = false;
        }
    }

    private void NavigateBack() => NavigationManager.NavigateTo("/plants");
}
