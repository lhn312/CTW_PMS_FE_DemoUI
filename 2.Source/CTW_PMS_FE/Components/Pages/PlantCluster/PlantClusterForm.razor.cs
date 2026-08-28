using BootstrapBlazor.Components;
using CTW_PMS_FE.Components.Components;
using CTW_PMS_FE.Models.Plant;
using CTW_PMS_FE.Models.PlantCluster;
using CTW_PMS_FE.Services.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace CTW_PMS_FE.Components.Pages.PlantCluster;

public partial class PlantClusterForm : BasePageComponent
{
    [Parameter] public int? Id { get; set; }

    private PlantClusterModel? PlantCluster;
    private IReadOnlyList<PlantModel> Plants { get; set; } = [];
    private FluentValidation.Results.ValidationResult? validationResult;

    protected override async Task OnInitializedAsync()
    {
        try
        {
            LoadingService.IsLoading = true;
            await base.OnInitializedAsync();
            Plants = await PlantService.GetPlantsAsync(isActive: true);
            await LoadData();
        }
        catch (Exception ex)
        {
            await ToastService.Error(ex.Message);
            Logger.LogError(ex, "Error loading plant cluster form");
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
            PlantCluster = null;
            if (Id.HasValue)
            {
                var item = await PlantClusterService.GetByIdAsync(Id.Value);
                if (item is null)
                {
                    ErrorMessage = "Không tìm thấy cụm nhà máy.";
                    await ToastService.Error(ErrorMessage);
                    NavigateBack();
                    return;
                }

                PlantCluster = item;
            }
            else
            {
                PlantCluster = new PlantClusterModel
                {
                    PlantId = Plants.FirstOrDefault()?.Id ?? 0,
                    IsActive = true
                };
            }
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error loading plant cluster data");
            await ToastService.Error("Không thể tải thông tin cụm nhà máy.");
        }
    }

    private async Task ValidateAndSubmit()
    {
        try
        {
            if (PlantCluster == null)
            {
                await ToastService.Error("Không tìm thấy thông tin cụm nhà máy.");
                NavigateBack();
                return;
            }

            LoadingService.IsLoading = true;

            ErrorMessage = string.Empty;
            validationResult = await PlantClusterValidator.ValidateAsync(PlantCluster);
            if (!validationResult.IsValid)
                return;

            await HandleValidSubmit();
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error saving plant cluster data");
            await ToastService.Error("Không thể lưu thông tin cụm nhà máy.");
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
            if (PlantCluster == null)
            {
                await ToastService.Error("Không tìm thấy thông tin cụm nhà máy.");
                NavigateBack();
                return;
            }

            var result = Id.HasValue ? await PlantClusterService.UpdateAsync(PlantCluster) : await PlantClusterService.CreateAsync(PlantCluster);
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
            Logger.LogError(ex, "Error submitting plant cluster form");
        }
        finally
        {
            LoadingService.IsLoading = false;
        }
    }

    private void NavigateBack() => NavigationManager.NavigateTo("/plant-clusters");
}
