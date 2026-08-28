using BootstrapBlazor.Components;
using CTW_PMS_FE.Components.Components;
using CTW_PMS_FE.Models.FieldGroup;
using CTW_PMS_FE.Services.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;

namespace CTW_PMS_FE.Components.Pages.FieldGroup;

public partial class FieldGroupForm : BasePageComponent
{
    [Parameter] public int? Id { get; set; }

    private FieldGroupModel? FieldGroup;
    private FluentValidation.Results.ValidationResult? validationResult;

    protected override async Task OnInitializedAsync()
    {
        try
        {
            LoadingService.IsLoading = true;
            await base.OnInitializedAsync();
            await LoadData();
            await InitializeFieldGroup();
        }
        catch (Exception ex)
        {
            await ToastService.Error(ex.Message);
            Logger.LogError(ex, "Error loading field group form");
        }
        finally
        {
            LoadingService.IsLoading = false;
        }
    }

    protected override Task LoadData() => Task.CompletedTask;

    private async Task InitializeFieldGroup()
    {
        if (Id.HasValue)
        {
            try
            {
                var item = await FieldGroupService.GetByIdAsync(Id.Value);
                if (item is null)
                {
                    ErrorMessage = "Không tìm thấy nhóm chỉ số.";
                    await ToastService.Error(ErrorMessage);
                    NavigateBack();
                    return;
                }

                FieldGroup = item;
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Error loading field group");
                NavigateBack();
                return;
            }
        }
        else
        {
            FieldGroup = new FieldGroupModel
            {
                DisplayOrder = 1,
                IsActive = true
            };
        }
    }

    private async Task ValidateAndSubmit()
    {
        try
        {
            if (FieldGroup == null)
            {
                await ToastService.Error("Không tìm thấy thông tin nhóm chỉ số.");
                NavigateBack();
                return;
            }

            LoadingService.IsLoading = true;

            ErrorMessage = string.Empty;
            validationResult = await FieldGroupValidator.ValidateAsync(FieldGroup);
            if (!validationResult.IsValid)
                return;

            await HandleValidSubmit();
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error saving field group data");
            await ToastService.Error("Không thể lưu thông tin nhóm chỉ số.");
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
            if (FieldGroup == null)
            {
                await ToastService.Error("Không tìm thấy thông tin nhóm chỉ số.");
                NavigateBack();
                return;
            }

            var result = Id.HasValue
                ? await FieldGroupService.UpdateAsync(FieldGroup)
                : await FieldGroupService.CreateAsync(FieldGroup);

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
            Logger.LogError(ex, "Error submitting field group form");
        }
        finally
        {
            LoadingService.IsLoading = false;
        }
    }

    private void NavigateBack() => NavigationManager.NavigateTo("/field-groups");
}
