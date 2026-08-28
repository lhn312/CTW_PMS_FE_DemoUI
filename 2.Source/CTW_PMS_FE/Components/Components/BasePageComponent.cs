using BootstrapBlazor.Components;
using CTW_PMS_FE.Constants;
using CTW_PMS_FE.Models;
using CTW_PMS_FE.Services;
using CTW_PMS_FE.Services.Interfaces;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Options;
using Microsoft.JSInterop;

namespace CTW_PMS_FE.Components.Components
{
    public abstract class BasePageComponent : ComponentBase
    {
        protected string Keyword { get; set; }
        protected bool ShowAdvancedFilter { get; set; } = false;
        protected bool IsLoading { get; set; } = false;
        protected int CurrentPage { get; set; } = 1;
        protected int TotalItems { get; set; }
        protected int PageSize { get; set; }
        protected string ErrorMessage { get; set; }

        public Modal? ModalImportFile { get; set; }

        [Inject]
        protected LoadingService LoadingService { get; set; }

        [Inject]
        protected NavigationManager NavigationManager { get; set; }

        [Inject]
        protected IOptions<AppOptions> AppOptions { get; set; }

        [Inject]
        public ToastService ToastService { get; set; }
        [Inject] IJSRuntime JSRuntime { get; set; }
        [Inject] ILogger<BasePageComponent> CommonLogger { get; set; }

        [Inject]
        protected IUserService UserService { get; set; }

        protected List<string> UserRoles { get; private set; } = new();

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            PageSize = AppOptions?.Value.PageSize ?? 10;
            UserRoles = await UserService.GetUserRolesAsync();
        }
        
        public bool CheckIsRole(string role)
        {
            return UserRoles.Contains(RoleNames.Administrators) || UserRoles.Contains(role) || UserRoles.Any(p => p.Contains(role));
        }

        protected bool IsAdmin => CheckIsRole(RoleNames.Administrators);
        protected bool IsManager => IsAdmin || CheckIsRole(RoleNames.Manager);
        protected bool IsLeader => IsAdmin || CheckIsRole(RoleNames.Leader);
        protected bool IsTechnicalStaff => IsAdmin || CheckIsRole(RoleNames.TechnicalStaff);
        protected bool IsDriver => IsAdmin || CheckIsRole(RoleNames.Driver);
        protected bool IsUser => IsAdmin || CheckIsRole(RoleNames.User);
        protected bool IsManagerOrLeader => IsAdmin || IsManager || IsLeader;
        

        protected async Task OnPageSizeChange(int newPageSize)
        {
            PageSize = newPageSize;
            CurrentPage = 1;
            await LoadData();
        }

        protected virtual async Task OnPageChange(int page)
        {
            if (page < 1 || page == CurrentPage)
                return;
            CurrentPage = page;
            await LoadData();
        }

        protected abstract Task LoadData();

        protected void ShowAdvancedFilterChanged(bool isAdvancedFilter)
        {
            ShowAdvancedFilter = isAdvancedFilter;
        }
        protected virtual Task ClearFilters()
        {
            CurrentPage = 1;
            Keyword = string.Empty;
            return Task.CompletedTask;
        }
        protected string GetRelativeDateLabel(DateTime dt)
        {
            var today = DateTime.Today;
            int diff = (today - dt.Date).Days;
            return diff switch
            {
                0 => "Hôm nay",
                1 => "Hôm qua",
                _ when diff > 1 => $"{diff} ngày trước",
                _ => dt.ToString("dd/MM/yyyy")
            };
        }

        public static string GetLastNameEmployee(string? fullName)
        {
            if (string.IsNullOrWhiteSpace(fullName))
                return string.Empty;

            var parts = fullName.Trim().Split(' ');

            return string.Join(" ", parts.TakeLast(2));
        }
    }
}
