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

public partial class TeamList : BasePageComponent
{
    private IReadOnlyList<TeamModel>? Teams { get; set; } = [];
    private IReadOnlyList<PlantModel> Plants { get; set; } = [];
    private int? PlantFilter = 1;
    private int statusId = -1;

    protected override async Task OnInitializedAsync()
    {
        await base.OnInitializedAsync();
        await Task.WhenAll(LoadPlants(), LoadData());
    }
    private async Task LoadPlants() => Plants = await PlantService.GetPlantsAsync(isActive: true);
    protected override async Task LoadData()
    {
        try
        {
            Teams = null;
            LoadingService.IsLoading = true;
            var response = await TeamService.GetAllAsync(
                Keyword,
                PlantFilter,
                isActive: statusId switch { 1 => true, 0 => false, _ => null },
                pageNumber: CurrentPage,
                pageSize: PageSize);
            Teams = response.Items;
            TotalItems = response.TotalCount;
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error loading team data");
            Teams = [];
            TotalItems = 0;
            await ToastService.Error("Không thể tải danh sách kíp trực.");
        }
        finally
        {
            LoadingService.IsLoading = false;
        }
    }
    private async Task HandleSearch() { CurrentPage = 1; await LoadData(); }
    private async Task OnKeyPress(KeyboardEventArgs e) { if (e.Key == "Enter") await HandleSearch(); }
    protected override async Task ClearFilters()
    {
        statusId = -1;
        await base.ClearFilters();
        await LoadData();
    }
    private void NavigateToCreate() => NavigationManager.NavigateTo("/teams/create");
    private void NavigateToEdit(int id) => NavigationManager.NavigateTo($"/teams/edit/{id}");
    private static string GetLeaderName(TeamModel team) => team.Members.FirstOrDefault(x => x.UserId == team.LeaderUserId)?.FullName ?? "Chưa chọn";
    private async Task DeleteTeam(int id)
    {
        try
        {
            if (await JSRuntime.InvokeAsync<bool>("confirm", new[] { "Bạn có chắc chắn muốn xóa kíp trực này?" }))
            {
                var result = await TeamService.DeleteAsync(id);
                if (result == null || !result.IsSucceeded)
                {
                    await ToastService.Error(result?.Message ?? "Không thể xóa kíp trực.");
                    return;
                }
                await ToastService.Success(result.Message ?? "Xóa kíp trực thành công.");
                await LoadData();
            }
        }
        catch (Exception ex)
        {
            Logger.LogError(ex, "Error deleting team");
            await ToastService.Error("Không thể xóa kíp trực.");
        }
    }
}
