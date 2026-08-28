//using BootstrapBlazor.Components;
//using CTW_RMS_FE.Enums;
//using CTW_RMS_FE.Helper;
//using CTW_RMS_FE.Models.Common;
//using CTW_RMS_FE.Models.Equiment;
//using CTW_RMS_FE.Models.Location;
//using CTW_RMS_FE.Models.Repair;
//using CTW_RMS_FE.Models.Vehicle;
//using CTW_RMS_FE.Resources;
//using CTW_RMS_FE.Services;
//using CTW_RMS_FE.Services.Interfaces;
//using Microsoft.AspNetCore.Components;
//using Microsoft.JSInterop;
//using Wangkanai.Detection.Models;
//using Wangkanai.Detection.Services;
//using Xceed.Words.NET;

//namespace CTW_RMS_FE.Components.Pages.RepairProcessing
//{
//    public partial class RepairProcessing
//    {
//        private List<RepairModel> Repairs = new();
//        private List<EmployeeModel> employees = new();
//        private List<EquipmentModel> equipments = new();
//        private List<SurfaceTypeModel> surfaceTypes = new();
//        private List<KhuVucModel>? khuVucs;
//        private List<QuanModel>? quans;
//        private List<PhuongXaModel> phuongs = new();

//        private string? MAKV;
//        private string? selectedMAKV;
//        private int statusId { get; set; } = -1;
//        private int? phuongId { get; set; } = -1;
//        private DateTimeRangeValue RepairDateRangeValue { get; set; } = new();
//        private DateTimeRangeValue AcceptDateRangeValue { get; set; } = new();
//        private DateTimeRangeValue CompleteDateRangeValue { get; set; } = new();
//        private string RepairDateRangeString { get; set; } = string.Empty;
//        private string AcceptDateRangeString { get; set; } = string.Empty;
//        private string CompleteDateRangeString { get; set; } = string.Empty;
//        private HashSet<long> selectedRepairs = new();
//        private bool selectAll;
//        private bool HideEmptyMaterialList { get; set; } = false;
//        private DateTime? AcceptedDate { get; set; }
//        [Inject] private IEmployeeService EmployeeService { get; set; }
//        [Inject] private IEquipmentService EquipmentService { get; set; }
//        [Inject] private ISurfaceTypeService SurfaceTypeService { get; set; }
//        [Inject] private IRepairEquipmentService RepairEquipmentService { get; set; }
//        [Inject] private IPhuongXaService PhuongXaService { get; set; }
//        [Inject] IRepairService RepairService { get; set; }
//        //[Inject] IQLKHService QLKHService { get; set; }
//        [Inject] ILogger<RepairModel> Logger { get; set; }
//        [Inject] NavigationManager NavigationManager { get; set; }
//        [Inject] IConfiguration Configuration { get; set; }
//        [Inject] IJSRuntime JSRuntime { get; set; }
//        [Inject] IDetectionService DetectionService { get; set; }

//        [SupplyParameterFromQuery(Name = "Status")] public int Status { get; set; } = 3;
//        [SupplyParameterFromQuery(Name = "fromDate")] public long? FromDate { get; set; }
//        [SupplyParameterFromQuery(Name = "toDate")] public long? ToDate { get; set; }


//        protected override async Task OnInitializedAsync()
//        {
//            await base.OnInitializedAsync();

//            if (FromDate.HasValue && ToDate.HasValue)
//            {
//                var from = DateTimeOffset.FromUnixTimeSeconds(FromDate.Value).ToLocalTime().DateTime;
//                var to = DateTimeOffset.FromUnixTimeSeconds(ToDate.Value).ToLocalTime().DateTime;
//                if (from <= to)
//                {
//                    RepairDateRangeValue = new DateTimeRangeValue { Start = from, End = to };
//                    RepairDateRangeString = $"{from:dd/MM/yyyy} đến {to:dd/MM/yyyy}";
//                }
//            }

//            if (Status != -1 && Status != 0)
//            {
//                statusId = Status;
//            }
//            else
//            {
//                if(Status == -1)
//                {
//                    statusId = Status;
//                }    
//                else if (IsManager)
//                {
//                    statusId = 4; // Manager mặc định xem các phiếu đã hoàn thành;
//                }
//                else
//                {
//                    statusId = 3;
//                }
//            }

//            await Task.WhenAll(LoadInitData(), LoadData());
//            Status = -1; // reset after use
//        }

//        private async Task LoadInitData()
//        {
//            try
//            {
//                var getEmployeesTask = EmployeeService.GetAllAsync();
//                var getEquipmentsTask = EquipmentService.GetAllAsync();
//                var getPhuongsTask = PhuongXaService.GetAllAsync();
//                var getSurfaceTypesTask = SurfaceTypeService.GetAllAsync();

//                await Task.WhenAll(getEmployeesTask, getEquipmentsTask, getPhuongsTask, getSurfaceTypesTask);
//                employees = getEmployeesTask.Result;
//                equipments = getEquipmentsTask.Result;
//                phuongs = getPhuongsTask.Result ?? new List<PhuongXaModel>();
//                surfaceTypes = getSurfaceTypesTask.Result ?? new List<SurfaceTypeModel>();

//            }
//            catch (Exception ex)
//            {
//                Logger.LogError(ex, "Error loading init data");
//            }
//        }

//        protected override async Task LoadData()
//        {
//            try
//            {
//                LoadingService.IsLoading = true;

//                //int? statusFilter = null;
//                //if (CheckIsRole("Manager"))
//                //{
//                //    statusFilter = 1;
//                //}
//                //else if (ShowAdvancedFilter)
//                //{
//                //    statusFilter = statusId;
//                //}
//                var hasRepairDateRange = !string.IsNullOrWhiteSpace(RepairDateRangeString);
//                var hasCompleteDateRange = !string.IsNullOrWhiteSpace(CompleteDateRangeString);
//                var haseAcceptDateRange =  !string.IsNullOrWhiteSpace(AcceptDateRangeString);

//                var response = await RepairService.GetAllAsync(
//                    Keyword,
//                    statusId: statusId,
//                    MAKV: selectedMAKV,
//                    phuongId: phuongId,
//                    repairDateFrom: hasRepairDateRange && RepairDateRangeValue.Start != DateTime.MinValue ? RepairDateRangeValue.Start : null,
//                    repairDateTo: hasRepairDateRange && RepairDateRangeValue.End != DateTime.MaxValue ? RepairDateRangeValue.End : null,
//                    completedDateFrom: hasCompleteDateRange && CompleteDateRangeValue.Start != DateTime.MinValue ? CompleteDateRangeValue.Start : null,
//                    completedDateTo: hasCompleteDateRange && CompleteDateRangeValue.End != DateTime.MaxValue ? CompleteDateRangeValue.End : null,
//                    acceptedDateFrom: haseAcceptDateRange && AcceptDateRangeValue.Start != DateTime.MinValue ? AcceptDateRangeValue.Start : null,
//                    acceptedDateTo: haseAcceptDateRange && AcceptDateRangeValue.End != DateTime.MaxValue ? AcceptDateRangeValue.End : null);

//                Repairs = response.Skip((CurrentPage - 1) * PageSize).Take(PageSize).ToList();
//                TotalItems = response.Count;
//            }
//            catch (Exception ex)
//            {
//                Logger.LogError(ex, "Error loading work orders");
//            }
//            finally
//            {
//                LoadingService.IsLoading = false;
//            }
//        }

//        private Task OnSelectAllChanged(bool value)
//        {
//            selectAll = value;
//            if (value)
//            {
//                // Chỉ chọn các phiếu đã hoàn thành và chưa nghiệm thu
//                selectedRepairs = new HashSet<long>(Repairs.Where(x => x.IsCompleted == true && (x.IsAccepted != true)).Select(x => x.Id));
//            }
//            else
//            {
//                selectedRepairs.Clear();
//            }
//            StateHasChanged();
//            return Task.CompletedTask;
//        }

//        private Task OnRepairSelected(bool value, object data)
//        {
//            if (data is long RepairId)
//            {
//                var repair = Repairs.FirstOrDefault(x => x.Id == RepairId);
//                if (repair != null)
//                {
//                    // Không cho phép chọn phiếu đã nghiệm thu hoặc chưa hoàn thành
//                    if (repair.IsAccepted == true || repair.IsCompleted != true)
//                    {
//                        StateHasChanged();
//                        return Task.CompletedTask;
//                    }
//                }

//                if (value)
//                {
//                    selectedRepairs.Add(RepairId);
//                }
//                else
//                {
//                    selectedRepairs.Remove(RepairId);
//                }
//                // Chỉ đánh dấu select all nếu tất cả các phiếu đã hoàn thành và chưa nghiệm thu đều được chọn
//                var eligibleCount = Repairs.Count(x => x.IsCompleted == true && x.IsAccepted != true);
//                selectAll = eligibleCount > 0 && selectedRepairs.Count == eligibleCount;
//            }
//            StateHasChanged();
//            return Task.CompletedTask;
//        }

//        private async Task AcceptRepair()
//        {
//            try
//            {
//                if (!selectedRepairs.Any())
//                {
//                    await ToastService.Error(RepairResource.AcceptRepairSelectWarning);
//                    return;
//                }

//                if (!AcceptedDate.HasValue)
//                {
//                    await ToastService.Error(RepairResource.AcceptRepairDateWarning);
//                    return;
//                }

//                var confirmMessage = string.Format(RepairResource.AcceptRepairConfirm, selectedRepairs.Count, AcceptedDate.Value);
//                if (!await JSRuntime.InvokeAsync<bool>("confirm", new[] { confirmMessage }))
//                {
//                    return;
//                }

//                LoadingService.IsLoading = true;

//                var successCount = 0;
//                var failCount = 0;
//                var errors = new List<string>();

//                foreach (var repairId in selectedRepairs)
//                {
//                    try
//                    {
//                        var repair = await RepairService.GetByIdAsync(repairId);
//                        if (repair == null)
//                        {
//                            failCount++;
//                            errors.Add(string.Format(RepairResource.RepairNotFoundWithId, repairId));
//                            continue;
//                        }

//                        if (repair.IsAccepted == true)
//                        {
//                            failCount++;
//                            errors.Add(string.Format(RepairResource.RepairAlreadyAccepted, repair.RepairNo));
//                            continue;
//                        }

//                        if (repair.IsCompleted != true)
//                        {
//                            failCount++;
//                            errors.Add(string.Format(RepairResource.RepairNotCompleted, repair.RepairNo));
//                            continue;
//                        }

//                        // Cập nhật trạng thái nghiệm thu
//                        repair.IsAccepted = true;
//                        repair.AcceptedDate = AcceptedDate.Value;

//                        var result = await RepairService.UpdateAsync(repairId, repair);
//                        if (result != null && result.IsSucceeded)
//                        {
//                            successCount++;
//                        }
//                        else
//                        {
//                            failCount++;
//                            errors.Add(string.Format(RepairResource.RepairUpdateFailedWithMessage, repair.RepairNo, result?.Message ?? RepairResource.UnknownError));
//                        }
//                    }
//                    catch (Exception ex)
//                    {
//                        failCount++;
//                        Logger.LogError(ex, "Error accepting work order {RepairId}", repairId);
//                        errors.Add(string.Format(RepairResource.RepairProcessingError, repairId, ex.Message));
//                    }
//                }

//                // Xóa các phiếu đã nghiệm thu thành công khỏi danh sách chọn
//                if (successCount > 0)
//                {
//                    selectedRepairs.Clear();
//                    selectAll = false;
//                    await LoadData();
//                }

//                // Hiển thị kết quả
//                if (successCount > 0 && failCount == 0)
//                {
//                    await ToastService.Success(string.Format(RepairResource.AcceptRepairSuccess, successCount));
//                }
//                else if (successCount > 0 && failCount > 0)
//                {
//                    var message = string.Format(RepairResource.AcceptRepairPartialResult, successCount, failCount);
//                    if (errors.Any())
//                    {
//                        message += "\n" + string.Join("\n", errors.Take(5));
//                    }
//                    await ToastService.Warning(message);
//                }
//                else
//                {
//                    var message = string.Format(RepairResource.AcceptRepairFailure, failCount);
//                    if (errors.Any())
//                    {
//                        message += "\n" + string.Join("\n", errors.Take(5));
//                    }
//                    await ToastService.Error(message);
//                }
//            }
//            catch (Exception ex)
//            {
//                Logger.LogError(ex, "Error accepting work orders");
//                await ToastService.Error(RepairResource.AcceptRepairError);
//            }
//            finally
//            {
//                LoadingService.IsLoading = false;
//            }
//        }

//        private string GetEmployeeName(int? employeeId)
//        {
//            var employeeName = employees
//                .FirstOrDefault(e => e.Id == employeeId)?.Name;

//            return !string.IsNullOrWhiteSpace(employeeName)
//                ? GetLastNameEmployee(employeeName)
//                : employeeId?.ToString() ?? "-";
//        }

//        private string GetRepairEmployeesDisplay(IEnumerable<RepairEmployeeModel>? repairEmployees)
//        {
//            var names = repairEmployees?
//                .Select(e =>
//                {
//                    var fullName = !string.IsNullOrWhiteSpace(e.EmployeeName)
//                        ? e.EmployeeName
//                        : employees.FirstOrDefault(emp => emp.Id == e.EmployeeId)?.Name;

//                    return GetLastNameEmployee(fullName);
//                })
//                .Where(n => !string.IsNullOrWhiteSpace(n))
//                .Distinct();

//            return names?.Any() == true ? string.Join(", ", names) : "";
//        }


//        private void NavigateToCreate()
//        {
//            NavigationManager.NavigateTo("/Repair/add");
//        }

//        private void NavigateToEdit(long id)
//        {
//            NavigationManager.NavigateTo($"/Repair/edit/{id}");
//        }

//        private async Task DeleteRepair(long id)
//        {
//            try
//            {
//                if (await JSRuntime.InvokeAsync<bool>("confirm", new[] { Resources.RepairResource.DeleteConfirm }))
//                {
//                    var res = await RepairService.DeleteAsync(id);
//                    if (res == null || !res.IsSucceeded)
//                    {
//                        await ToastService.Error(res?.Message ?? Resources.RepairResource.DeleteFail);
//                        return;
//                    }
//                    else
//                    {
//                        await ToastService.Success(Resources.RepairResource.DeleteSuccess);
//                        await LoadData();
//                    }
//                }
//            }
//            catch (Exception ex)
//            {
//                Logger.LogError(ex, "Error deleting Inventory");
//                await JSRuntime.InvokeVoidAsync("alert", "An error occurred while deleting the Inventory.");
//            }
//        }

//        private async Task HandleSearch()
//        {
//            // Parse document date range using helper method
//            RepairDateRangeValue = RepairDateRangeString.ParseDateRange();
//            CompleteDateRangeValue = CompleteDateRangeString.ParseDateRange();
//            AcceptDateRangeValue = AcceptDateRangeString.ParseDateRange();

//            CurrentPage = 1;
//            await LoadData();
//        }

//        private async Task OnKeyPress(Microsoft.AspNetCore.Components.Web.KeyboardEventArgs e)
//        {
//            if (e.Key == "Enter")
//            {
//                await HandleSearch();
//            }
//        }

//        protected override async Task ClearFilters()
//        {
//            await base.ClearFilters();
//            selectedMAKV = null;
//            statusId = -1;
//            phuongId = -1;
//            AcceptDateRangeValue = new DateTimeRangeValue();
//            CompleteDateRangeValue = new DateTimeRangeValue();
//            CompleteDateRangeString = string.Empty;
//            AcceptDateRangeString = string.Empty;
//            HideEmptyMaterialList = false;
//            CurrentPage = 1;
//            await LoadData();
//        }

//        private async Task OnHideEmptyMaterialListChanged(bool value)
//        {
//            HideEmptyMaterialList = value;
//            CurrentPage = 1;
//            await LoadData();
//            StateHasChanged();
//        }

//        private async Task DownloadFileFromStream(string fileName, byte[] fileBytes)
//        {
//            await JSRuntime.InvokeVoidAsync("downloadFileFromStream", fileName, Convert.ToBase64String(fileBytes));
//        }



//        private async Task ExportPhieu(long id)
//        {
//            var Repair = await RepairService.GetByIdAsync(id);
//            // Map employee information for repair.Employees
//            if (Repair.Employees != null && Repair.Employees.Any() && employees != null)
//            {
//                foreach (var repairEmployee in Repair.Employees)
//                {
//                    var employee = employees.FirstOrDefault(e => e.Id == repairEmployee.EmployeeId);
//                    if (employee != null)
//                    {
//                        repairEmployee.EmployeeName = employee.Name;
//                        repairEmployee.PhoneNumber = employee.PhoneNumber;
//                        repairEmployee.PositionId = employee.PositionId;
//                    }
//                }
//            }

//            if (Repair != null)
//            {
//                await ExportWithDocX(Repair, Repair.StockOutInfo ?? new StockOutMaterialResultDto());
//            }
//        }

//        private async Task ExportWithDocX(RepairModel data, StockOutMaterialResultDto tableData)
//        {
//            // Đường dẫn đến file template
//            var templateFileName = "GIAY_CONG_TAC_SUA_CHUA_ONG_BE.docx";
//            string templatePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "templates", templateFileName);

//            // Đọc template vào memory
//            byte[] templateBytes = File.ReadAllBytes(templatePath);

//            // Tạo MemoryStream từ template
//            using (MemoryStream templateStream = new MemoryStream(templateBytes))
//            {
//                // Tạo MemoryStream mới để lưu kết quả
//                using (MemoryStream resultStream = new MemoryStream())
//                {
//                    // Copy template stream vào result stream
//                    templateStream.CopyTo(resultStream);
//                    resultStream.Position = 0;

//                    // Mở file DocX từ MemoryStream
//                    using (DocX document = DocX.Load(resultStream))
//                    {
//                        document.ReplaceText($"{{{{{nameof(data.RepairNo)}}}}}", data.RepairNo ?? string.Empty);
//                        var ngay = data.RepairDate.HasValue ? data.RepairDate.Value.Day.ToString("D2") : string.Empty;
//                        var thang = data.RepairDate.HasValue ? data.RepairDate.Value.Month.ToString("D2") : string.Empty;
//                        var nam = data.RepairDate.HasValue ? data.RepairDate.Value.Year.ToString() : string.Empty;
//                        document.ReplaceText("{{Ngay}}", ngay);
//                        document.ReplaceText("{{Thang}}", thang);
//                        document.ReplaceText("{{Nam}}", nam);

//                        var location = data.Notification?.Location;

//                        document.ReplaceText("{{SoNha}}", location?.SONHA ?? string.Empty);
//                        document.ReplaceText("{{Duong}}", location?.TEN_DP ?? string.Empty);
//                        document.ReplaceText("{{KDC}}", location?.TEN_KDC ?? string.Empty);
//                        document.ReplaceText("{{Phuong}}", location.TEN_PHUONG ?? string.Empty);

//                        var notif = data.Notification;
//                        document.ReplaceText($"{{{{{nameof(data.Notification.ReporterName)}}}}}", notif?.ReporterName ?? "");
//                        document.ReplaceText($"{{{{{nameof(data.Notification.ReporterPhoneNumber)}}}}}", notif?.ReporterPhoneNumber ?? "........");
//                        //phân loại
//                        document.ReplaceText("{{TankType_BeNgam}}", ToCheck(data.Notification.TankType == (int)TankTypeEnum.BeNgam));
//                        document.ReplaceText("{{TankType_BeNoi}}", ToCheck(data.Notification.TankType == (int)WorkLevelEnum.Medium));
//                        //get tenKV
//                        notif.TENKV = khuVucs?.FirstOrDefault(kv => kv.MAKV == notif.MAKV)?.TENKV;
//                        document.ReplaceText($"{{{{{nameof(data.Notification.TENKV)}}}}}", notif?.TENKV ?? "");
//                        //location
//                        document.ReplaceText($"{{{{{nameof(data.Notification.Location)}}}}}", LocationModel.ToAddressString(notif?.Location));

//                        //Nguồn tin - use null-safe checks
//                        var sourceTypeId = notif?.SourceTypeId;
//                        document.ReplaceText("{{SourceType_CN1}}", ToCheck(sourceTypeId == (int)SourceTypeEnum.CN1));
//                        document.ReplaceText("{{SourceType_CNAB}}", ToCheck(sourceTypeId == (int)SourceTypeEnum.CNAnBinh));
//                        document.ReplaceText("{{SourceType_CNHP}}", ToCheck(sourceTypeId == (int)SourceTypeEnum.CNHungPhu));
//                        document.ReplaceText("{{SourceType_CNBV}}", ToCheck(sourceTypeId == (int)SourceTypeEnum.CNBongVang));
//                        document.ReplaceText("{{SourceType_PDD}}", ToCheck(sourceTypeId == (int)SourceTypeEnum.PDD));
//                        document.ReplaceText("{{SourceType_DonViKhac}}", ToCheck(sourceTypeId == (int)SourceTypeEnum.ThuocCongTy));
//                        document.ReplaceText("{{SourceType_CaNhan}}", ToCheck(sourceTypeId == (int)SourceTypeEnum.NgoaiCongTy));

//                        //Reporter Name defaults
//                        string reporterName_PDD = "……………………";
//                        string reporterPhone_PDD = "……………………";
//                        string reporterName_CaNhan = "……………………";
//                        string reporterPhone_CaNhan = "……………………";
//                        string reporterName_DonViKhac = "……………………";
//                        string reporterPhone_DonViKhac = "……………………";

//                        if (notif?.SourceTypeId.HasValue == true)
//                        {
//                            switch ((SourceTypeEnum)notif.SourceTypeId.Value)
//                            {
//                                case SourceTypeEnum.PDD:
//                                case SourceTypeEnum.CN1:
//                                case SourceTypeEnum.CNAnBinh:
//                                case SourceTypeEnum.CNHungPhu:
//                                case SourceTypeEnum.CNBongVang:
//                                    reporterName_PDD = notif.ReporterName ?? "……………………";
//                                    reporterPhone_PDD = notif.ReporterPhoneNumber ?? "……………………";
//                                    break;
//                                case SourceTypeEnum.ThuocCongTy:
//                                    reporterName_DonViKhac = notif.ReporterName ?? "……………………";
//                                    reporterPhone_DonViKhac = notif.ReporterPhoneNumber ?? "...............";
//                                    break;
//                                case SourceTypeEnum.NgoaiCongTy:
//                                    reporterName_CaNhan = notif.ReporterName ?? "……………………";
//                                    reporterPhone_CaNhan = notif.ReporterPhoneNumber ?? "……………………";
//                                    break;
//                            }
//                        }

//                        document.ReplaceText("{{reporterName_PDD}}", reporterName_PDD);
//                        document.ReplaceText("{{reporterPhone_PDD}}", reporterPhone_PDD);
//                        document.ReplaceText("{{reporterName_CaNhan}}", reporterName_CaNhan);
//                        document.ReplaceText("{{reporterPhone_CaNhan}}", reporterPhone_CaNhan);
//                        document.ReplaceText("{{reporterName_DonViKhac}}", reporterName_DonViKhac);
//                        document.ReplaceText("{{reporterPhone_DonViKhac}}", reporterPhone_DonViKhac);

//                        document.ReplaceText($"{{{{{nameof(data.WaterLossTime)}}}}}", data.WaterLossTime.HasValue ? data.WaterLossTime.Value.ToString("") : "       ");

//                        document.ReplaceText($"{{{{{nameof(data.WorkContent)}}}}}", data.WorkContent ?? string.Empty);
//                        document.ReplaceText($"{{{{{nameof(data.WorkDescription)}}}}}", data.WorkDescription ?? string.Empty);

//                        document.ReplaceText("{{WorkLevel_Simple}}", ToCheck(data.WorkLevel == (int)WorkLevelEnum.Simple));
//                        document.ReplaceText("{{WorkLevel_Normal}}", ToCheck(data.WorkLevel == (int)WorkLevelEnum.Medium));


//                        //Loại lớp mặt
//                        var surfaceTypeName = data?.Property?.SurfaceTypeName?.Trim();
//                        var pipedept = data?.Property?.PipeDepth?.ToString();
//                        document.ReplaceText("{{SurfaceTypeName}}", surfaceTypeName);
//                        document.ReplaceText("{{PipeDepth}}", pipedept);

//                        // Nguyên nhân
//                        var causeValue = data?.Property?.CauseType?.Trim();
//                        document.ReplaceText("{{CauseType}}", causeValue);

//                        // Thời gian nhân viên
//                        var employeesJoined = TinhToanThoiGianThucHien(data.Employees);
//                        if (string.IsNullOrWhiteSpace(employeesJoined))
//                        {
//                            // Nếu không có thời gian thực hiện, hiển thị danh sách tên nhân viên
//                            var employeeDisplays = new List<string>();
//                            if (data.Employees != null && data.Employees.Any())
//                            {
//                                foreach (var we in data.Employees)
//                                {
//                                    var name = we.EmployeeName;
//                                    if (string.IsNullOrWhiteSpace(name) && employees != null)
//                                    {
//                                        var emp = employees.FirstOrDefault(x => x.Id == we.EmployeeId);
//                                        name = emp?.Name;
//                                    }

//                                    if (string.IsNullOrWhiteSpace(name))
//                                    {
//                                        name = $"#{we.EmployeeId}";
//                                    }

//                                    employeeDisplays.Add(name);
//                                }
//                            }

//                            employeesJoined = employeeDisplays.Any() ? string.Join(", ", employeeDisplays) : string.Empty;
//                        }
//                        document.ReplaceText("{{Employees}}", employeesJoined);

//                        // Thời gian thiết bị
//                        var equipmentsJoined = TinhToanThoiGianSuDungThietBi(data.Equipments);
//                        if (string.IsNullOrWhiteSpace(equipmentsJoined))
//                        {
//                            // Nếu không có thời gian sử dụng, hiển thị danh sách tên thiết bị
//                            var equipmentDisplays = new List<string>();
//                            if (data.Equipments != null && data.Equipments.Any())
//                            {
//                                foreach (var eq in data.Equipments)
//                                {
//                                    var name = eq.EquipmentName;
//                                    if (string.IsNullOrWhiteSpace(name) && equipments != null)
//                                    {
//                                        var equipment = equipments.FirstOrDefault(x => x.Id == eq.EquipmentId);
//                                        name = equipment?.Name;
//                                    }

//                                    if (string.IsNullOrWhiteSpace(name))
//                                    {
//                                        name = $"#{eq.EquipmentId}";
//                                    }

//                                    equipmentDisplays.Add(name);
//                                }
//                            }

//                            equipmentsJoined = equipmentDisplays.Any() ? string.Join(", ", equipmentDisplays) : string.Empty;
//                        }
//                        document.ReplaceText("{{Equipments}}", equipmentsJoined);

//                        // Thời gian sử dụng xe
//                        var vehiclesJoined = TinhToanThoiGianSuDungXe(data.Vehicles);
//                        if (string.IsNullOrWhiteSpace(vehiclesJoined))
//                        {
//                            // Nếu không có thời gian sử dụng, hiển thị danh sách tên xe
//                            var vehicleDisplays = new List<string>();
//                            if (data.Vehicles != null && data.Vehicles.Any())
//                            {
//                                foreach (var vehicle in data.Vehicles)
//                                {
//                                    var name = vehicle.VehicleName;
//                                    if (string.IsNullOrWhiteSpace(name))
//                                    {
//                                        name = !string.IsNullOrWhiteSpace(vehicle.VehicleCode)
//                                            ? vehicle.VehicleCode
//                                            : $"#{vehicle.VehicleId}";
//                                    }

//                                    vehicleDisplays.Add(name);
//                                }
//                            }

//                            vehiclesJoined = vehicleDisplays.Any() ? string.Join(", ", vehicleDisplays) : string.Empty;
//                        }
//                        document.ReplaceText("{{Vehicles}}", vehiclesJoined);

//                        //danh sách khu vực cúp nước
//                        var affectedAreasLines = data.AffectedAreas != null && data.AffectedAreas.Any()
//                            ? data.AffectedAreas
//                                .Select((area, index) =>
//                                {
//                                    var location = area.Location;
//                                    var duong = location?.TEN_DP ?? "-";
//                                    var kdc = location?.TEN_KDC ?? "-";
//                                    var phuong = location?.TEN_PHUONG ?? "-";
//                                    var startTime = area.StartTime?.ToString("dd/MM/yyyy HH:mm") ?? "-";
//                                    var endTime = area.EndTime?.ToString("dd/MM/yyyy HH:mm") ?? "-";

//                                    var scopeText = "-";
//                                    if (area.Scope.HasValue && Enum.IsDefined(typeof(ScopeEnum), area.Scope.Value))
//                                    {
//                                        scopeText = ((ScopeEnum)area.Scope.Value).GetDescription();
//                                    }

//                                    return $"+ KV{index + 1}: đường: {duong}; KDC: {kdc}; Phường: {phuong}; {startTime} -> {endTime}; phạm vi: {scopeText}";
//                                })
//                                .ToList()
//                            : new List<string>();
//                        document.ReplaceText("{{AffectedAreas}}", string.Join("\n", affectedAreasLines));

//                        //vật tư hư hỏng
//                        var damagedMaterialsLines = data.DamagedMaterials != null && data.DamagedMaterials.Any()
//                            ? data.DamagedMaterials
//                                .Select((item, index) =>
//                                {
//                                    var damagedMaterialName = item.DamagedMaterialName;
//                                    var damagedMaterialNameType = item.DamagedMaterialTypeName;
//                                    var diameterName = item.DiameterName;

//                                    return $"-Vật tư {index + 1}: {damagedMaterialName};vật liệu: {damagedMaterialNameType};đường kính: {diameterName};";
//                                })
//                                .ToList()
//                            : new List<string>();
//                        document.ReplaceText("{{DamagedMaterials}}", string.Join("\n", damagedMaterialsLines));

//                        //danh sách vật tư
//                        if (document.Tables.Count > 0)
//                        {
//                            var table = document.Tables[0];
//                            foreach (var item in tableData.StockOutDetails)
//                            {
//                                var row = table.InsertRow();

//                                row.Cells[0].Paragraphs[0].Append(item.MaterialName);
//                                row.Cells[1].Paragraphs[0].Append(tableData.InventoryName);
//                                row.Cells[2].Paragraphs[0].Append(item.UnitOfMeasurementName);
//                                row.Cells[3].Paragraphs[0].Append($"{item.QuantityUsed:N0}");
//                                //row.Cells[4].Paragraphs[0].Append(tableData.InventoryName);
//                                //row.Cells[5].Paragraphs[0].Append($"{item.QuantityReturn:N0}");
//                            }
//                        }

//                        resultStream.SetLength(0);
//                        document.SaveAs(resultStream);
//                    }

//                    resultStream.Position = 0;
//                    byte[] fileBytes = resultStream.ToArray();

//                    await DownloadFileFromStream($"{templateFileName}", fileBytes);
//                }
//            }
//        }

//        private string ToCheck(bool condition)
//        {
//            return condition ? "☒" : "☐";
//        }

//        private string ToCheck(bool? value)
//        {
//            return value.HasValue && value.Value ? "☒" : "☐";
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
//            // Nhóm theo ngày dựa trên StartTime
//            var groupByNgay = dsThoiGianNhanVien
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

//        public int? CalculateDurationMinutes(DateTime thoiGianBatDau, DateTime? thoiGianKetThuc)
//        {
//            if (!thoiGianKetThuc.HasValue)
//            {
//                return null;
//            }

//            return (int)(thoiGianKetThuc.Value - thoiGianBatDau).TotalMinutes;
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

//        public string TinhToanThoiGianSuDungXe(List<RepairVehicleModel> listXeSuDung)
//        {
//            if (listXeSuDung == null || !listXeSuDung.Any())
//                return string.Empty;

//            // Nhóm theo xe, hiển thị chuỗi điểm: A → B → C
//            var result = listXeSuDung
//                .Where(x => !string.IsNullOrWhiteSpace(x.VehicleName))
//                .GroupBy(x => new { x.VehicleId, x.VehicleName })
//                .OrderBy(g => g.Key.VehicleName)
//                .Select(g =>
//                {
//                    var tenXe = g.Key.VehicleName!.Trim();
//                    var rows = g.OrderBy(x => x.Order).ToList();

//                    // Lấy tất cả điểm: StartLocation đầu tiên + tất cả EndLocation
//                    var danhSachDiem = new List<string>();
//                    var firstStart = rows.FirstOrDefault()?.StartLocation;
//                    if (!string.IsNullOrWhiteSpace(firstStart))
//                        danhSachDiem.Add(firstStart.Trim());

//                    foreach (var row in rows)
//                    {
//                        if (!string.IsNullOrWhiteSpace(row.EndLocation))
//                            danhSachDiem.Add(row.EndLocation.Trim());
//                    }

//                    return danhSachDiem.Count > 0
//                        ? $"{tenXe} ({string.Join(" → ", danhSachDiem)})"
//                        : tenXe;
//                })
//                .ToList();

//            return string.Join(", ", result);
//        }

//        /// <summary>
//        /// Format thời gian của một xe, nhóm theo ngày
//        /// Output: "10h-11h, 13h20-17h [26/11], 7h30-10h [27/11]"
//        /// </summary>
//        private static string FormatThoiGianCuaXe(List<RepairVehicleModel> dsThoiGianXe)
//        {
//            // Nhóm theo ngày dựa trên StartTime
//            var groupByNgay = dsThoiGianXe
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

//        /// <summary>
//        /// Format thời gian của một thiết bị, nhóm theo ngày
//        /// Output: "10h-11h, 13h20-17h [26/11], 7h30-10h [27/11]"
//        /// </summary>
//        private static string FormatThoiGianCuaThietBi(List<RepairEquipmentModel> dsThoiGianThietBi)
//        {
//            // Nhóm theo ngày dựa trên StartTime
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

//    }
//}





