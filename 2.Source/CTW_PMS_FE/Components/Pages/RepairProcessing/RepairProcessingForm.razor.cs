//using BootstrapBlazor.Components;
//using CTW_RMS_FE.Components.Pages.Common.CauseType;
//using CTW_RMS_FE.Enums;
//using CTW_RMS_FE.Helper;
//using CTW_RMS_FE.Models;
//using CTW_RMS_FE.Models.Common;
//using CTW_RMS_FE.Models.Equiment;
//using CTW_RMS_FE.Models.Location;
//using CTW_RMS_FE.Models.Notification;
//using CTW_RMS_FE.Models.Repair;
//using CTW_RMS_FE.Models.RepairDamagedMaterial;
//using CTW_RMS_FE.Models.Vehicle;
//using CTW_RMS_FE.Resources;
//using CTW_RMS_FE.Services;
//using CTW_RMS_FE.Services.Interfaces;
//using CTW_RMS_FE.Validators;
//using FluentValidation;
//using FluentValidation.Internal;
//using FluentValidation.Results;
//using Microsoft.AspNetCore.Components;
//using Microsoft.AspNetCore.Components.Forms;
//using Microsoft.JSInterop;
//using System.Globalization;
//using System.Text.Json;

//namespace CTW_RMS_FE.Components.Pages.RepairProcessing
//{
//    public partial class RepairProcessingForm
//    {
//        [Inject] private IJSRuntime JSRuntime { get; set; }
//        [Inject] IRepairService RepairService { get; set; }
//        [Inject] INotificationService NotificationService { get; set; }

//        [Inject] IUserService UserService { get; set; }
//        [Inject] IEmployeeService EmployeeService { get; set; }
//        [Inject] IEquipmentService EquipmentService { get; set; }
//        [Inject] IRepairEquipmentService RepairEquipmentService { get; set; }
//        [Inject] IVehicleService VehicleService { get; set; }
//        [Inject] IRepairVehicleService RepairVehicleService { get; set; }
//        [Inject] IQLKHService QLKHService { get; set; }
//        [Inject] IDuongPhoService DuongPhoService { get; set; }
//        [Inject] IKDCService KDCService { get; set; }
//        [Inject] IPhuongXaService PhuongXaService { get; set; }
//        [Inject] ICauseTypeService CauseTypeService { get; set; }
//        [Inject] IDamagedMaterialService DamagedMaterialService { get; set; }
//        [Inject] IDamagedMaterialTypeService DamagedMaterialTypeService { get; set; }
//        [Inject] IDiameterService DiameterService { get; set; }
//        [Inject] ISurfaceTypeService SurfaceTypeService { get; set; }
//        [Inject] RepairProcessingValidator RepairValidator { get; set; }
//        [Inject] ILogger<RepairModel> Logger { get; set; }
//        [Inject] private IValidationService ValidationService { get; set; }

//        [Parameter]
//        public int? Id { get; set; }

//        [Parameter]
//        [SupplyParameterFromQuery(Name = "NotificationId")]
//        public long NotificationId { get; set; }

//        private RepairModel? repair;
//        private List<EmployeeModel>? employees;
//        private IEnumerable<SelectedItem>? employeesSelectItem;
//        private List<string> selectedEmployeeValuesList { get; set; } = new();
//        private List<EquipmentModel>? equipments;
//        private List<VehicleModel>? vehicles;
//        private List<KhuVucModel>? khuVucs;
//        private List<DuongPhoModel>? duongPhos;
//        private List<KDCModel>? kdcs;
//        private List<PhuongXaModel>? phuongXas;
//        private List<DMAModel>? dmas;
//        private List<CauseTypeModel>? causeTypes;
//        private List<DamagedMaterialModel>? damagedMaterials;
//        private List<DamagedMaterialTypeModel>? damagedMaterialTypes;
//        private List<DiameterModel>? diameters;
//        private List<SurfaceTypeModel>? surfaceTypes;
//        private Dictionary<string, string> validationErrors = new();
//        private ValidationResult validationResult = new ValidationResult();
//        private string ErrorMesssage = string.Empty;
//        private string Username = string.Empty;
//        private string? _currentUserId;
//        private List<string> WorkContentSuggestions { get; } = Enum.GetValues<WorkContentEnum>()
//            .Select(item => item.GetDescription())
//            .ToList();

//        private bool clearDetailsBeforeImport = false;
//        private string messageImport = string.Empty;

//        public Guid inputFileId = Guid.NewGuid();
//        private List<string> ErrorImport;
//        private int? employeeId { get; set; } = -1;
//        // Batch add employees
//        private string selectedEmployeeValues { get; set; } = string.Empty;
//        private DateTime? employeeStartTime { get; set; }
//        private DateTime? employeeEndTime { get; set; }
//        private string? employeeNote { get; set; }
//        private DateTime? equipmentStartTime { get; set; }
//        private DateTime? equipmentEndTime { get; set; }
//        private int? equipmentId { get; set; } = -1;
//        private int? vehicleId { get; set; } = -1;
//        private int? damagedMaterialId { get; set; } = -1;
//        private int? damagedMaterialTypeId { get; set; } = -1;
//        private int? diameterId { get; set; } = -1;

//        private int? duongPhoId { get; set; } = -1;
//        private int? PhuongXaId { get; set; } = -1;
//        private int? kdcId { get; set; } = -1;
//        private string maDMA { get; set; } = "-1";
//        private int? scopeId { get; set; } = -1;
//        private DateTime? affectedAreaStartTime { get; set; }
//        private DateTime? affectedAreaEndTime { get; set; }
//        private bool isDMAOption { get; set; } = false;

//        // Mobile collapse state cho form nhập liệu (chỉ áp dụng trên mobile)
//        private bool showAddDamagedMaterialForm { get; set; } = false;
//        private bool showAddStockOutDetailForm { get; set; } = false;
//        private bool showAddVehicleForm { get; set; } = false;
//        private bool showAddAffectedAreaForm { get; set; } = false;
//        private bool showAddEmployeeForm { get; set; } = false;
//        private bool showAddEquipmentForm { get; set; } = false;

//        // WMS - Vật tư sửa chữa
//        private List<MaterialModel>? listMaterials;
//        private List<ConditionModel>? listConditions;
//        private long? selectedMaterialId { get; set; }
//        private int? selectedConditionId { get; set; } = 1;
//        private decimal stockOutQuantity { get; set; } = 1;

//        // Modal tìm kiếm notification
//        private Modal? ModalSearchNotification { get; set; }

//        // Modal xem ảnh chi tiết
//        private Modal? ModalImagePreview { get; set; }
//        private List<NotificationModel>? notifications;
//        private string searchNotificationKeyword = string.Empty;
//        private string searchNotificationCreatedDateRangeString = string.Empty;
//        private DateTimeRangeValue searchNotificationCreatedDateRangeValue = new();
//        private string? searchNotificationMaKV;

//        //Phân quyền chỉnh sửa — form read-only chỉ khi đã lưu hoàn thành trên server (không phụ thuộc tick tạm)
//        private bool IsPersistedCompleted { get; set; }
//        private string? originalRepairNo;
//        private bool IsDone => IsPersistedCompleted;
//        private bool IsAccepted => repair?.AcceptedStatus == true;
//        private bool CanEditUser => (IsUser || IsManagerOrLeader) && !IsDone;
//        private bool CanEditDriver => (IsDriver || IsManagerOrLeader) && !IsDone;
//        private bool CanEditStaff => (IsTechnicalStaff || IsManagerOrLeader) && !IsDone;
//        private bool CanEditLeader => IsManagerOrLeader && !IsDone;
//        private bool CanEditManager => IsManager && !IsAccepted;

//        protected override async Task OnInitializedAsync()
//        {
//            try
//            {
//                LoadingService.IsLoading = true;
//                await base.OnInitializedAsync();
//                await LoadData();
//                await InitializeRepair();
//            }
//            catch (Exception ex)
//            {
//                await ToastService.Error(ex.Message);
//                Logger.LogError(ex, "Error loading work order");
//            }
//            finally
//            {
//                LoadingService.IsLoading = false;
//            }
//        }

//        protected override async Task LoadData()
//        {
//            try
//            {
//                var getEmployeesTask = EmployeeService.GetAllAsync();
//                var getEquipmentsTask = EquipmentService.GetAllAsync();
//                var getVehiclesTask = VehicleService.GetAllAsync();
//                var getUsernameTask = UserService.GetUserNameAsync();
//                var getCurrentUserIdTask = UserService.GetClaimValueAsync("sub");
//                //var getKhuVucsTask = QLKHService.GetKhuVucsAsync();
//                var getDuongPhosTask = DuongPhoService.GetAllAsync("", 1);
//                var getKdcsTask = KDCService.GetAllAsync("", 1);
//                var getPhuongXasTask = PhuongXaService.GetAllAsync("", 1);
//                var getDMAsTask = QLKHService.GetDMAsAsync();
//                var getCauseTypesTask = CauseTypeService.GetAllAsync("", 1);
//                var getDamagedMaterialsTask = DamagedMaterialService.GetAllAsync("", 1);
//                var getDamagedMaterialTypesTask = DamagedMaterialTypeService.GetAllAsync("", 1);
//                var getDiametersTask = DiameterService.GetAllAsync("", 1);
//                var getMaterialsTask = RepairService.GetMaterialsAsync();
//                var getConditionsTask = RepairService.GetConditionsAsync();
//                var getSurfaceTypesTask = SurfaceTypeService.GetAllAsync();

//                await Task.WhenAll(getEmployeesTask, getEquipmentsTask, getVehiclesTask, getUsernameTask,
//                    getCurrentUserIdTask,
//                    getDuongPhosTask, getKdcsTask, getPhuongXasTask,
//                    getDMAsTask,
//                    getCauseTypesTask, getDamagedMaterialsTask, getDamagedMaterialTypesTask, getDiametersTask,
//                    getMaterialsTask, getConditionsTask, getSurfaceTypesTask);

//                Username = getUsernameTask.Result ?? string.Empty;
//                _currentUserId = getCurrentUserIdTask.Result;
//                employees = getEmployeesTask.Result;
//                employeesSelectItem = employees?.Select(p => new SelectedItem
//                {
//                    Value = p.Id.ToString(),
//                    Text = $"{p.Name} - {((PositionEnum)p.PositionId).GetDescription()}"
//                }).ToList();

//                equipments = getEquipmentsTask.Result;
//                vehicles = getVehiclesTask.Result;
//                //khuVucs = getKhuVucsTask.Result;
//                duongPhos = getDuongPhosTask.Result;
//                kdcs = getKdcsTask.Result;
//                phuongXas = getPhuongXasTask.Result;
//                dmas = getDMAsTask.Result;
//                causeTypes = getCauseTypesTask.Result;
//                damagedMaterials = getDamagedMaterialsTask.Result;
//                damagedMaterialTypes = getDamagedMaterialTypesTask.Result;
//                diameters = getDiametersTask.Result;
//                listMaterials = getMaterialsTask.Result;
//                listConditions = getConditionsTask.Result;
//                surfaceTypes = getSurfaceTypesTask.Result;
//            }
//            catch (Exception ex)
//            {
//                Logger.LogError(ex, "Error loading reference data");
//                await ToastService.Error(RepairResource.ReferenceDataLoadError);
//            }
//        }

//        private async Task LoadNextRepairNo()
//        {
//            try
//            {
//                if (repair == null)
//                    return;

//                var nextRepairNo = await RepairService.GetNextRepairNoAsync(repair.RepairDate);
//                if (!string.IsNullOrWhiteSpace(nextRepairNo))
//                {
//                    repair.RepairNo = nextRepairNo;
//                    originalRepairNo = repair.RepairNo;
//                    StateHasChanged();
//                }
//            }
//            catch (Exception ex)
//            {
//                Logger.LogError(ex, "Error loading next work order number");
//                await ToastService.Warning(RepairResource.AutoRepairNoGenerateFailed);
//            }
//        }

//        private async Task OnRepairDateChanged()
//        {
//            try
//            {
//                if (!Id.HasValue && repair != null)
//                {
//                    await LoadNextRepairNo();
//                }
//            }
//            catch (Exception ex)
//            {
//                Logger.LogError(ex, "Error handling work order date change");
//            }
//        }

//        private ValidationContext<RepairModel> CreateRepairValidationContext(params string[] ruleSets)
//        {
//            var context = ruleSets.Length > 0
//                ? new ValidationContext<RepairModel>(repair!, new PropertyChain(), new RulesetValidatorSelector(ruleSets))
//                : new ValidationContext<RepairModel>(repair!);

//            context.RootContextData["CheckDuplicateRepairNo"] =
//                HasDocumentNoChanged(repair?.RepairNo, originalRepairNo);
//            return context;
//        }

//        private static bool HasDocumentNoChanged(string? currentNo, string? originalNo)
//        {
//            return !string.Equals(
//                currentNo?.Trim(),
//                originalNo?.Trim(),
//                StringComparison.OrdinalIgnoreCase);
//        }

//        private async Task InitializeRepair()
//        {
//            if (Id.HasValue)
//            {
//                try
//                {
//                    var RepairResult = await RepairService.GetByIdAsync(Id.Value);
//                    if (RepairResult == null)
//                    {
//                        await ToastService.Error(RepairResource.RepairInfoNotFound);
//                        NavigateBack();
//                        return;
//                    }

//                    repair = RepairResult;
//                    originalRepairNo = repair.RepairNo;
//                    repair.WorkLevel = repair?.WorkLevel != null ? (int)repair.WorkLevel : null;
//                    repair.IsCompleted = repair.IsCompleted;
//                    repair.IsAccepted = repair.IsAccepted;
//                    repair.CompletedStatus = repair.IsCompleted;
//                    repair.AcceptedStatus = repair.IsAccepted;
//                    IsPersistedCompleted = repair.CompletedStatus == true;
//                    repair.WorkContent = repair.WorkContent ?? WorkContentEnum.SuaChuaOngBe.GetDescription();

//                    repair.AfterRepairImages ??= new List<string>();

//                    if (!string.IsNullOrWhiteSpace(repair.AfterRepairImage)
//                        && !repair.AfterRepairImages.Any())
//                    {
//                        repair.AfterRepairImages.Add(repair.AfterRepairImage);
//                    }

//                    repair.BeforeRepairImages ??= new List<string>();

//                    if (!string.IsNullOrWhiteSpace(repair.BeforeRepairImage)
//                        && !repair.BeforeRepairImages.Any())
//                    {
//                        try
//                        {
//                            var deserialized = JsonSerializer.Deserialize<List<string>>(repair.BeforeRepairImage);
//                            if (deserialized != null && deserialized.Any())
//                            {
//                                repair.BeforeRepairImages = deserialized;
//                            }
//                            else
//                            {
//                                repair.BeforeRepairImages.Add(repair.BeforeRepairImage);
//                            }
//                        }
//                        catch
//                        {
//                            repair.BeforeRepairImages.Add(repair.BeforeRepairImage);
//                        }
//                    }

//                    // Ensure Property is initialized
//                    if (repair.Property == null)
//                    {
//                        repair.Property = new RepairPropertyModel();
//                    }

//                    // Ensure Notification is initialized
//                    if (repair.Notification == null)
//                    {
//                        repair.Notification = new RepairNotificationModel();
//                    }

//                    // Ensure Notification is initialized
//                    if (repair.Notification.Location == null)
//                    {
//                        repair.Notification.Location = new LocationModel();
//                    }
//                    // Ensure Notification is initialized
//                    if (repair.StockOutInfo == null)
//                    {
//                        repair.StockOutInfo = new StockOutMaterialResultDto();
//                    }

//                    //map employee
//                    var Notiemployee = employees.FirstOrDefault(e => e.Id == repair.Notification.EmployeeId);
//                    if (Notiemployee != null)
//                    {
//                        repair.Notification.EmployeeName = Notiemployee.Name;
//                        repair.Notification.EmployeeCode = Notiemployee.Code;
//                    }

//                    // Map employee information for repair.Employees
//                    if (repair.Employees != null && repair.Employees.Any() && employees != null)
//                    {
//                        foreach (var repairEmployee in repair.Employees)
//                        {
//                            var employee = employees.FirstOrDefault(e => e.Id == repairEmployee.EmployeeId);
//                            if (employee != null)
//                            {
//                                repairEmployee.EmployeeName = employee.Name;
//                                repairEmployee.PhoneNumber = employee.PhoneNumber;
//                                repairEmployee.PositionId = employee.PositionId;
//                            }
//                        }
//                    }

//                    // Ensure Equipments is initialized
//                    if (repair.Equipments == null)
//                    {
//                        repair.Equipments = new List<RepairEquipmentModel>();
//                    }

//                    // Ensure Vehicles is initialized
//                    if (repair.Vehicles == null)
//                    {
//                        repair.Vehicles = new List<RepairVehicleModel>();
//                    }

//                    // Ensure AffectedAreas is initialized
//                    if (repair.AffectedAreas == null)
//                    {
//                        repair.AffectedAreas = new List<RepairAffectedAreaModel>();
//                    }
//                    else if (repair.AffectedAreas.Any())
//                    {
//                        foreach (var area in repair.AffectedAreas)
//                        {
//                            area.Location ??= new LocationModel();

//                            // Resolve TENDMA từ danh sách DMA dựa vào MADMA
//                            if (!string.IsNullOrWhiteSpace(area.MADMA) && dmas != null)
//                            {
//                                var matchedDma = dmas.FirstOrDefault(d => string.Equals(d.MADMA?.Trim(), area.MADMA?.Trim()));
//                                if (matchedDma != null)
//                                {
//                                    area.DMA ??= new DMAModel();
//                                    area.DMA.MADMA = matchedDma.MADMA;
//                                    area.DMA.TENDMA = matchedDma.TENDMA;
//                                    area.DMA.MAKV = matchedDma.MAKV;
//                                }
//                                else
//                                {
//                                    area.DMA ??= new DMAModel();
//                                    area.DMA.MADMA = area.MADMA;
//                                }
//                            }
//                        }
//                    }

//                    // Ensure DamagedMaterials is initialized
//                    if (repair.DamagedMaterials == null)
//                    {
//                        repair.DamagedMaterials = new List<RepairDamagedMaterialModel>();
//                    }

//                    repair.StockOutInfo.StockOutDetails ??= new List<RepairStockOutDetailModel>();

//                    if (repair?.Notification?.IssueType != null && repair.Property.CauseTypeId == null)
//                    {
//                        if (repair.Notification.IssueType == 1)
//                        {
//                            var cause = causeTypes?.FirstOrDefault(c => c.Name == "Tác động bên ngoài");
//                            if (cause != null)
//                                repair.Property.CauseTypeId = cause.Id;
//                        }
//                        else if (repair.Notification.IssueType == 2)
//                        {
//                            var cause = causeTypes?.FirstOrDefault(c => c.Name == "Công trình");
//                            if (cause != null)
//                                repair.Property.CauseTypeId = cause.Id;
//                        }
//                    }
//                }
//                catch (Exception ex)
//                {
//                    Logger.LogError(ex, "Error loading stock in");
//                    NavigateBack();
//                }
//            }
//            else
//            {
//                var userName = await UserService.GetUserNameAsync();
//                repair = new RepairModel
//                {
//                    IsCompleted = false,
//                    IsAccepted = false,
//                    Employees = new List<RepairEmployeeModel>(),
//                    Equipments = new List<RepairEquipmentModel>(),
//                    AffectedAreas = new List<RepairAffectedAreaModel>(),
//                    DamagedMaterials = new List<RepairDamagedMaterialModel>(),
//                    StockOutInfo = new StockOutMaterialResultDto(),
//                    Property = new RepairPropertyModel(),
//                    Notification = new RepairNotificationModel(),
//                    CreatedUserName = userName,
//                    CreatedDate = DateTime.Now,
//                    RepairDate = DateTime.Now,
//                    WorkContent = WorkContentEnum.SuaChuaOngBe.GetDescription(),
//                };

//                repair.WorkLevel = null;

//                await LoadNextRepairNo();
//                IsPersistedCompleted = false;
//            }
//        }

//        private DateTimeRangeValue ParseDateRange(string dateRangeString)
//        {
//            if (string.IsNullOrWhiteSpace(dateRangeString))
//            {
//                return new DateTimeRangeValue();
//            }

//            var separators = new[] { " đến ", " to ", " - ", " đến " };
//            string[] dates = Array.Empty<string>();

//            foreach (var sep in separators)
//            {
//                var parts = dateRangeString.Split(sep, StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);
//                if (parts.Length == 2)
//                {
//                    dates = parts;
//                    break;
//                }
//            }

//            if (dates.Length != 2)
//            {
//                Logger.LogWarning("Invalid date range format: {DateRangeString}", dateRangeString);
//                return new DateTimeRangeValue();
//            }

//            if (DateTime.TryParseExact(dates[0].Trim(), "dd/MM/yyyy", CultureInfo.GetCultureInfo("vi-VN"), DateTimeStyles.None, out var startDate)
//                && DateTime.TryParseExact(dates[1].Trim(), "dd/MM/yyyy", CultureInfo.GetCultureInfo("vi-VN"), DateTimeStyles.None, out var endDate))
//            {
//                if (startDate <= endDate)
//                {
//                    return new DateTimeRangeValue { Start = startDate, End = endDate };
//                }

//                Logger.LogWarning("Invalid date range: start date {StartDate} is after end date {EndDate}", startDate, endDate);
//                return new DateTimeRangeValue();
//            }

//            Logger.LogWarning("Failed to parse date range: {DateRangeString}", dateRangeString);
//            return new DateTimeRangeValue();
//        }

//        private async Task ValidateRepair()
//        {
//            if (repair == null)
//                return;

//            try
//            {
//                validationResult = await RepairValidator.ValidateAsync(CreateRepairValidationContext());
//                StateHasChanged();
//            }
//            catch (Exception ex)
//            {
//                Logger.LogError(ex, "Error validating work order");
//            }
//        }

//        private async Task ValidateAndSubmit()
//        {
//            try
//            {
//                if (repair == null)
//                {
//                    await ToastService.Error(RepairResource.RepairInfoMissing);
//                    NavigateBack();
//                    return;
//                }

//                if ((repair.IsAccepted ?? false) && !(repair.IsCompleted ?? false))
//                {
//                    await ToastService.Warning(RepairResource.RepairNotCompletedCannotAccept);
//                    return;
//                }

//                LoadingService.IsLoading = true;
//                validationErrors.Clear();

//                var ruleSets = new List<string> { "default" };

//                if (IsManagerOrLeader && repair.IsCompleted == true)
//                {
//                    ruleSets.Add("Staff");
//                    ruleSets.Add("User");
//                    ruleSets.Add("Driver");
//                }
//                else
//                {
//                    if (IsTechnicalStaff)
//                    {
//                        ruleSets.Add("Staff");
//                    }

//                    if (IsUser)
//                    {
//                        ruleSets.Add("User");
//                    }

//                    if (IsDriver)
//                    {
//                        ruleSets.Add("Driver");
//                    }
//                }

//                var finalRuleSets = ruleSets.Distinct().ToArray();

//                validationResult = await RepairValidator.ValidateAsync(CreateRepairValidationContext(finalRuleSets));

//                // Validate bổ sung cho các trường hợp đặc biệt (overlap time, duplicate)
//                if (IsUser || IsManagerOrLeader)
//                {
//                    ValidateEmployeeWorkTime();
//                    ValidateEquipmentUsageTime();
//                }

//                if (IsDriver || IsManagerOrLeader)
//                {
//                    ValidateVehicleUsageTime();
//                }

//                if (IsManagerOrLeader)
//                {
//                    ValidateAffectedAreaTime();
//                }

//                // Hiển thị validation errors nếu có
//                if (!validationResult.IsValid)
//                {
//                    foreach (var error in validationResult.Errors)
//                    {
//                        validationErrors[error.PropertyName] = error.ErrorMessage;
//                    }
//                    StateHasChanged();
//                    await Task.Delay(100);
//                    await JSRuntime.InvokeVoidAsync("focusFirstInvalidField");
//                    return;
//                }

//                await HandleValidSubmit();
//            }
//            catch (Exception ex)
//            {
//                Logger.LogError(ex, "Error saving work order");
//                await ToastService.Error(RepairResource.RepairSaveError);
//            }
//            finally
//            {
//                LoadingService.IsLoading = false;
//            }
//        }

//        private void AddValidationFailure(string propertyName, string errorMessage)
//        {
//            if (!validationResult.Errors.Any(e => e.PropertyName == propertyName))
//            {
//                validationResult.Errors.Add(new ValidationFailure(propertyName, errorMessage));
//            }
//        }

//        private bool ValidateEmployeeTimeAfterCheckDate(DateTime? startTime, DateTime? endTime, string startTimePropertyName, string endTimePropertyName)
//        {
//            var checkDateEnd = repair?.Notification?.CheckDateEnd;
//            if (!checkDateEnd.HasValue)
//            {
//                return true;
//            }

//            var isValid = true;
//            var formattedCheckDate = checkDateEnd.Value.ToString("dd/MM/yyyy HH:mm");

//            if (startTime.HasValue && startTime.Value <= checkDateEnd.Value)
//            {
//                AddValidationFailure(
//                    startTimePropertyName,
//                    $"Thời gian bắt đầu thi công phải sau ngày kiểm tra ({formattedCheckDate})");
//                isValid = false;
//            }

//            if (endTime.HasValue && endTime.Value <= checkDateEnd.Value)
//            {
//                AddValidationFailure(
//                    endTimePropertyName,
//                    $"Thời gian kết thúc thi công phải sau ngày kiểm tra ({formattedCheckDate})");
//                isValid = false;
//            }

//            return isValid;
//        }

//        private (DateTime MinStartTime, DateTime MaxEndTime)? GetEmployeeWorkTimeRange()
//        {
//            var employeeTimes = repair?.Employees?
//                .Where(x => x.StartTime.HasValue && x.EndTime.HasValue)
//                .ToList();

//            if (employeeTimes == null || !employeeTimes.Any())
//            {
//                return null;
//            }

//            return (
//                employeeTimes.Min(x => x.StartTime!.Value),
//                employeeTimes.Max(x => x.EndTime!.Value));
//        }

//        private void ValidateEmployeeWorkTime()
//        {
//            if (repair?.Employees == null || !repair.Employees.Any())
//                return;

//            for (int index = 0; index < repair.Employees.Count; index++)
//            {
//                var employee = repair.Employees[index];
//                var startTimePropertyName = $"Employees[{index}].StartTime";
//                var endTimePropertyName = $"Employees[{index}].EndTime";

//                if (!employee.StartTime.HasValue)
//                    continue;

//                var tenNhanVien = employee.EmployeeName ?? $"Nhân viên ID {employee.EmployeeId}";

//                var timeValidationResult = ValidateThoiGianThucHien(
//                    employee.EmployeeId,
//                    tenNhanVien,
//                    employee.StartTime.Value,
//                    employee.EndTime,
//                    employee
//                );

//                if (!timeValidationResult.IsValid && !string.IsNullOrEmpty(timeValidationResult.ErrorMessage))
//                {
//                    AddValidationFailure(startTimePropertyName, timeValidationResult.ErrorMessage);
//                    AddValidationFailure(endTimePropertyName, timeValidationResult.ErrorMessage);
//                }
//            }
//        }

//        //validate trùng thời gian sử dụng thiết bị
//        public TimeValidationResult ValidateThoiGianSuDungThietBi(int idThietBi, string tenThietBi, DateTime thoiGianBatDau, DateTime? thoiGianKetThuc, RepairEquipmentModel? excludeEquipment = null)
//        {
//            // 1. Validate thời gian bắt đầu
//            if (thoiGianBatDau == default)
//            {
//                return TimeValidationResult.Fail(RepairResource.TimeStartRequired);
//            }

//            // 2. Validate thời gian kết thúc > thời gian bắt đầu
//            if (thoiGianKetThuc.HasValue && thoiGianKetThuc.Value <= thoiGianBatDau)
//            {
//                return TimeValidationResult.Fail(RepairResource.TimeEndAfterStartRequired);
//            }

//            // 3. Validate thời gian sử dụng không quá 24 giờ
//            if (thoiGianKetThuc.HasValue)
//            {
//                var hours = (thoiGianKetThuc.Value - thoiGianBatDau).TotalHours;
//                if (hours > 24)
//                {
//                    return TimeValidationResult.Fail(RepairResource.EquipmentUsageOver24Hours);
//                }
//            }

//            // 4. LỌC CHỈ LẤY CÁC LẦN SỬ DỤNG CỦA CÙNG THIẾT BỊ
//            var employeeWorkTimeRange = GetEmployeeWorkTimeRange();
//            if (!employeeWorkTimeRange.HasValue)
//            {
//                return TimeValidationResult.Fail("Vui lòng nhập thời gian thi công của công nhân trước khi nhập thời gian sử dụng thiết bị");
//            }

//            var minEmployeeStartTime = employeeWorkTimeRange.Value.MinStartTime;
//            var maxEmployeeEndTime = employeeWorkTimeRange.Value.MaxEndTime;
//            if (thoiGianBatDau < minEmployeeStartTime || thoiGianBatDau > maxEmployeeEndTime
//                || (thoiGianKetThuc.HasValue && (thoiGianKetThuc.Value < minEmployeeStartTime || thoiGianKetThuc.Value > maxEmployeeEndTime)))
//            {
//                return TimeValidationResult.Fail(
//                    $"Thời gian sử dụng thiết bị phải nằm trong khoảng thời gian thi công của công nhân ({minEmployeeStartTime:dd/MM/yyyy HH:mm} - {maxEmployeeEndTime:dd/MM/yyyy HH:mm})");
//            }

//            var danhSachCuaThietBi = (repair?.Equipments ?? new List<RepairEquipmentModel>())
//                .Where(x => x.EquipmentId == idThietBi)                           // Chỉ lấy của thiết bị này
//                .Where(x => excludeEquipment == null || x != excludeEquipment)   // Loại trừ record đang validate
//                .ToList();

//            // Nếu thiết bị này chưa có lần sử dụng nào -> hợp lệ
//            if (!danhSachCuaThietBi.Any())
//            {
//                return TimeValidationResult.Success();
//            }

//            // 5. Kiểm tra có lần sử dụng đang mở không (khi thêm mới không có thời gian kết thúc)
//            if (!thoiGianKetThuc.HasValue)
//            {
//                var lanSuDungDangMo = danhSachCuaThietBi.FirstOrDefault(x => !x.EndTime.HasValue);

//                if (lanSuDungDangMo != null)
//                {
//                    return TimeValidationResult.Fail(string.Format(
//                        RepairResource.EquipmentUsageOpenEndedConflictFormat,
//                        tenThietBi,
//                        lanSuDungDangMo.StartTime?.ToString("HH:mm dd/MM/yyyy") ?? "N/A"));
//                }
//            }

//            // 6. Kiểm tra overlap với từng lần sử dụng của thiết bị này
//            foreach (var existing in danhSachCuaThietBi)
//            {
//                if (existing.StartTime.HasValue &&
//                    IsOverlapping(thoiGianBatDau, thoiGianKetThuc, existing.StartTime.Value, existing.EndTime))
//                {
//                    var existingTime = FormatTimeRange(existing.StartTime.Value, existing.EndTime);

//                    return TimeValidationResult.Fail(string.Format(
//                        RepairResource.EquipmentUsageOverlapFormat,
//                        tenThietBi,
//                        existingTime));
//                }
//            }

//            return TimeValidationResult.Success();
//        }

//        private void ValidateEquipmentUsageTime()
//        {
//            if (repair?.Equipments == null || !repair.Equipments.Any())
//                return;

//            for (int index = 0; index < repair.Equipments.Count; index++)
//            {
//                var equipment = repair.Equipments[index];
//                var startTimePropertyName = $"Equipments[{index}].StartTime";
//                var endTimePropertyName = $"Equipments[{index}].EndTime";

//                if (!equipment.StartTime.HasValue)
//                    continue;

//                var tenThietBi = equipment.EquipmentName ?? $"Thiết bị ID {equipment.EquipmentId}";

//                var timeValidationResult = ValidateThoiGianSuDungThietBi(
//                    equipment.EquipmentId,
//                    tenThietBi,
//                    equipment.StartTime.Value,
//                    equipment.EndTime,
//                    equipment
//                );

//                if (!timeValidationResult.IsValid && !string.IsNullOrEmpty(timeValidationResult.ErrorMessage))
//                {
//                    AddValidationFailure(startTimePropertyName, timeValidationResult.ErrorMessage);
//                    AddValidationFailure(endTimePropertyName, timeValidationResult.ErrorMessage);
//                }
//            }
//        }

//        private void ValidateVehicleUsageTime()
//        {
//            if (repair?.Vehicles == null || !repair.Vehicles.Any())
//                return;

//            // Gán lại Order theo thứ tự từng xe trước khi validate
//            var groupedByVehicle = repair.Vehicles
//                .GroupBy(v => v.VehicleId);

//            foreach (var group in groupedByVehicle)
//            {
//                int order = 1;
//                foreach (var v in group)
//                {
//                    v.Order = order++;
//                }
//            }

//            for (int index = 0; index < repair.Vehicles.Count; index++)
//            {
//                var vehicle = repair.Vehicles[index];

//                // Tìm các dòng của cùng xe, sắp xếp theo Order
//                var sameVehicleRows = repair.Vehicles
//                    .Where(v => v.VehicleId == vehicle.VehicleId)
//                    .OrderBy(v => v.Order)
//                    .ToList();

//                var currentOrder = vehicle.Order;
//                var globalIndex = repair.Vehicles.IndexOf(vehicle);

//                // Validate Điểm xuất phát (Order == 1)
//                if (currentOrder == 1 && string.IsNullOrWhiteSpace(vehicle.StartLocation))
//                {
//                    var prop = $"Vehicles[{globalIndex}].StartLocation";
//                    if (!validationResult.Errors.Any(e => e.PropertyName == prop))
//                        validationResult.Errors.Add(new FluentValidation.Results.ValidationFailure(prop,
//                            "Điểm xuất phát không được rỗng"));
//                }

//                // Validate Điểm đến (tất cả các dòng)
//                if (string.IsNullOrWhiteSpace(vehicle.EndLocation))
//                {
//                    var prop = $"Vehicles[{globalIndex}].EndLocation";
//                    if (!validationResult.Errors.Any(e => e.PropertyName == prop))
//                        validationResult.Errors.Add(new FluentValidation.Results.ValidationFailure(prop,
//                            "Điểm đến không được rỗng"));
//                }

//                // Validate số đồng hồ km >= 0
//                if (vehicle.CurrentOdo.HasValue && vehicle.CurrentOdo.Value < 0)
//                {
//                    var prop = $"Vehicles[{globalIndex}].CurrentOdo";
//                    if (!validationResult.Errors.Any(e => e.PropertyName == prop))
//                        validationResult.Errors.Add(new FluentValidation.Results.ValidationFailure(prop,
//                            "Số đồng hồ km phải lớn hơn hoặc bằng 0"));
//                }

//                // Validate km điểm đến >= Điểm xuất phát
//                if (currentOrder == 1
//                    && vehicle.StartOdo.HasValue
//                    && vehicle.CurrentOdo.HasValue
//                    && vehicle.CurrentOdo.Value < vehicle.StartOdo.Value)
//                {
//                    var prop = $"Vehicles[{globalIndex}].CurrentOdo";
//                    if (!validationResult.Errors.Any(e => e.PropertyName == prop))
//                        validationResult.Errors.Add(new FluentValidation.Results.ValidationFailure(
//                            prop,
//                            $"Số km không được nhỏ hơn số km của Điểm xuất phát ({vehicle.StartOdo.Value:N0} km)"));
//                }

//                // Validate km của điểm đến >= km của dòng trước (theo Order)
//                if (vehicle.CurrentOdo.HasValue && currentOrder > 1)
//                {
//                    var prevRow = sameVehicleRows.FirstOrDefault(v => v.Order == currentOrder - 1);
//                    if (prevRow?.CurrentOdo.HasValue == true
//                        && vehicle.CurrentOdo.Value < prevRow.CurrentOdo.Value)
//                    {
//                        var prevLabel = $"Điểm đến {currentOrder - 1}";
//                        var prop = $"Vehicles[{globalIndex}].CurrentOdo";
//                        if (!validationResult.Errors.Any(e => e.PropertyName == prop))
//                            validationResult.Errors.Add(new FluentValidation.Results.ValidationFailure(prop,
//                                $"Số km không được nhỏ hơn số km của {prevLabel} ({prevRow.CurrentOdo.Value:N0} km)"));
//                    }
//                }
//            }
//        }

//        private async Task HandleValidSubmit()
//        {
//            try
//            {
//                LoadingService.IsLoading = true;
//                if (repair == null)
//                {
//                    await ToastService.Error(RepairResource.RepairInfoMissing);
//                    NavigateBack();
//                    return;
//                }

//                // Đảm bảo RepairId được set cho tất cả DamagedMaterials
//                if (repair.DamagedMaterials != null && repair.DamagedMaterials.Any())
//                {
//                    foreach (var dm in repair.DamagedMaterials)
//                    {
//                        dm.RepairId = repair.Id > 0 ? repair.Id : 0;
//                    }
//                }

//                // Đảm bảo RepairId được set cho tất cả AffectedAreas
//                if (repair.AffectedAreas != null && repair.AffectedAreas.Any())
//                {
//                    foreach (var affectedArea in repair.AffectedAreas)
//                    {
//                        affectedArea.RepairId = repair.Id > 0 ? repair.Id : 0;
//                    }
//                }

//                if (repair.Property != null && repair.DamagedMaterials != null && repair.DamagedMaterials.Any())
//                {
//                    var firstDamagedMaterial = repair.DamagedMaterials.First();
//                    repair.Property.DamagedMaterialId = firstDamagedMaterial.DamagedMaterialId > 0 ? firstDamagedMaterial.DamagedMaterialId : null;
//                    repair.Property.DamagedMaterialTypeId = firstDamagedMaterial.DamagedMaterialTypeId > 0 ? firstDamagedMaterial.DamagedMaterialTypeId : null;
//                    repair.Property.DiameterId = firstDamagedMaterial.DiameterId > 0 ? firstDamagedMaterial.DiameterId : null;
//                    repair.Property.DamagedMaterial = firstDamagedMaterial.DamagedMaterialName;
//                    repair.Property.DamagedMaterialType = firstDamagedMaterial.DamagedMaterialTypeName;
//                    repair.Property.Diameter = firstDamagedMaterial.DiameterName;
//                }
//                else if (repair.Property != null)
//                {
//                    // Nếu không có vật tư nào, clear các field cũ
//                    repair.Property.DamagedMaterialId = null;
//                    repair.Property.DamagedMaterialTypeId = null;
//                    repair.Property.DiameterId = null;
//                    repair.Property.DamagedMaterial = null;
//                    repair.Property.DamagedMaterialType = null;
//                    repair.Property.Diameter = null;
//                }

//                if (repair.AfterRepairImages != null && repair.AfterRepairImages.Any())
//                {
//                    repair.AfterRepairImage = repair.AfterRepairImages.FirstOrDefault();
//                }
//                else
//                {
//                    repair.AfterRepairImage = null;
//                }

//                if (repair.BeforeRepairImages != null && repair.BeforeRepairImages.Any())
//                {
//                    repair.BeforeRepairImage = JsonSerializer.Serialize(repair.BeforeRepairImages);
//                }
//                else
//                {
//                    repair.BeforeRepairImage = null;
//                }

//                // Always send an explicit material list to BE (empty list when no material is selected)
//                repair.StockOutInfo ??= new StockOutMaterialResultDto();
//                repair.StockOutInfo.StockOutDetails ??= new List<RepairStockOutDetailModel>();
//                if (repair.StockOutInfo.AllowEmptyMaterialList == true)
//                {
//                    repair.StockOutInfo.StockOutDetails = new List<RepairStockOutDetailModel>();
//                }

//                if (repair?.IsAccepted ?? false)
//                {
//                    var confirmed = await JSRuntime.InvokeAsync<bool>("confirm",
//                        RepairResource.ConfirmAcceptRepair);
//                    if (!confirmed)
//                    {
//                        return;
//                    }
//                }
//                else if (repair?.IsCompleted ?? false)
//                {
//                    var confirmed = await JSRuntime.InvokeAsync<bool>("confirm",
//                        RepairResource.ConfirmCompleteRepair);
//                    if (!confirmed)
//                    {
//                        return;
//                    }
//                }

//                repair.CompletedStatus = repair.IsCompleted;
//                repair.AcceptedStatus = repair.IsAccepted;

//                ApiResult<RepairModel>? res = null;
//                if (!Id.HasValue)
//                {
//                    //res = await RepairService.CreateAsync(repair);
//                    await ToastService.Error(RepairResource.RepairUpdateFailed);
//                    return;
//                }
//                else
//                {
//                    res = await RepairService.UpdateAsync(Id.Value, repair);
//                }

//                if (res == null || !res.IsSucceeded)
//                {
//                    if (res != null && res.Message != null)
//                    {
//                        ErrorMesssage = res.Message;
//                    }

//                    await ToastService.Error(RepairResource.RepairUpdateFailed);
//                    return;
//                }

//                IsPersistedCompleted = repair.CompletedStatus == true;
//                originalRepairNo = repair.RepairNo;
//                await ToastService.Success(RepairResource.RepairUpdateSuccess);
//                NavigateBack();
//            }
//            catch (Exception ex)
//            {
//                Logger.LogError(ex, RepairResource.UpdateDataError);
//            }
//            finally
//            {
//                LoadingService.IsLoading = false;
//            }
//        }

//        private Task OnCompletedCheckboxChanged(bool? value)
//        {
//            if (repair == null)
//            {
//                return Task.CompletedTask;
//            }

//            repair.CompletedStatus = value;
//            if (value == true)
//            {
//                repair.CompletedDate = DateTime.Today;
//            }
//            else
//            {
//                repair.CompletedDate = null;
//            }

//            StateHasChanged();
//            return Task.CompletedTask;
//        }

//        private Task OnAcceptedCheckboxChanged(bool? value)
//        {
//            if (repair == null)
//            {
//                return Task.CompletedTask;
//            }

//            if (value == true)
//            {
//                repair.AcceptedDate = DateTime.Today;
//            }
//            else
//            {
//                repair.AcceptedDate = null;
//            }

//            StateHasChanged();
//            return Task.CompletedTask;
//        }


//        private void NavigateBack()
//        {
//            NavigationManager.NavigateTo("/repair");
//        }

//        private async Task AddEmployee(int employeeId)
//        {
//            try
//            {
//                if (repair == null)
//                {
//                    await ToastService.Error(RepairResource.RepairInfoMissing);
//                    NavigateBack();
//                    return;
//                }

//                LoadingService.IsLoading = true;

//                var employee = employees?.FirstOrDefault(e => e.Id == employeeId);
//                if (employee == null)
//                {
//                    await ToastService.Error(RepairResource.EmployeeNotFound);
//                    return;
//                }

//                var firstEmployee = repair.Employees?
//                    .Where(e => e.AssignedDate.HasValue)
//                    .OrderBy(e => e.AssignedDate)
//                    .FirstOrDefault();
//                var startTime = firstEmployee?.StartTime;
//                var endTime = firstEmployee?.EndTime;

//                var repairEmployee = new RepairEmployeeModel
//                {
//                    EmployeeId = employee.Id,
//                    EmployeeName = employee.Name,
//                    PhoneNumber = employee.PhoneNumber,
//                    PositionId = employee.PositionId,
//                    RepairId = repair.Id > 0 ? repair.Id : 0,
//                    AssignedDate = DateTime.Now,
//                    AssignedByUsername = Username,
//                    StartTime = startTime,
//                    EndTime = endTime
//                };
//                repair.Employees?.Add(repairEmployee);

//                if (repair.Employees != null && repair.Employees.Count > 0)
//                {
//                    repair.Employees = repair.Employees
//                                        .OrderBy(e => (e.EmployeeName ?? string.Empty).Trim().Split(' ').Last() ?? string.Empty)
//                                        .ToList();
//                }

//                validationResult = new ValidationResult();
//                StateHasChanged();
//                await ToastService.Success("Thêm nhân viên thành công.");

//            }
//            catch (Exception ex)
//            {
//                Logger.LogError(ex, "Error adding detail");
//                await ToastService.Error(RepairResource.EmployeeAddError);
//            }
//            finally
//            {
//                LoadingService.IsLoading = false;
//            }
//        }

//        private async Task AddMultipleEmployees()
//        {
//            try
//            {
//                if (repair == null)
//                {
//                    await ToastService.Error(RepairResource.RepairInfoMissing);
//                    NavigateBack();
//                    return;
//                }

//                // Clear previous validation errors for EmployeeDetail
//                validationResult.Errors.RemoveAll(e => e.PropertyName.StartsWith("EmployeeDetail."));

//                bool hasError = false;
//                bool hasSelectedEmployees = selectedEmployeeValuesList != null && selectedEmployeeValuesList.Any();

//                if (employeeStartTime == null)
//                {
//                    validationResult.Errors.Add(new FluentValidation.Results.ValidationFailure("EmployeeDetail.StartTime", RepairResource.TimeStartRequired));
//                    hasError = true;
//                }

//                if (employeeEndTime == null)
//                {
//                    validationResult.Errors.Add(new FluentValidation.Results.ValidationFailure("EmployeeDetail.EndTime", RepairResource.TimeEndRequired));
//                    hasError = true;
//                }

//                if (employeeStartTime.HasValue && employeeEndTime.HasValue && employeeEndTime.Value <= employeeStartTime.Value)
//                {
//                    validationResult.Errors.Add(new FluentValidation.Results.ValidationFailure("EmployeeDetail.EndTime", RepairResource.TimeEndAfterStartRequired));
//                    hasError = true;
//                }

//                if (!ValidateEmployeeTimeAfterCheckDate(
//                    employeeStartTime,
//                    employeeEndTime,
//                    "EmployeeDetail.StartTime",
//                    "EmployeeDetail.EndTime"))
//                {
//                    hasError = true;
//                }

//                // Nếu không chọn nhân viên và danh sách hiện tại cũng trống thì báo lỗi
//                if (!hasSelectedEmployees && (repair.Employees == null || !repair.Employees.Any()))
//                {
//                    validationResult.Errors.Add(new FluentValidation.Results.ValidationFailure("EmployeeDetail.EmployeeId", RepairResource.EmployeeNotFound));
//                    hasError = true;
//                }

//                if (hasError)
//                {
//                    StateHasChanged();
//                    return;
//                }

//                LoadingService.IsLoading = true;

//                // Nếu không chọn nhân viên mới -> áp dụng khung giờ cho tất cả nhân viên hiện có trong danh sách
//                if (!hasSelectedEmployees)
//                {
//                    foreach (var existingEmployee in repair.Employees!)
//                    {
//                        existingEmployee.StartTime = employeeStartTime;
//                        existingEmployee.EndTime = employeeEndTime;
//                        existingEmployee.Note = employeeNote;
//                    }

//                    validationResult = new ValidationResult();
//                    StateHasChanged();
//                }
//                else
//                {
//                    var employeeIds = selectedEmployeeValuesList!
//                        .Select(s => int.TryParse(s, out var id) ? id : (int?)null)
//                        .Where(id => id.HasValue)
//                        .Select(id => id.Value)
//                        .ToList();

//                    if (!employeeIds.Any())
//                    {
//                        validationResult.Errors.Add(new FluentValidation.Results.ValidationFailure("EmployeeDetail.EmployeeId", RepairResource.EmployeeNotFound));
//                        StateHasChanged();
//                        return;
//                    }

//                    int addedCount = 0;
//                    foreach (var empId in employeeIds)
//                    {
//                        var employee = employees?.FirstOrDefault(e => e.Id == empId);
//                        if (employee == null) continue;

//                        var repairEmployee = new RepairEmployeeModel
//                        {
//                            EmployeeId = employee.Id,
//                            EmployeeName = employee.Name,
//                            PhoneNumber = employee.PhoneNumber,
//                            PositionId = employee.PositionId,
//                            RepairId = repair.Id > 0 ? repair.Id : 0,
//                            AssignedDate = DateTime.Now,
//                            AssignedByUsername = Username,
//                            StartTime = employeeStartTime,
//                            EndTime = employeeEndTime,
//                            Note = employeeNote
//                        };
//                        repair.Employees?.Add(repairEmployee);
//                        addedCount++;
//                    }

//                    if (repair.Employees != null && repair.Employees.Any())
//                    {
//                        repair.Employees = repair.Employees
//                            .OrderBy(e => GetLastNameEmployee(e.EmployeeName))
//                            .ThenBy(e => e.EmployeeName)
//                            .ToList();
//                    }

//                    // Reset selections
//                    selectedEmployeeValues = string.Empty;
//                    employeeNote = null;
//                    validationResult = new ValidationResult();
//                    StateHasChanged();

//                    if (addedCount > 0)
//                    {
//                        await ToastService.Success($"Thêm {addedCount} nhân viên thành công.");
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                Logger.LogError(ex, "Error adding multiple employees");
//                await ToastService.Error(RepairResource.EmployeeAddError);
//            }
//            finally
//            {
//                LoadingService.IsLoading = false;
//            }
//        }

//        private async Task RemoveEmployee(RepairEmployeeModel employee)
//        {
//            try
//            {
//                if (repair == null)
//                {
//                    await ToastService.Error(RepairResource.RepairInfoMissing);
//                    NavigateBack();
//                    return;
//                }

//                // Chỉ áp dụng với role rms_user (không phải admin/manager/leader)
//                if (!IsAdmin && !IsManagerOrLeader && CheckIsRole(CTW_RMS_FE.Constants.RoleNames.User))
//                {
//                    var currentEmployee = employees?.FirstOrDefault(e => e.UserId == _currentUserId);
//                    if (currentEmployee != null)
//                    {
//                        var remainingCount = repair.Employees
//                            .Count(e => e != employee && e.EmployeeId == currentEmployee.Id);
//                        if (remainingCount == 0)
//                        {
//                            await ToastService.Error(RepairResource.CannotRemoveLastSelfEmployee);
//                            return;
//                        }
//                    }
//                }

//                repair.Employees.Remove(employee);
//            }
//            catch (Exception e)
//            {
//                Logger.LogError(e, "Error remove detail");
//                await ToastService.Error(RepairResource.EmployeeRemoveError);
//            }
//        }

//        private static string GetLastNameEmployee(string? fullName)
//        {
//            if (string.IsNullOrWhiteSpace(fullName))
//                return string.Empty;

//            var parts = fullName.Trim().Split(' ');

//            return string.Join(" ", parts.TakeLast(2));
//        }

//        private async Task AddEquipment(int equipmentId)
//        {
//            try
//            {
//                if (repair == null)
//                {
//                    await ToastService.Error(RepairResource.RepairInfoMissing);
//                    NavigateBack();
//                    return;
//                }

//                // Clear previous validation errors for EquipmentDetail
//                validationResult.Errors.RemoveAll(e => e.PropertyName.StartsWith("EquipmentDetail."));

//                bool hasError = false;
//                EquipmentModel? equipment = null;

//                if (equipmentId <= 0)
//                {
//                    validationResult.Errors.Add(new FluentValidation.Results.ValidationFailure("EquipmentDetail.EquipmentId", RepairResource.EquipmentNotFound));
//                    hasError = true;
//                }
//                else
//                {
//                    equipment = equipments?.FirstOrDefault(e => e.Id == equipmentId);
//                    if (equipment == null)
//                    {
//                        validationResult.Errors.Add(new FluentValidation.Results.ValidationFailure("EquipmentDetail.EquipmentId", RepairResource.EquipmentNotFound));
//                        hasError = true;
//                    }
//                }

//                if (equipmentStartTime == null)
//                {
//                    validationResult.Errors.Add(new FluentValidation.Results.ValidationFailure("EquipmentDetail.StartTime", RepairResource.TimeStartRequired));
//                    hasError = true;
//                }

//                if (equipmentEndTime == null)
//                {
//                    validationResult.Errors.Add(new FluentValidation.Results.ValidationFailure("EquipmentDetail.EndTime", RepairResource.TimeEndRequired));
//                    hasError = true;
//                }

//                if (equipmentStartTime.HasValue && equipmentEndTime.HasValue && equipmentEndTime.Value <= equipmentStartTime.Value)
//                {
//                    validationResult.Errors.Add(new FluentValidation.Results.ValidationFailure("EquipmentDetail.EndTime", RepairResource.TimeEndAfterStartRequired));
//                    hasError = true;
//                }

//                if (!hasError && equipment != null && equipmentStartTime.HasValue)
//                {
//                    var timeValidationResult = ValidateThoiGianSuDungThietBi(
//                        equipment.Id,
//                        equipment.Name,
//                        equipmentStartTime.Value,
//                        equipmentEndTime);

//                    if (!timeValidationResult.IsValid && !string.IsNullOrEmpty(timeValidationResult.ErrorMessage))
//                    {
//                        AddValidationFailure("EquipmentDetail.StartTime", timeValidationResult.ErrorMessage);
//                        AddValidationFailure("EquipmentDetail.EndTime", timeValidationResult.ErrorMessage);
//                        hasError = true;
//                    }
//                }

//                if (hasError)
//                {
//                    StateHasChanged();
//                    return;
//                }

//                LoadingService.IsLoading = true;

//                var repairEquipment = new RepairEquipmentModel
//                {
//                    EquipmentId = equipment!.Id,
//                    EquipmentName = equipment.Name,
//                    EquipmentCode = equipment.Code,
//                    RepairId = repair.Id > 0 ? repair.Id : 0,
//                    CreatedDate = DateTime.UtcNow,
//                    CreatedUserName = Username,
//                    StartTime = equipmentStartTime,
//                    EndTime = equipmentEndTime,
//                    Note = null
//                };
//                repair.Equipments ??= new List<RepairEquipmentModel>();
//                repair.Equipments.Add(repairEquipment);

//                // Reset selections & clear validation errors
//                equipmentId = -1;
//                equipmentStartTime = null;
//                equipmentEndTime = null;
//                validationResult = new ValidationResult();
//                StateHasChanged();
//                await ToastService.Success("Thêm thiết bị thành công.");
//            }
//            catch (Exception ex)
//            {
//                Logger.LogError(ex, "Error adding equipment");
//                await ToastService.Error(RepairResource.EquipmentAddError);
//            }
//            finally
//            {
//                LoadingService.IsLoading = false;
//            }
//        }

//        private async Task RemoveEquipment(RepairEquipmentModel repairEquipment)
//        {
//            try
//            {
//                if (repair == null || repair.Equipments == null)
//                {
//                    await ToastService.Error(RepairResource.RepairInfoMissing);
//                    NavigateBack();
//                    return;
//                }
//                repair.Equipments.Remove(repairEquipment);
//                StateHasChanged();
//            }
//            catch (Exception e)
//            {
//                Logger.LogError(e, "Error remove equipment");
//                await ToastService.Error(RepairResource.EquipmentRemoveError);
//            }
//        }

//        private async Task AddVehicle(int vehicleId)
//        {
//            try
//            {
//                if (repair == null)
//                {
//                    await ToastService.Error(RepairResource.RepairInfoMissing);
//                    NavigateBack();
//                    return;
//                }

//                LoadingService.IsLoading = true;

//                var vehicle = vehicles?.FirstOrDefault(e => e.Id == vehicleId);
//                if (vehicle == null)
//                {
//                    await ToastService.Error(RepairResource.VehicleNotFound);
//                    return;
//                }

//                repair.Vehicles ??= new List<RepairVehicleModel>();

//                // Lấy các dòng của xe, sắp xếp theo Order
//                var existingForVehicle = repair.Vehicles
//                    .Where(v => v.VehicleId == vehicle.Id)
//                    .OrderBy(v => v.Order)
//                    .ToList();

//                var nextRowOrder = existingForVehicle.Count + 1;

//                // newStartLocation = previousEndLocation
//                var prevEndLocation = existingForVehicle.LastOrDefault()?.EndLocation;

//                var repairVehicle = new RepairVehicleModel
//                {
//                    VehicleId = vehicle.Id,
//                    VehicleName = vehicle.Name,
//                    VehicleCode = vehicle.Code,
//                    RepairId = repair.Id > 0 ? repair.Id : 0,
//                    Order = nextRowOrder,
//                    CreatedDate = DateTime.UtcNow,
//                    CreatedUserName = Username,
//                    StartLocation = nextRowOrder == 1 ? null : prevEndLocation,
//                    EndLocation = null,
//                    StartOdo = vehicle.CurrentKm ?? 1,
//                    CurrentOdo = null,
//                    Note = null
//                };
//                repair.Vehicles.Add(repairVehicle);
//                // Clear validation result khi thêm xe để không hiển thị lỗi cũ
//                validationResult = new ValidationResult();
//                StateHasChanged();
//                await ToastService.Success("Thêm xe thành công.");
//            }
//            catch (Exception ex)
//            {
//                Logger.LogError(ex, "Error adding vehicle");
//                await ToastService.Error(RepairResource.VehicleAddError);
//            }
//            finally
//            {
//                LoadingService.IsLoading = false;
//            }
//        }

//        private async Task RemoveVehicle(RepairVehicleModel repairVehicle)
//        {
//            try
//            {
//                if (repair == null || repair.Vehicles == null)
//                {
//                    await ToastService.Error(RepairResource.RepairInfoMissing);
//                    NavigateBack();
//                    return;
//                }
//                repair.Vehicles.Remove(repairVehicle);
//                StateHasChanged();
//            }
//            catch (Exception e)
//            {
//                Logger.LogError(e, "Error remove vehicle");
//                await ToastService.Error(RepairResource.VehicleRemoveError);
//            }
//        }

//        private void ValidateAffectedAreaTime()
//        {
//            if (repair?.AffectedAreas == null || !repair.AffectedAreas.Any())
//                return;

//            for (int index = 0; index < repair.AffectedAreas.Count; index++)
//            {
//                var area = repair.AffectedAreas[index];

//                var startTimePropertyName = $"AffectedAreas[{index}].StartTime";
//                var endTimePropertyName = $"AffectedAreas[{index}].EndTime";
//                var scopePropertyName = $"AffectedAreas[{index}].Scope";

//                if (!area.StartTime.HasValue)
//                {
//                    var existingStartError = validationResult.Errors.FirstOrDefault(e => e.PropertyName == startTimePropertyName);
//                    if (existingStartError == null)
//                    {
//                        validationResult.Errors.Add(new FluentValidation.Results.ValidationFailure(startTimePropertyName,
//                            RepairResource.TimeStartRequired));
//                    }
//                }

//                if (!area.EndTime.HasValue)
//                {
//                    var existingEndError = validationResult.Errors.FirstOrDefault(e => e.PropertyName == endTimePropertyName);
//                    if (existingEndError == null)
//                    {
//                        validationResult.Errors.Add(new FluentValidation.Results.ValidationFailure(endTimePropertyName,
//                            RepairResource.TimeEndRequired));
//                    }
//                }

//                if (area.StartTime.HasValue && area.EndTime.HasValue && area.EndTime.Value <= area.StartTime.Value)
//                {
//                    var existingStartError = validationResult.Errors.FirstOrDefault(e => e.PropertyName == startTimePropertyName);
//                    if (existingStartError == null)
//                    {
//                        validationResult.Errors.Add(new FluentValidation.Results.ValidationFailure(startTimePropertyName,
//                            RepairResource.TimeEndAfterStartRequired));
//                    }

//                    var existingEndError = validationResult.Errors.FirstOrDefault(e => e.PropertyName == endTimePropertyName);
//                    if (existingEndError == null)
//                    {
//                        validationResult.Errors.Add(new FluentValidation.Results.ValidationFailure(endTimePropertyName,
//                            RepairResource.TimeEndAfterStartRequired));
//                    }
//                }

//                if (!area.Scope.HasValue || area.Scope.Value <= 0)
//                {
//                    var existingScopeError = validationResult.Errors.FirstOrDefault(e => e.PropertyName == scopePropertyName);
//                    if (existingScopeError == null)
//                    {
//                        validationResult.Errors.Add(new FluentValidation.Results.ValidationFailure(scopePropertyName,
//                            RepairResource.AffectedAreaScopeRequired));
//                    }
//                }
//            }
//        }

//        private async Task AddDamagedMaterial()
//        {
//            try
//            {
//                if (repair == null)
//                {
//                    await ToastService.Error(RepairResource.RepairInfoMissing);
//                    NavigateBack();
//                    return;
//                }

//                // Clear previous validation errors for DamagedMaterialDetail
//                validationResult.Errors.RemoveAll(e => e.PropertyName.StartsWith("DamagedMaterialDetail."));

//                bool hasError = false;

//                if (!damagedMaterialId.HasValue || damagedMaterialId <= 0)
//                {
//                    validationResult.Errors.Add(new FluentValidation.Results.ValidationFailure("DamagedMaterialDetail.DamagedMaterialId", RepairResource.DamagedMaterialRequired));
//                    hasError = true;
//                }

//                if (!damagedMaterialTypeId.HasValue || damagedMaterialTypeId <= 0)
//                {
//                    validationResult.Errors.Add(new FluentValidation.Results.ValidationFailure("DamagedMaterialDetail.DamagedMaterialTypeId", RepairResource.DamagedMaterialTypeRequired));
//                    hasError = true;
//                }

//                if (hasError)
//                {
//                    StateHasChanged();
//                    return;
//                }

//                repair.DamagedMaterials ??= new List<RepairDamagedMaterialModel>();

//                // Check trùng vật tư hư hỏng
//                var isDuplicate = repair.DamagedMaterials.Any(dm =>
//                    dm.DamagedMaterialId == damagedMaterialId &&
//                    dm.DamagedMaterialTypeId == damagedMaterialTypeId &&
//                    dm.DiameterId == (diameterId ?? 0));

//                if (isDuplicate)
//                {
//                    validationResult.Errors.Add(new FluentValidation.Results.ValidationFailure("DamagedMaterialDetail.DamagedMaterialId", "Vật tư hư hỏng này đã tồn tại trong danh sách"));
//                    StateHasChanged();
//                    return;
//                }

//                var damagedMaterial = new RepairDamagedMaterialModel
//                {
//                    RepairId = repair.Id > 0 ? repair.Id : 0,
//                    DamagedMaterialId = damagedMaterialId ?? 0,
//                    DamagedMaterialTypeId = damagedMaterialTypeId ?? 0,
//                    DiameterId = diameterId ?? 0,
//                };

//                repair.DamagedMaterials.Add(damagedMaterial);

//                // Reset lại lựa chọn sau khi thêm
//                damagedMaterialId = -1;
//                damagedMaterialTypeId = -1;
//                diameterId = -1;

//                // Clear DamagedMaterialDetail errors after successful add (consistent with AddStockOutDetail)
//                validationResult.Errors.RemoveAll(e => e.PropertyName.StartsWith("DamagedMaterialDetail."));
//                StateHasChanged();
//                await ToastService.Success("Thêm vật tư hư hỏng thành công.");
//            }
//            catch (Exception ex)
//            {
//                Logger.LogError(ex, "Error adding damaged material");
//                await ToastService.Error(RepairResource.DamagedMaterialAddError);
//            }
//        }

//        private void RemoveDamagedMaterial(RepairDamagedMaterialModel damagedMaterial)
//        {
//            try
//            {
//                if (repair == null || repair.DamagedMaterials == null)
//                {
//                    return;
//                }
//                repair.DamagedMaterials.Remove(damagedMaterial);
//                StateHasChanged();
//            }
//            catch (Exception ex)
//            {
//                Logger.LogError(ex, "Error removing damaged material");
//            }
//        }

//        private async Task AddStockOutDetail()
//        {
//            try
//            {
//                if (repair == null)
//                {
//                    await ToastService.Error(RepairResource.RepairInfoMissing);
//                    return;
//                }

//                if (repair.StockOutInfo?.AllowEmptyMaterialList == true)
//                {
//                    await ToastService.Warning("Đã chọn không có vật tư sửa chữa.");
//                    return;
//                }

//                // Clear previous validation errors for StockOutDetail
//                validationResult.Errors.RemoveAll(e => e.PropertyName.StartsWith("StockOutDetail."));

//                bool hasError = false;

//                if (!selectedMaterialId.HasValue || selectedMaterialId <= 0)
//                {
//                    validationResult.Errors.Add(new FluentValidation.Results.ValidationFailure("StockOutDetail.MaterialId", "Vui lòng chọn vật tư"));
//                    hasError = true;
//                }

//                if (!selectedConditionId.HasValue || selectedConditionId <= 0)
//                {
//                    validationResult.Errors.Add(new FluentValidation.Results.ValidationFailure("StockOutDetail.ConditionId", "Vui lòng chọn tình trạng"));
//                    hasError = true;
//                }

//                if (stockOutQuantity <= 0)
//                {
//                    validationResult.Errors.Add(new FluentValidation.Results.ValidationFailure("StockOutDetail.Quantity", "Số lượng phải lớn hơn 0"));
//                    hasError = true;
//                }

//                if (hasError)
//                {
//                    StateHasChanged();
//                    return;
//                }

//                var material = listMaterials?.FirstOrDefault(m => m.Id == selectedMaterialId);
//                var condition = listConditions?.FirstOrDefault(c => c.Id == selectedConditionId);

//                if (material == null)
//                {
//                    validationResult.Errors.Add(new FluentValidation.Results.ValidationFailure("StockOutDetail.MaterialId", "Không tìm thấy vật tư"));
//                    StateHasChanged();
//                    return;
//                }

//                repair.StockOutInfo.StockOutDetails ??= new List<RepairStockOutDetailModel>();
//                var existingDetail = repair.StockOutInfo.StockOutDetails.FirstOrDefault(d =>
//                    d.MaterialId == material.Id &&
//                    d.ConditionId == condition.Id);
//                if (existingDetail != null)
//                {
//                    existingDetail.QuantityOut += 1;
//                }
//                else
//                {
//                    repair.StockOutInfo.StockOutDetails.Add(new RepairStockOutDetailModel
//                    {
//                        MaterialId = material.Id,
//                        MaterialCode = material.Code,
//                        MaterialName = material.Name,
//                        QuantityOut = 0,
//                        QuantityUsed = stockOutQuantity,
//                        ConditionId = condition?.Id ?? 0,
//                        ConditionName = condition?.Name,
//                        UnitOfMeasurementName = material.UnitOfMeasurementName
//                    });

//                }
//                selectedMaterialId = null;
//                selectedConditionId = 1;
//                stockOutQuantity = 1;
//                await ToastService.Success("Thêm vật tư sửa chữa thành công.");
//                StateHasChanged();
//            }
//            catch (Exception ex)
//            {
//                Logger.LogError(ex, "Error adding stock out detail");
//                await ToastService.Error("Lỗi khi thêm vật tư xuất kho");
//            }
//        }

//        private void OnNoRepairMaterialChanged(ChangeEventArgs e)
//        {
//            if (repair?.StockOutInfo == null)
//            {
//                return;
//            }

//            var isNoMaterial = false;
//            if (e.Value is bool boolValue)
//            {
//                isNoMaterial = boolValue;
//            }
//            else if (e.Value is string stringValue)
//            {
//                bool.TryParse(stringValue, out isNoMaterial);
//            }

//            repair.StockOutInfo.AllowEmptyMaterialList = isNoMaterial;

//            if (isNoMaterial)
//            {
//                repair.StockOutInfo.StockOutDetails?.Clear();
//                validationResult.Errors.RemoveAll(err =>
//                    err.PropertyName.StartsWith("StockOutDetail.")
//                    || err.PropertyName.StartsWith("StockOutInfo.StockOutDetails"));

//                selectedMaterialId = null;
//                selectedConditionId = 1;
//                stockOutQuantity = 1;
//            }

//            StateHasChanged();
//        }

//        private void RemoveStockOutDetail(RepairStockOutDetailModel detail)
//        {
//            try
//            {
//                if (repair == null || repair.StockOutInfo.StockOutDetails == null)
//                {
//                    return;
//                }
//                repair.StockOutInfo.StockOutDetails.Remove(detail);
//                StateHasChanged();
//            }
//            catch (Exception ex)
//            {
//                Logger.LogError(ex, "Error removing stock out detail");
//            }
//        }

//        private void SetAffectedAreaMode(bool useDma)
//        {
//            isDMAOption = useDma;
//            duongPhoId = -1;
//            kdcId = -1;
//            PhuongXaId = -1;
//            maDMA = "-1";

//            validationResult.Errors.RemoveAll(e => e.PropertyName.StartsWith("AffectedAreaDetail."));
//            StateHasChanged();
//        }

//        private async Task AddAffectedArea()
//        {
//            try
//            {
//                if (repair == null)
//                {
//                    await ToastService.Error(RepairResource.RepairInfoMissing);
//                    NavigateBack();
//                    return;
//                }

//                // Clear previous validation errors for AffectedAreaDetail
//                validationResult.Errors.RemoveAll(e => e.PropertyName.StartsWith("AffectedAreaDetail."));

//                bool hasError = false;

//                if (!isDMAOption)
//                {
//                    if ((!duongPhoId.HasValue || duongPhoId <= 0)
//                        && (!kdcId.HasValue || kdcId <= 0))
//                    {
//                        validationResult.Errors.Add(new FluentValidation.Results.ValidationFailure("AffectedAreaDetail.DuongPhoId", RepairResource.StreetOrResidentialAreaRequired));
//                        hasError = true;
//                    }

//                    if (!PhuongXaId.HasValue || PhuongXaId <= 0)
//                    {
//                        validationResult.Errors.Add(new FluentValidation.Results.ValidationFailure("AffectedAreaDetail.PhuongXaId", RepairResource.WardRequired));
//                        hasError = true;
//                    }
//                }
//                else
//                {
//                    if (string.IsNullOrWhiteSpace(maDMA) || maDMA == "-1")
//                    {
//                        validationResult.Errors.Add(new FluentValidation.Results.ValidationFailure("AffectedAreaDetail.DmaId", "Vui lòng chọn DMA"));
//                        hasError = true;
//                    }
//                }

//                if (!scopeId.HasValue || scopeId <= 0)
//                {
//                    validationResult.Errors.Add(new FluentValidation.Results.ValidationFailure("AffectedAreaDetail.ScopeId", RepairResource.AffectedAreaScopeRequired));
//                    hasError = true;
//                }

//                if (!affectedAreaStartTime.HasValue)
//                {
//                    validationResult.Errors.Add(new FluentValidation.Results.ValidationFailure("AffectedAreaDetail.StartTime", RepairResource.TimeStartRequired));
//                    hasError = true;
//                }

//                if (!affectedAreaEndTime.HasValue)
//                {
//                    validationResult.Errors.Add(new FluentValidation.Results.ValidationFailure("AffectedAreaDetail.EndTime", RepairResource.TimeEndRequired));
//                    hasError = true;
//                }

//                if (affectedAreaStartTime.HasValue && affectedAreaEndTime.HasValue && affectedAreaEndTime.Value <= affectedAreaStartTime.Value)
//                {
//                    validationResult.Errors.Add(new FluentValidation.Results.ValidationFailure("AffectedAreaDetail.EndTime", RepairResource.TimeEndAfterStartRequired));
//                    hasError = true;
//                }

//                if (hasError)
//                {
//                    StateHasChanged();
//                    return;
//                }

//                repair.AffectedAreas ??= new List<RepairAffectedAreaModel>();

//                var affectedArea = new RepairAffectedAreaModel
//                {
//                    RepairId = repair.Id > 0 ? repair.Id : 0,
//                    Scope = scopeId,
//                    StartTime = affectedAreaStartTime,
//                    EndTime = affectedAreaEndTime
//                };

//                if (!isDMAOption)
//                {
//                    var duongPho = duongPhos?.FirstOrDefault(m => m.Id == duongPhoId);
//                    var kdc = kdcs?.FirstOrDefault(t => t.Id == kdcId);
//                    var phuongXa = phuongXas?.FirstOrDefault(d => d.Id == PhuongXaId);

//                    affectedArea.Location = new LocationModel
//                    {
//                        ID_DP = duongPhoId > 0 ? duongPhoId : null,
//                        TEN_DP = duongPho?.TENDP,
//                        ID_KDC = kdcId > 0 ? kdcId : null,
//                        TEN_KDC = kdc?.TENKDC,
//                        ID_PHUONG = PhuongXaId > 0 ? PhuongXaId : null,
//                        TEN_PHUONG = phuongXa?.TENPHUONG
//                    };
//                    affectedArea.DMA = null;
//                }
//                else
//                {
//                    affectedArea.Location = null;
//                    var dma = dmas?.FirstOrDefault(d =>
//                        string.Equals(d.MADMA?.Trim(), maDMA?.Trim(), StringComparison.OrdinalIgnoreCase));

//                    affectedArea.MADMA = maDMA;
//                    affectedArea.DMA = dma != null
//                        ? new DMAModel { MADMA = dma.MADMA, TENDMA = dma.TENDMA, MAKV = dma.MAKV }
//                        : new DMAModel { MADMA = maDMA };
//                }

//                repair.AffectedAreas.Add(affectedArea);

//                // Reset lại lựa chọn sau khi thêm
//                duongPhoId = -1;
//                kdcId = -1;
//                PhuongXaId = -1;
//                maDMA = "-1";
//                //scopeId = -1;
//                //affectedAreaStartTime = null;
//                //affectedAreaEndTime = null;

//                validationResult = new ValidationResult();
//                StateHasChanged();
//                await ToastService.Success("Thêm khu vực ảnh hưởng thành công.");
//            }
//            catch (Exception ex)
//            {
//                Logger.LogError(ex, "Error adding affected area");
//                await ToastService.Error(RepairResource.AffectedAreaAddError);
//            }
//        }

//        private void RemoveAffectedArea(RepairAffectedAreaModel affectedArea)
//        {
//            try
//            {
//                if (repair == null || repair.AffectedAreas == null)
//                {
//                    return;
//                }

//                repair.AffectedAreas.Remove(affectedArea);
//                StateHasChanged();
//            }
//            catch (Exception ex)
//            {
//                Logger.LogError(ex, "Error removing affected area");
//            }
//        }


//        private void OnDamagedMaterialChanged(RepairDamagedMaterialModel item)
//        {
//            try
//            {
//                // Cập nhật tên khi chọn ID
//                if (item.DamagedMaterialId > 0)
//                {
//                    var material = damagedMaterials?.FirstOrDefault(m => m.Id == item.DamagedMaterialId);
//                    if (material != null)
//                    {
//                        item.DamagedMaterialName = material.Name;
//                    }
//                }
//                else
//                {
//                    item.DamagedMaterialName = null;
//                }

//                if (item.DamagedMaterialTypeId > 0)
//                {
//                    var type = damagedMaterialTypes?.FirstOrDefault(t => t.Id == item.DamagedMaterialTypeId);
//                    if (type != null)
//                    {
//                        item.DamagedMaterialTypeName = type.Name;
//                    }
//                }
//                else
//                {
//                    item.DamagedMaterialTypeName = null;
//                }

//                if (item.DiameterId > 0)
//                {
//                    var diameter = diameters?.FirstOrDefault(d => d.Id == item.DiameterId);
//                    if (diameter != null)
//                    {
//                        item.DiameterName = diameter.Name;
//                    }
//                }
//                else
//                {
//                    item.DiameterName = null;
//                }

//                StateHasChanged();
//            }
//            catch (Exception ex)
//            {
//                Logger.LogError(ex, "Error updating damaged material");
//            }
//        }
//        private async Task HandleImageUpload(InputFileChangeEventArgs e)
//        {
//            try
//            {
//                if (repair == null)
//                {
//                    await ToastService.Error(RepairResource.RepairInfoMissing);
//                    return;
//                }

//                var files = e.GetMultipleFiles();
//                if (files == null || !files.Any())
//                {
//                    return;
//                }

//                repair.AfterRepairImages ??= new List<string>();
//                var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".heic", ".heif" };
//                const long maxFileSize = 5 * 1024 * 1024;

//                foreach (var file in files)
//                {
//                    var fileExtension = Path.GetExtension(file.Name).ToLowerInvariant();
//                    if (!allowedExtensions.Contains(fileExtension))
//                    {
//                        await ToastService.Error(RepairResource.ImageFileInvalid);
//                        continue;
//                    }

//                    if (file.Size > maxFileSize)
//                    {
//                        await ToastService.Error(RepairResource.ImageFileTooLarge);
//                        continue;
//                    }

//                    using var memoryStream = new MemoryStream();
//                    await file.OpenReadStream(maxFileSize).CopyToAsync(memoryStream);
//                    var fileBytes = memoryStream.ToArray();
//                    var base64String = Convert.ToBase64String(fileBytes);

//                    var contentType = string.IsNullOrEmpty(file.ContentType)
//                        ? (fileExtension == ".png" ? "image/png" : "image/jpeg")
//                        : file.ContentType;

//                    var dataUrl = $"data:{contentType};base64,{base64String}";
//                    repair.AfterRepairImages.Add(dataUrl);
//                }

//                await ToastService.Success(RepairResource.ImageUploadSuccess);
//                StateHasChanged();
//            }
//            catch (Exception ex)
//            {
//                Logger.LogError(ex, "Error uploading image");
//                await ToastService.Error(RepairResource.ImageUploadError);
//            }
//        }

//        private void RemoveImage(string imageUrl)
//        {
//            if (repair?.AfterRepairImages == null)
//            {
//                return;
//            }

//            repair.AfterRepairImages.Remove(imageUrl);

//            StateHasChanged();
//        }

//        private void RemoveAllImages()
//        {
//            if (repair == null)
//            {
//                return;
//            }

//            repair.AfterRepairImages?.Clear();
//            repair.AfterRepairImage = null;

//            StateHasChanged();
//        }

//        private static bool CanPreviewImage(string? imageUrl)
//        {
//            return !string.IsNullOrWhiteSpace(imageUrl)
//                && !imageUrl.StartsWith("data:image/heic", StringComparison.OrdinalIgnoreCase)
//                && !imageUrl.StartsWith("data:image/heif", StringComparison.OrdinalIgnoreCase);
//        }

//        private async Task ReLoadData()
//        {
//            try
//            {
//                LoadingService.IsLoading = true;

//                // Tải lại dữ liệu tham chiếu (nhân viên, địa chỉ, ...)
//                await LoadData();

//                // Khởi tạo / tải lại dữ liệu work order hiện tại
//                await InitializeRepair();

//                if (repair != null)
//                {
//                    validationResult = await RepairValidator.ValidateAsync(CreateRepairValidationContext());
//                }

//                StateHasChanged();
//                await ToastService.Success(RepairResource.DataReloadedSuccess);
//            }
//            catch (Exception ex)
//            {
//                Logger.LogError(ex, "Error reloading work order data");
//                await ToastService.Error(RepairResource.DataReloadFailed);
//            }
//            finally
//            {
//                LoadingService.IsLoading = false;
//            }
//        }

//        public string TinhToanThoiGianThucHien(List<RepairEmployeeModel> listNhanVienThucHien)
//        {
//            if (listNhanVienThucHien == null || !listNhanVienThucHien.Any())
//                return string.Empty;

//            // Nhóm theo nhân viên
//            var groupByNhanVien = listNhanVienThucHien
//                .Where(x => !string.IsNullOrWhiteSpace(x.EmployeeName) && x.EndTime.HasValue) // Chỉ lấy các ca đã kết thúc
//                .OrderBy(x => x.EmployeeName)
//                .ThenBy(x => x.StartTime)
//                .GroupBy(x => new { x.EmployeeId, x.EmployeeName });

//            var result = new List<string>();

//            foreach (var nhanVienGroup in groupByNhanVien)
//            {
//                //var tenNhanVien = nhanVienGroup.Key.EmployeeName.Trim().Split(' ').Last(); // CHỈ LẤY TÊN
//                var tenNhanVien = GetLastNameEmployee(nhanVienGroup.Key.EmployeeName); // CHỈ LẤY TÊN
//                var thoiGianFormatted = FormatThoiGianCuaNhanVien(nhanVienGroup.ToList());

//                result.Add($"{tenNhanVien} ({thoiGianFormatted})");
//            }

//            return string.Join(", ", result);
//        }

//        /// <summary>
//        /// Format thời gian của một nhân viên, nhóm theo ngày
//        /// Output: "10h-11h, 13h20-17h [26/11], 7h30-10h [27/11]"
//        /// </summary>
//        private static string FormatThoiGianCuaNhanVien(List<RepairEmployeeModel> dsThoiGianNhanVien)
//        {
//            // Nhóm theo ngày
//            var groupByNgay = dsThoiGianNhanVien
//                .OrderBy(x => x.StartTime)
//                .GroupBy(x => x.EndTime.HasValue ? x.EndTime.Value.Date : DateTime.MinValue)
//                .ToList();

//            var resultByNgay = new List<string>();

//            foreach (var ngayGroup in groupByNgay)
//            {
//                var ngay = ngayGroup.Key;
//                var danhSachCaTrongNgay = ngayGroup.OrderBy(x => x.StartTime).ToList();

//                // Format từng ca trong ngày
//                var caFormatted = danhSachCaTrongNgay
//                    .Select(ca => FormatKhoangThoiGian(
//                        ca.StartTime ?? DateTime.MinValue, // Fix: Ensure StartTime is not null
//                        ca.EndTime ?? DateTime.Now))       // Fix: Ensure EndTime is not null
//                    .ToList();

//                // Ghép các ca + ngày
//                var thoiGianTrongNgay = string.Join(", ", caFormatted);
//                var ngayFormatted = ngay.ToString("dd/MM");

//                resultByNgay.Add($"{thoiGianTrongNgay} [{ngayFormatted}]");
//            }

//            return string.Join(", ", resultByNgay);
//        }

//        /// <summary>
//        /// Format khoảng thời gian: "7h30-10h" hoặc "13h20-17h"
//        /// </summary>
//        private static string FormatKhoangThoiGian(DateTime batDau, DateTime ketThuc)
//        {
//            var startStr = FormatGio(batDau);
//            var endStr = FormatGio(ketThuc);

//            return $"{startStr}-{endStr}";
//        }

//        /// <summary>
//        /// Format giờ: "7h", "7h30", "13h20"
//        /// </summary>
//        private static string FormatGio(DateTime time)
//        {
//            var hour = time.Hour;
//            var minute = time.Minute;

//            if (minute == 0)
//                return $"{hour}h";

//            return $"{hour}h{minute:D2}";
//        }

//        public string TinhToanThoiGianSuDungThietBi(List<RepairEquipmentModel> listThietBiSuDung)
//        {
//            if (listThietBiSuDung == null || !listThietBiSuDung.Any())
//                return string.Empty;

//            // Nhóm theo thiết bị
//            var groupByThietBi = listThietBiSuDung
//                .Where(x => !string.IsNullOrWhiteSpace(x.EquipmentName) && x.EndTime.HasValue) // Chỉ lấy các ca đã kết thúc
//                .OrderBy(x => x.EquipmentName)
//                .ThenBy(x => x.StartTime)
//                .GroupBy(x => new { x.EquipmentId, x.EquipmentName });

//            var result = new List<string>();

//            foreach (var thietBiGroup in groupByThietBi)
//            {
//                var tenThietBi = thietBiGroup.Key.EquipmentName.Trim();
//                var thoiGianFormatted = FormatThoiGianCuaThietBi(thietBiGroup.ToList());

//                result.Add($"{tenThietBi} ({thoiGianFormatted})");
//            }

//            return string.Join(", ", result);
//        }

//        /// <summary>
//        /// Format thời gian của một thiết bị, nhóm theo ngày
//        /// Output: "10h-11h, 13h20-17h [26/11], 7h30-10h [27/11]"
//        /// </summary>
//        private static string FormatThoiGianCuaThietBi(List<RepairEquipmentModel> dsThoiGianThietBi)
//        {
//            // Nhóm theo ngày
//            var groupByNgay = dsThoiGianThietBi
//                .Where(x => x.StartTime.HasValue) // Chỉ lấy các ca có StartTime
//                .OrderBy(x => x.StartTime)
//                .GroupBy(x => x.StartTime.Value.Date)
//                .ToList();

//            var resultByNgay = new List<string>();

//            foreach (var ngayGroup in groupByNgay)
//            {
//                var ngay = ngayGroup.Key;
//                var danhSachCaTrongNgay = ngayGroup.OrderBy(x => x.StartTime).ToList();

//                // Format từng ca trong ngày
//                var caFormatted = danhSachCaTrongNgay
//                    .Where(ca => ca.StartTime.HasValue && ca.EndTime.HasValue)
//                    .Select(ca => FormatKhoangThoiGian(
//                        ca.StartTime.Value,
//                        ca.EndTime.Value))
//                    .ToList();

//                if (caFormatted.Any())
//                {
//                    // Ghép các ca + ngày
//                    var thoiGianTrongNgay = string.Join(", ", caFormatted);
//                    var ngayFormatted = ngay.ToString("dd/MM");

//                    resultByNgay.Add($"{thoiGianTrongNgay} [{ngayFormatted}]");
//                }
//            }

//            return string.Join(", ", resultByNgay);
//        }

//        private string ResolveTenKV(string? maKV)
//        {
//            if (string.IsNullOrWhiteSpace(maKV)) return string.Empty;
//            var key = maKV.Trim();
//            var found = khuVucs?.FirstOrDefault(k => string.Equals(k.MAKV?.Trim(), key, StringComparison.OrdinalIgnoreCase));
//            return found?.TENKV ?? key;
//        }

//        //validate trùng ca làm việc
//        public TimeValidationResult ValidateThoiGianThucHien(int idNhanVien, string tenNhanVien, DateTime thoiGianBatDau, DateTime? thoiGianKetThuc, RepairEmployeeModel? excludeEmployee = null)
//        {
//            // 1. Validate thời gian bắt đầu
//            if (thoiGianBatDau == default)
//            {
//                return TimeValidationResult.Fail(RepairResource.TimeStartRequired);
//            }

//            // 2. Validate thời gian kết thúc > thời gian bắt đầu
//            if (thoiGianKetThuc.HasValue && thoiGianKetThuc.Value <= thoiGianBatDau)
//            {
//                return TimeValidationResult.Fail(RepairResource.TimeEndAfterStartRequired);
//            }

//            // 3. Validate ca làm không quá 24 giờ
//            if (thoiGianKetThuc.HasValue)
//            {
//                var hours = (thoiGianKetThuc.Value - thoiGianBatDau).TotalHours;
//                if (hours > 24)
//                {
//                    return TimeValidationResult.Fail(RepairResource.EmployeeShiftOver24Hours);
//                }
//            }

//            // ============================================
//            // 4. LỌC CHỈ LẤY CÁC CA CỦA CÙNG NHÂN VIÊN
//            // ============================================
//            var checkDateEnd = repair?.Notification?.CheckDateEnd;
//            if (checkDateEnd.HasValue &&
//                (thoiGianBatDau <= checkDateEnd.Value || (thoiGianKetThuc.HasValue && thoiGianKetThuc.Value <= checkDateEnd.Value)))
//            {
//                return TimeValidationResult.Fail(
//                    $"Thời gian thi công phải sau ngày kiểm tra ({checkDateEnd.Value:dd/MM/yyyy HH:mm})");
//            }

//            var danhSachCuaNhanVien = (repair?.Employees ?? new List<RepairEmployeeModel>())
//                .Where(x => x.EmployeeId == idNhanVien)                           // Chỉ lấy của nhân viên này
//                .Where(x => excludeEmployee == null || x != excludeEmployee)      // Loại trừ record đang validate
//                .ToList();

//            // Nếu nhân viên này chưa có ca nào -> hợp lệ
//            if (!danhSachCuaNhanVien.Any())
//            {
//                return TimeValidationResult.Success();
//            }

//            // 5. Kiểm tra có ca đang mở không (khi thêm mới không có thời gian kết thúc)
//            if (!thoiGianKetThuc.HasValue)
//            {
//                var caLamDangMo = danhSachCuaNhanVien.FirstOrDefault(x => !x.EndTime.HasValue);

//                if (caLamDangMo != null)
//                {
//                    return TimeValidationResult.Fail(string.Format(
//                        RepairResource.EmployeeShiftOpenEndedConflictFormat,
//                        tenNhanVien,
//                        caLamDangMo.StartTime?.ToString("HH:mm dd/MM/yyyy") ?? "N/A"));
//                }
//            }

//            // 6. Kiểm tra overlap với từng ca của nhân viên này
//            foreach (var existing in danhSachCuaNhanVien)
//            {
//                if (existing.StartTime.HasValue &&
//                    IsOverlapping(thoiGianBatDau, thoiGianKetThuc, existing.StartTime.Value, existing.EndTime))
//                {
//                    var existingTime = FormatTimeRange(existing.StartTime.Value, existing.EndTime);

//                    return TimeValidationResult.Fail(string.Format(
//                        RepairResource.EmployeeShiftOverlapFormat,
//                        tenNhanVien,
//                        existingTime));
//                }
//            }

//            return TimeValidationResult.Success();
//        }

//        private static bool IsOverlapping(DateTime newStart, DateTime? newEnd, DateTime existingStart, DateTime? existingEnd)
//        {
//            // Cả 2 đều chưa kết thúc
//            if (!newEnd.HasValue && !existingEnd.HasValue)
//                return true;

//            // New chưa kết thúc
//            if (!newEnd.HasValue)
//                return newStart < existingEnd.Value;

//            // Existing chưa kết thúc
//            if (!existingEnd.HasValue)
//                return newEnd.Value > existingStart;

//            // Cả 2 đều có thời gian kết thúc
//            return newStart < existingEnd.Value && newEnd.Value > existingStart;
//        }

//        private static string FormatTimeRange(DateTime start, DateTime? end)
//        {
//            if (!end.HasValue)
//                return string.Format(RepairResource.TimeRangeOpenEndedFormat, start);

//            if (start.Date == end.Value.Date)
//                return $"{start:HH:mm} - {end.Value:HH:mm}, {start:dd/MM/yyyy}";

//            return $"{start:HH:mm dd/MM/yyyy} - {end.Value:HH:mm dd/MM/yyyy}";
//        }

//        private string _selectedImageUrl = "";

//        private async Task ShowModal(string url)
//        {
//            _selectedImageUrl = url;
//            if (ModalImagePreview != null)
//            {
//                await ModalImagePreview.Toggle();
//            }
//        }

//        private async Task CloseModal()
//        {
//            if (ModalImagePreview != null)
//            {
//                await ModalImagePreview.Toggle();
//            }
//            _selectedImageUrl = "";
//        }

//        private async Task HandleQRScan(string materialCode)
//        {
//            var material = listMaterials?.FirstOrDefault(m => m.Code == materialCode);
//            if (material != null)
//            {
//                selectedMaterialId = (int?)material.Id;
//                StateHasChanged();
//            }
//            else
//            {
//                await ToastService.Error("Không tìm thấy vật tư");
//            }
//        }
//    }
//}
