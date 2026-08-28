using BootstrapBlazor.Components;
using CTW_PMS_FE.Components.Components;
using CTW_PMS_FE.Models.Employee;
using CTW_PMS_FE.Models.Plant;
using CTW_PMS_FE.Models.PlantCluster;
using CTW_PMS_FE.Models.Shift;
using CTW_PMS_FE.Models.Team;
using CTW_PMS_FE.Services.Interfaces;
using FluentValidation;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Web;

namespace CTW_PMS_FE.Components.Pages.Team;

public partial class TeamForm : BasePageComponent
{
    [Parameter] public int? Id { get; set; }
    private TeamModel? Team;
    private IReadOnlyList<PlantModel> Plants { get; set; } = [];
    private IReadOnlyList<EmployeeModel> PlantEmployees = [];
    private bool ShowEmployeePicker;
    private string EmployeeKeyword = string.Empty;
    private string DepartmentFilter = string.Empty;
    private readonly HashSet<string> SelectedUserIds = [];
    private FluentValidation.Results.ValidationResult? validationResult;
    private IEnumerable<string> Departments => PlantEmployees.Select(x => x.DepartmentName).Distinct().OrderBy(x => x);
    private IEnumerable<EmployeeModel> FilteredEmployees => PlantEmployees.Where(x =>
        (string.IsNullOrWhiteSpace(EmployeeKeyword) ||
         x.EmployeeCode.Contains(EmployeeKeyword, StringComparison.OrdinalIgnoreCase) ||
         x.FullName.Contains(EmployeeKeyword, StringComparison.CurrentCultureIgnoreCase))
        && (string.IsNullOrWhiteSpace(DepartmentFilter) || x.DepartmentName == DepartmentFilter));
    protected override async Task OnInitializedAsync()
    {
        await base.OnInitializedAsync();
        Plants = await PlantService.GetPlantsAsync();
        await LoadData();
    }
    protected override async Task LoadData()
    {
        try
        {
            LoadingService.IsLoading = true;
            Team = null;
            ErrorMessage = string.Empty;
            validationResult = null;
            ShowEmployeePicker = false;
            SelectedUserIds.Clear();
            if (Id.HasValue)
            {
                var item = await TeamService.GetByIdAsync(Id.Value);
                if (item is null) { await ToastService.Error("Không tìm thấy kíp trực."); NavigateBack(); return; }
                Team = item;
                PlantEmployees = await EmployeeService.GetEmployeesAsync(plantId: Team.PlantId);
            }
            else
            {
                Team = new TeamModel { PlantId = Plants.FirstOrDefault()?.Id ?? 0, IsActive = true };
                PlantEmployees = [];
            }
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error loading team data");
            await ToastService.Error("Không thể tải thông tin kíp trực.");
        }
        finally
        {
            LoadingService.IsLoading = false;
        }
    }

    private async Task PlantChanged(ChangeEventArgs e)
    {
        if (Team is null) return;
        Team.PlantId = int.TryParse(e.Value?.ToString(), out var value) ? value : 0;
        Team.Members.Clear(); Team.LeaderUserId = null;
        PlantEmployees = Team.PlantId == 0 ? [] : await EmployeeService.GetEmployeesAsync(plantId: Team.PlantId);
        ClearValidationError("PlantId");
    }
    private async Task OpenEmployeePicker()
    {
        if (Team is null) return;
        PlantEmployees = await EmployeeService.GetEmployeesAsync(plantId: Team.PlantId);
        EmployeeKeyword = string.Empty; DepartmentFilter = string.Empty; SelectedUserIds.Clear(); ShowEmployeePicker = true;
    }
    private void CloseEmployeePicker() => ShowEmployeePicker = false;
    private void ToggleEmployee(string? userId, bool selected)
    {
        if (string.IsNullOrWhiteSpace(userId))
        {
            return;
        }

        if (selected)
        {
            SelectedUserIds.Add(userId);
        }
        else
        {
            SelectedUserIds.Remove(userId);
        }
    }
    private void ConfirmEmployees()
    {
        if (Team is null) return;
        foreach (var employee in PlantEmployees.Where(x => x.UserId is not null && SelectedUserIds.Contains(x.UserId)))
            TeamService.AddMember(
                Team,
                new TeamMemberModel
                {
                    UserId = employee.UserId!,
                    EmployeeCode = employee.EmployeeCode,
                    FullName = employee.FullName,
                    DepartmentName = employee.DepartmentName
                });
        SelectedUserIds.Clear(); ShowEmployeePicker = false;
    }
    private void RemoveMember(string userId)
    {
        if (Team is not null) TeamService.RemoveMember(Team, userId);
    }
    private void SelectLeader(string userId)
    {
        if (Team is null) return;
        TeamService.SelectLeader(Team, userId);
        ClearValidationError("LeaderUserId");
    }
    private async Task ValidateAndSubmit()
    {
        if (Team is null)
        {
            await ToastService.Error("Không tìm thấy thông tin kíp trực.");
            NavigateBack();
            return;
        }

        ErrorMessage = string.Empty;
        validationResult = await TeamValidator.ValidateAsync(Team);
        if (!validationResult.IsValid) return;
        await HandleValidSubmit();
    }

    private async Task HandleValidSubmit()
    {
        try
        {
            if (Team is null)
            {
                await ToastService.Error("Không tìm thấy thông tin kíp trực.");
                NavigateBack();
                return;
            }

            LoadingService.IsLoading = true;
            var result = Id.HasValue ? await TeamService.UpdateAsync(Team) : await TeamService.CreateAsync(Team);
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
            Logger.LogError(ex, "Error saving team data");
            await ToastService.Error("Không thể lưu thông tin kíp trực.");
        }
        finally
        {
            LoadingService.IsLoading = false;
        }
    }
    private void NavigateBack() => NavigationManager.NavigateTo("/teams");
    private void ClearValidationError(string field) => validationResult?.Errors.RemoveAll(x => x.PropertyName == field);
}
