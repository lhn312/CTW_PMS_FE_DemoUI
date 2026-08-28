using Blazored.LocalStorage;
using CTW_PMS_FE.Components;
using CTW_PMS_FE.Models;
using CTW_PMS_FE.Models.Auth;
using CTW_PMS_FE.Models.Common;
using CTW_PMS_FE.Models.Shift;
using CTW_PMS_FE.Models.Team;
using CTW_PMS_FE.Models.PlantCluster;
using CTW_PMS_FE.MockData;
using CTW_PMS_FE.Services;
using CTW_PMS_FE.Services.Import;
using CTW_PMS_FE.Services.Interfaces;
using CTW_PMS_FE.Services.Mock;
using CTW_PMS_FE.Validators;
using CTW_PMS_FE.Models.Field;
using CTW_PMS_FE.Models.FieldGroup;
using CTW_PMS_FE.Models.FormTemplate;
using CTW_PMS_FE.Models.Jartest;
using CTW_PMS_FE.Models.JartestTemplate;
using CTW_PMS_FE.Models.Plant;
using FluentValidation;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Server.ProtectedBrowserStorage;
using Microsoft.AspNetCore.DataProtection;
using Microsoft.AspNetCore.HttpOverrides;
using Refit;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddRazorPages();
builder.Services.AddServerSideBlazor()
    .AddCircuitOptions(options =>
    {
        options.DetailedErrors = true; // Th�m d�ng n�y
    }); 
builder.Services.AddBlazoredLocalStorage();
builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddCircuitServicesAccessor();

// Add Memory Cache
builder.Services.AddMemoryCache();

// Add token interceptor
builder.Services.AddTransient<TokenInterceptor>();
// Configure HttpClient with token interceptor
builder.Services.AddRefitClient<IApiEndpoint>()
    .ConfigureHttpClient(c => c.BaseAddress = new Uri(builder.Configuration["ApiSettings:BaseUrl"] ?? "http://localhost:5000"))
    .AddHttpMessageHandler<TokenInterceptor>();

builder.Services.AddRefitClient<IPublicEndpoint>()
    .ConfigureHttpClient(c => c.BaseAddress = new Uri(builder.Configuration["ApiSettings:BaseUrl"] ?? "http://localhost:5000"));

builder.Services.AddRefitClient<IMasterApiEndpoint>()
    .ConfigureHttpClient(c => c.BaseAddress = new Uri(builder.Configuration["ApiSettings:MasterApiUrl"] ?? "http://localhost:3003"))
    .AddHttpMessageHandler<TokenInterceptor>();

// Add data protection
builder.Services.AddDataProtection()
    .PersistKeysToFileSystem(new DirectoryInfo(Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "CTW_PMS_FE")));

// Configure data protection to use the same key for all instances
builder.Services.AddHttpContextAccessor();
builder.Services.AddScoped<ProtectedLocalStorage>();

// Add session support
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(30);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
    options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
});

// Add HttpContextAccessor
builder.Services.AddHttpContextAccessor();

builder.Services.AddAuthentication();
builder.Services.AddCascadingAuthenticationState();

// Register token service
builder.Services.AddScoped<ITokenService, TokenService>();
// Add authentication state provider
builder.Services.AddScoped<AuthenticationStateProvider, CustomAuthStateProvider>();

//Register Options
builder.Services.Configure<AppOptions>(builder.Configuration.GetSection("AppOptions"));

// Register services
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IUserService, UserService>();

builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<IMenuPermissionService, MockMenuPermissionService>();
builder.Services.AddScoped<IMenuService, MockMenuService>();
builder.Services.AddSingleton<IEmployeeService, EmployeeMockService>();
builder.Services.AddSingleton<ShiftMockData>();
builder.Services.AddSingleton<IShiftService, ShiftMockService>();
builder.Services.AddSingleton<TeamMockData>();
builder.Services.AddSingleton<ITeamService, TeamMockService>();
builder.Services.AddSingleton<IPlantClusterService, PlantClusterMockService>();
builder.Services.AddSingleton<ShiftAssignmentMockData>();
builder.Services.AddSingleton<IShiftAssignmentService, ShiftAssignmentMockService>();
builder.Services.AddSingleton<IFieldGroupService, FieldGroupMockService>();
builder.Services.AddSingleton<IScadaTagService, ScadaTagMockService>();
builder.Services.AddSingleton<IPlantScadaService, PlantScadaMockService>();
builder.Services.AddSingleton<IFieldService, FieldMockService>();
builder.Services.AddSingleton<IFieldImportService, FieldImportMockService>();
builder.Services.AddSingleton<IPlantService, PlantMockService>();
builder.Services.AddSingleton<IFormTemplateService, FormTemplateMockService>();
builder.Services.AddSingleton<IJartestTemplateService, JartestTemplateMockService>();
builder.Services.AddSingleton<IJartestService, JartestMockService>();
builder.Services.AddSingleton<IOperationLogService, OperationLogMockService>();
builder.Services.AddScoped<LoadingService>();
// Register validators
builder.Services.AddScoped<IValidator<ChangePasswordModel>, ChangePasswordModelValidator>();
builder.Services.AddScoped<IValidator<MenuPermissionModel>, MenuPermissionValidator>();
builder.Services.AddScoped<IValidator<MenuModel>, MenuValidator>();
builder.Services.AddScoped<IValidator<ShiftModel>, ShiftValidator>();
builder.Services.AddScoped<IValidator<TeamModel>, TeamValidator>();
builder.Services.AddScoped<IValidator<PlantClusterModel>, PlantClusterValidator>();
builder.Services.AddScoped<IValidator<FieldModel>, FieldValidator>();
builder.Services.AddScoped<IValidator<FieldGroupModel>, FieldGroupValidator>();
builder.Services.AddScoped<IValidator<PlantModel>, PlantValidator>();
builder.Services.AddScoped<IValidator<FormTemplateModel>, FormTemplateValidator>();
builder.Services.AddScoped<IValidator<JartestTemplateModel>, JartestTemplateValidator>();
builder.Services.AddScoped<IValidator<JartestModel>, JartestValidator>();
builder.Services.AddDetection();

builder.Services.AddScoped<IValidationService, ValidationService>();

builder.Services.AddBootstrapBlazor(options =>
{
    options.ToastPlacement = BootstrapBlazor.Components.Placement.TopEnd;
    options.ToastDelay = 3000;
});


builder.Services.AddAuthentication("FistAuth")
    .AddScheme<AuthenticationSchemeOptions, FakeAuthHandler>("FistAuth", options => { });
builder.Services.AddAuthorization();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error");
    app.UseHsts();
}
// Important: Session middleware must be before routing and endpoints
app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto | ForwardedHeaders.XForwardedHost
});

app.UseSession();

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAntiforgery();

// Tạm tắt middleware xác thực/phân quyền để chạy app không cần đăng nhập.
// app.UseAuthentication();
// app.UseAuthorization();

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();
