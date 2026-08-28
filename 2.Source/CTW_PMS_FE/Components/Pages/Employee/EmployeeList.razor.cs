using BootstrapBlazor.Components;
using CTW_PMS_FE.Components.Components;
using CTW_PMS_FE.Models.Department;
using CTW_PMS_FE.Models.Employee;
using CTW_PMS_FE.Models.Plant;
using CTW_PMS_FE.Services.Interfaces;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;

namespace CTW_PMS_FE.Components.Pages.Employee;

public partial class EmployeeList : BasePageComponent
{
    private IReadOnlyList<EmployeeModel>? Employees { get; set; } = [];
    private IReadOnlyList<PlantModel> Plants { get; set; } = [];
    private IReadOnlyList<DepartmentModel> Departments { get; set; } = [];
    private int? SelectedPlantId { get; set; } = 1;
    private int? SelectedDepartmentId { get; set; }
    private int statusId = -1;

    protected override async Task OnInitializedAsync()
    {
        await base.OnInitializedAsync();
        await Task.WhenAll(LoadPlants(), LoadDepartments(), LoadData());
    }

    private async Task LoadPlants() => Plants = await PlantService.GetPlantsAsync(isActive: true);
    private async Task LoadDepartments() => Departments = await EmployeeService.GetDepartmentsAsync(SelectedPlantId);

    protected override async Task LoadData()
    {
        try
        {
            Employees = null;
            LoadingService.IsLoading = true;
            var response = await EmployeeService.GetAllAsync(
                Keyword,
                SelectedPlantId,
                SelectedDepartmentId,
                isActive: statusId switch { 1 => true, 0 => false, _ => null },
                pageNumber: CurrentPage,
                pageSize: PageSize);
            Employees = response.Items;
            TotalItems = response.TotalCount;
            CurrentPage = response.PageIndex > 0 ? response.PageIndex : CurrentPage;
            PageSize = response.PageSize > 0 ? response.PageSize : PageSize;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error loading employee data");
            Employees = [];
            TotalItems = 0;
            await ToastService.Error("Không thể tải danh sách nhân viên.");
        }
        finally
        {
            LoadingService.IsLoading = false;
        }
    }

    private async Task HandleSearch()
    {
        CurrentPage = 1;
        await LoadData();
    }

    private async Task HandlePlantChanged()
    {
        SelectedDepartmentId = null;
        CurrentPage = 1;
        await LoadDepartments();
        await LoadData();
    }

    protected override async Task ClearFilters()
    {
        SelectedDepartmentId = null;
        statusId = -1;
        await LoadDepartments();
        await base.ClearFilters();
        await LoadData();
    }

    private async Task OnKeyPress(KeyboardEventArgs e)
    {
        if (e.Key == "Enter")
        {
            await HandleSearch();
        }
    }

    private async Task DeleteEmployee(int id)
    {
        try
        {
            if (await JSRuntime.InvokeAsync<bool>("confirm", new[] { "Bạn có chắc chắn muốn xóa nhân viên này?" }))
            {
                var result = await EmployeeService.DeleteAsync(id);
                if (result == null || !result.IsSucceeded)
                {
                    await ToastService.Error(result?.Message ?? "Không thể xóa nhân viên.");
                    return;
                }

                await ToastService.Success(result.Message ?? "Xóa nhân viên thành công.");
                await LoadData();
            }
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error deleting employee");
            await ToastService.Error("Không thể xóa nhân viên.");
        }
    }
}
