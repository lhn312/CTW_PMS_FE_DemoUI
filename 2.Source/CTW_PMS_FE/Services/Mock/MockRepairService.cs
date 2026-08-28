//using CTW_PMS_FE.Models;
//using CTW_PMS_FE.Models.Repair;
//using CTW_PMS_FE.Models.Common;
//using CTW_PMS_FE.Models.StocksOut;
//using CTW_PMS_FE.Services.Interfaces;
//using CTW_PMS_FE.Enums;
//using CTW_WMS_FE.Enums;
//using CTW_PMS_FE.Helper;

//namespace CTW_PMS_FE.Services.Mock;

//public class MockRepairService : IRepairService
//{
//    private readonly List<RepairModel> seed;

//    public MockRepairService()
//    {
//        seed = BuildSeedData();
//    }

//    public Task<List<RepairModel>> GetAllAsync(string? search = null,
//        int statusId = -1,
//        int? MAKV = null,
//        DateTime? completedDateFrom = null,
//        DateTime? completedDateTo = null,
//        DateTime? acceptedDateFrom = null,
//        DateTime? acceptedDateTo = null)
//    {
//        IEnumerable<RepairModel> query = seed;

//        if (!string.IsNullOrWhiteSpace(search))
//        {
//            var kw = search.Trim().ToLower();
//            query = query.Where(x =>
//                (x.RepairNo?.ToLower().Contains(kw) ?? false) ||
//                (x.WorkContent?.ToLower().Contains(kw) ?? false) ||
//                (x.Address?.ToLower().Contains(kw) ?? false) ||
//                (x.NotificationNo?.ToLower().Contains(kw) ?? false) ||
//                (x.ReporterName?.ToLower().Contains(kw) ?? false));
//        }

//        if (statusId != -1)
//        {
//            // 0 = Chưa hoàn thành; 1 = Hoàn thành (theo UI Repair dùng IsCompleted)
//            query = query.Where(x => (x.IsCompleted ? 1 : 0) == statusId).ToList();
//        }

//        if (MAKV.HasValue)
//        {
//            var branchEnum = (BranchEnum)MAKV.Value;
//            query = query.Where(x => x.Branch.HasValue && x.Branch.Value == branchEnum).ToList();
//        }

//        if (completedDateFrom.HasValue)
//            query = query.Where(x => x.CompletedDate.HasValue && x.CompletedDate.Value.Date >= completedDateFrom.Value.Date);
//        if (completedDateTo.HasValue)
//            query = query.Where(x => x.CompletedDate.HasValue && x.CompletedDate.Value.Date <= completedDateTo.Value.Date);

//        if (acceptedDateFrom.HasValue)
//            query = query.Where(x => x.AcceptedDate.HasValue && x.AcceptedDate.Value.Date >= acceptedDateFrom.Value.Date);
//        if (acceptedDateTo.HasValue)
//            query = query.Where(x => x.AcceptedDate.HasValue && x.AcceptedDate.Value.Date <= acceptedDateTo.Value.Date);

//        var result = query.ToList();
//        return Task.FromResult(result);
//    }

//    public Task<RepairModel?> GetByIdAsync(long id)
//    {
//        return Task.FromResult(seed.FirstOrDefault(x => x.Id == id));
//    }

//    public Task<ApiResult<RepairModel>?> CreateAsync(RepairModel repair)
//    {
//        repair.Id = seed.Max(x => x.Id) + 1;
//        repair.RepairNo ??= $"WO-{DateTime.Now:yyyyMMdd}-{repair.Id:0000}";
//        repair.CreatedDate ??= DateTimeOffset.Now;
//        seed.Add(repair);
//        return Task.FromResult<ApiResult<RepairModel>?>(new ApiResult<RepairModel>(true, repair, "Tạo phiếu công tác (mock) thành công"));
//    }

//    public Task<ApiResult<RepairModel>?> UpdateAsync(long id, RepairModel repair)
//    {
//        var exist = seed.FindIndex(x => x.Id == id);
//        if (exist >= 0)
//        {
//            repair.Id = id;
//            seed[exist] = repair;
//            return Task.FromResult<ApiResult<RepairModel>?>(new ApiResult<RepairModel>(true, repair, "Cập nhật phiếu công tác (mock) thành công"));
//        }

//        return Task.FromResult<ApiResult<RepairModel>?>(new ApiResult<RepairModel>(false, "Không tìm thấy phiếu công tác"));
//    }

//    public Task<RepairModel?> GetRepairCacheAsync(string username)
//    {
//        // mock: trả về bản ghi mới nhất làm cache
//        return Task.FromResult(seed.OrderByDescending(x => x.CreatedDate).FirstOrDefault());
//    }

//    private static List<RepairModel> BuildSeedData()
//    {
//        var random = new Random(321);
//        var list = new List<RepairModel>();
//        var branches = new[] { BranchEnum.CN1, BranchEnum.CNAnBinh, BranchEnum.CNBongVang, BranchEnum.CNHungPhu };
//        var reporters = new[] { "Anh Hùng", "Chị Lan", "Anh Minh", "Chị Hoa" };
//        var sources = new[] { "CN1", "CN An Bình", "CN Bông Vang", "CN Hưng Phú" };
//        var employees = new[] { "Nguyễn Văn A", "Trần Thị B", "Lê Văn C", "Phạm D", "Võ E" };
        
//        for (int i = 1; i <= 30; i++)
//        {
//            var created = DateTimeOffset.Now.AddDays(-random.Next(0, 45));
//            var woDate = DateTime.Now.AddDays(-random.Next(0, 45));
//            var reportDate = woDate.AddDays(-random.Next(0, 2));
//            var isCompleted = random.Next(0, 2) == 1;
//            DateTime? completed = isCompleted ? woDate.AddDays(random.Next(0, 5)) : null;
//            var isAccepted = isCompleted && random.Next(0, 2) == 1;
//            DateTime? accepted = isAccepted ? completed?.AddDays(random.Next(0, 3)) : null;

//            // Tạo danh sách nhân viên ngẫu nhiên
//            var empCount = random.Next(2, 5);
//            var empList = Enumerable.Range(0, empCount)
//                .Select(idx => new EmployeeModel
//                {
//                    Id = idx + 1,
//                    Code = $"EMP{idx + 1:000}",
//                    Name = employees[random.Next(employees.Length)],
//                    PhoneNumber = $"09{random.Next(10000000, 99999999)}",
//                    PositionId = 3
//                })
//                .ToList();

//            var branchValue = branches[random.Next(branches.Length)];
//            // prefer using your existing GetDescription() extension; fallback to enum name
//            var sourceInfo = branchValue.GetDescription() ?? branchValue.ToString();

//            list.Add(new RepairModel
//            {
//                Id = i,
//                RepairNo = $"WO-{i:0000}",
//                RepairDate = woDate,
//                NoticationID = 1000 + i,
//                NotificationNo = $"NB-{i:0000}",
//                Address = $"{random.Next(1, 200)} Đường Số {random.Next(1, 50)}, Phường {random.Next(1, 12)}",
//                Branch = branchValue,
//                //SourceInfo = sources[random.Next(sources.Length)],
//                SourceInfo = sourceInfo,
//                ReporterName = reporters[random.Next(reporters.Length)],
//                ReporterPhone = $"09{random.Next(10000000, 99999999)}",
//                ReportDate = reportDate,
//                Employees = empList,
//                WorkContent = $"Sửa chữa điểm bể #{i}",
//                WorkLevel = (WorkLevelEnum)random.Next(1, 4),
//                Note = random.Next(0, 2) == 1 ? "Cần theo dõi thêm" : null,
//                SerialNumber = $"SN-{DateTime.Now:yyyyMMdd}-{i:0000}",
//                WorkTimeStart = DateTimeOffset.Now.AddDays(-random.Next(0, 30)),
//                WorkTimeEnd = DateTimeOffset.Now.AddDays(-random.Next(0, 30)).AddHours(random.Next(2, 8)),
//                IsLunchBreak = true,
//                WaterLossTime = random.Next(0, 10),
//                SurfaceType = SurfaceTypeEnum.BeTong,
//                SurfaceThickness = random.Next(5, 30),
//                PipeDepth = random.Next(1, 5),
//                TankType = TankTypeEnum.BeNgam,
//                SuspectedDate = DateTimeOffset.Now.AddDays(-random.Next(1, 10)),
//                WaterCutTimeStart = DateTimeOffset.Now.AddDays(-random.Next(0, 30)),
//                WaterCutTimeEnd = DateTimeOffset.Now.AddDays(-random.Next(0, 30)).AddHours(random.Next(4, 12)),
//                TankDescription = $"Bể chứa nước sạch khu dân cư #{i}",
//                ConfirmDate = woDate.AddDays(-random.Next(0, 2)),
//                AffectedArea = $"Phường {random.Next(1, 10)}",
//                Scope = ScopeEnum.MotPhan,
//                CauseType = CauseTypeEnum.VaCham,
//                DamagedMaterial = "Ống PVC",
//                MaterialType = "PVC",
//                Diameter = "D90",
//                AfterRepairImage = null,
//                StockOutId = random.Next(1, 200),
//                StockOutNo = $"SO-{DateTime.Now:yyyyMMdd}-{i:0000}",
//                StockOutDetails = new List<StockOutDetailModel>(),
//                IsCompleted = isCompleted,
//                CompletedDate = completed,
//                IsAccepted = isAccepted,
//                AcceptedDate = accepted,
//                CreatedDate = created,
//                CreatedUserName = "mock.user"
//            });
//        }
//        return list;
//    }
//}


