using CTW_PMS_FE.Models;
using CTW_PMS_FE.Models.Common;
using CTW_PMS_FE.Models.Department;
using CTW_PMS_FE.Models.Employee;
using CTW_PMS_FE.Services.Interfaces;

namespace CTW_PMS_FE.Services.Mock;

public class EmployeeMockService : IEmployeeService
{
    private readonly List<EmployeeModel> _seed;

    public EmployeeMockService(IPlantService plantService)
    {
        _seed = BuildSeedData();
        for (var index = 0; index < _seed.Count; index++)
        {
            _seed[index].Id = index + 1;
        }

        var plantNames = plantService.GetPlantsAsync()
            .GetAwaiter()
            .GetResult()
            .ToDictionary(x => x.Id, x => x.Name);

        foreach (var employee in _seed)
        {
            employee.PlantName = plantNames.GetValueOrDefault(employee.PlantId, employee.PlantName);
        }
    }

    public Task<PagedResult<EmployeeModel>> GetAllAsync(
        string? keyword = null,
        int? plantId = null,
        int? departmentId = null,
        bool? isActive = null,
        int pageNumber = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        pageNumber = pageNumber < 1 ? 1 : pageNumber;
        pageSize = pageSize < 1 ? 10 : pageSize;

        var filtered = ApplyFilters(_seed, keyword, plantId, departmentId, isActive)
            .OrderBy(e => e.EmployeeCode, StringComparer.OrdinalIgnoreCase)
            .ThenBy(e => e.UserId, StringComparer.OrdinalIgnoreCase)
            .ToList();

        var totalCount = filtered.Count;
        var items = filtered
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(Clone)
            .ToList();

        return Task.FromResult(new PagedResult<EmployeeModel>
        {
            Items = items,
            TotalCount = totalCount,
            PageIndex = pageNumber,
            PageSize = pageSize
        });
    }

    public Task<IReadOnlyList<EmployeeModel>> GetEmployeesAsync(
        string? search = null,
        int? plantId = null,
        int? departmentId = null,
        bool? isActive = null,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<EmployeeModel> result = ApplyFilters(_seed, search, plantId, departmentId, isActive)
            .OrderBy(e => e.EmployeeCode, StringComparer.OrdinalIgnoreCase)
            .ThenBy(e => e.UserId, StringComparer.OrdinalIgnoreCase)
            .Select(Clone)
            .ToList();
        return Task.FromResult(result);
    }

    public Task<IReadOnlyList<DepartmentModel>> GetDepartmentsAsync(
        int? plantId = null,
        CancellationToken cancellationToken = default)
    {
        var query = plantId.HasValue
            ? _seed.Where(e => e.PlantId == plantId.Value)
            : _seed;

        IReadOnlyList<DepartmentModel> result = query
            .GroupBy(e => e.DepartmentId)
            .Select(g => new DepartmentModel { Id = g.Key, Name = g.First().DepartmentName })
            .OrderBy(d => d.Id)
            .ToList();

        return Task.FromResult(result);
    }

    public Task<ApiResult<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var item = _seed.FirstOrDefault(x => x.Id == id);
        if (item is null)
            return Task.FromResult(new ApiResult<bool>(false, false, "Không tìm thấy nhân viên."));

        _seed.Remove(item);
        return Task.FromResult(new ApiResult<bool>(true, true, "Xóa nhân viên thành công."));
    }

    private static IEnumerable<EmployeeModel> ApplyFilters(
        IEnumerable<EmployeeModel> source,
        string? keyword,
        int? plantId,
        int? departmentId,
        bool? isActive)
    {
        var query = source;

        if (plantId.HasValue)
        {
            query = query.Where(e => e.PlantId == plantId.Value);
        }

        if (departmentId.HasValue)
        {
            query = query.Where(e => e.DepartmentId == departmentId.Value);
        }

        if (isActive.HasValue)
        {
            query = query.Where(e => e.IsActive == isActive.Value);
        }

        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var term = keyword.Trim();
            query = query.Where(e =>
                e.EmployeeCode.Contains(term, StringComparison.OrdinalIgnoreCase)
                || e.FullName.Contains(term, StringComparison.CurrentCultureIgnoreCase));
        }

        return query;
    }

    private static EmployeeModel Clone(EmployeeModel employee) => new()
    {
        Id = employee.Id,
        UserId = employee.UserId,
        EmployeeCode = employee.EmployeeCode,
        FullName = employee.FullName,
        PlantId = employee.PlantId,
        PlantName = employee.PlantName,
        DepartmentId = employee.DepartmentId,
        DepartmentName = employee.DepartmentName,
        PhoneNumber = employee.PhoneNumber,
        Email = employee.Email,
        IsActive = employee.IsActive
    };

    private static List<EmployeeModel> BuildSeedData() => new()
    {
        // Nhà máy nước Cần Thơ 1
        new() { UserId = "1",  EmployeeCode = "NV001", FullName = "Nguyễn Văn An",    PlantId = 1, PlantName = "Nhà máy nước Cần Thơ 1",    DepartmentId = 1, DepartmentName = "Tổ vận hành",  PhoneNumber = "0901234567", Email = "an.nv@gmail.com",     IsActive = true  },
        new() { UserId = "2",  EmployeeCode = "NV002", FullName = "Trần Thị Bích",    PlantId = 1, PlantName = "Nhà máy nước Cần Thơ 1",    DepartmentId = 1, DepartmentName = "Tổ vận hành",  PhoneNumber = "0901234568", Email = "bich.tt@gmail.com",   IsActive = true  },
        new() { UserId = "3",  EmployeeCode = "NV003", FullName = "Lê Minh Cường",    PlantId = 1, PlantName = "Nhà máy nước Cần Thơ 1",    DepartmentId = 2, DepartmentName = "Tổ bảo trì",   PhoneNumber = "0901234569", Email = "cuong.lm@gmail.com",  IsActive = true  },
        new() { UserId = "4",  EmployeeCode = "NV004", FullName = "Phạm Thị Dung",    PlantId = 1, PlantName = "Nhà máy nước Cần Thơ 1",    DepartmentId = 2, DepartmentName = "Tổ bảo trì",   PhoneNumber = "0901234570", Email = "dung.pt@gmail.com",   IsActive = true },
        new() { UserId = "5",  EmployeeCode = "NV005", FullName = "Hoàng Văn Em",     PlantId = 1, PlantName = "Nhà máy nước Cần Thơ 1",    DepartmentId = 3, DepartmentName = "Tổ điều phối", PhoneNumber = "0901234571", Email = "em.hv@gmail.com",     IsActive = true  },
        new() { UserId = "6",  EmployeeCode = "NV006", FullName = "Vũ Thị Phương",    PlantId = 1, PlantName = "Nhà máy nước Cần Thơ 1",    DepartmentId = 3, DepartmentName = "Tổ điều phối", PhoneNumber = "0901234572", Email = "phuong.vt@gmail.com", IsActive = true  },
        new() { UserId = "7",  EmployeeCode = "NV007", FullName = "Đặng Văn Giàu",    PlantId = 1, PlantName = "Nhà máy nước Cần Thơ 1",    DepartmentId = 1, DepartmentName = "Tổ vận hành",  PhoneNumber = "0901234573", Email = "giau.dv@gmail.com",   IsActive = true  },
        new() { UserId = "8",  EmployeeCode = "NV008", FullName = "Bùi Thị Hoa",      PlantId = 1, PlantName = "Nhà máy nước Cần Thơ 1",    DepartmentId = 2, DepartmentName = "Tổ bảo trì",   PhoneNumber = "0901234574", Email = "hoa.bt@gmail.com",    IsActive = true },

        // Nhà máy nước Hưng Phú
        new() { UserId = "9",  EmployeeCode = "NV009", FullName = "Ngô Văn Inh",      PlantId = 2, PlantName = "Nhà máy nước Hưng Phú",   DepartmentId = 4, DepartmentName = "Tổ kỹ thuật",  PhoneNumber = "0901234575", Email = "inh.nv@gmail.com.vn",   IsActive = true  },
        new() { UserId = "10", EmployeeCode = "NV010", FullName = "Đinh Thị Kim",      PlantId = 2, PlantName = "Nhà máy nước Hưng Phú",   DepartmentId = 4, DepartmentName = "Tổ kỹ thuật",  PhoneNumber = "0901234576", Email = "kim.dt@gmail.com.vn",   IsActive = true  },
        new() { UserId = "11", EmployeeCode = "NV011", FullName = "Trương Văn Long",   PlantId = 2, PlantName = "Nhà máy nước Hưng Phú",   DepartmentId = 5, DepartmentName = "Tổ vận hành",  PhoneNumber = "0901234577", Email = "long.tv@gmail.com.vn",  IsActive = true  },
        new() { UserId = "12", EmployeeCode = "NV012", FullName = "Phan Thị Mai",      PlantId = 2, PlantName = "Nhà máy nước Hưng Phú",   DepartmentId = 5, DepartmentName = "Tổ vận hành",  PhoneNumber = "0901234578", Email = "mai.pt@gmail.com.vn",   IsActive = true },
        new() { UserId = "13", EmployeeCode = "NV013", FullName = "Lý Văn Nam",        PlantId = 2, PlantName = "Nhà máy nước Hưng Phú",   DepartmentId = 4, DepartmentName = "Tổ kỹ thuật",  PhoneNumber = "0901234579", Email = "nam.lv@gmail.com.vn",   IsActive = true  },
        new() { UserId = "14", EmployeeCode = "NV014", FullName = "Cao Thị Oanh",      PlantId = 2, PlantName = "Nhà máy nước Hưng Phú",   DepartmentId = 5, DepartmentName = "Tổ vận hành",  PhoneNumber = "0901234580", Email = "oanh.ct@gmail.com.vn",  IsActive = true  },

        // Nhà máy nước Bông Vang
        new() { UserId = "15", EmployeeCode = "NV015", FullName = "Tô Văn Phúc",       PlantId = 3, PlantName = "Nhà máy nước Bông Vang", DepartmentId = 6, DepartmentName = "Tổ sản xuất",  PhoneNumber = "0901234581", Email = "phuc.tv@gmail.com.vn",  IsActive = true  },
        new() { UserId = "16", EmployeeCode = "NV016", FullName = "Mai Thị Quỳnh",      PlantId = 3, PlantName = "Nhà máy nước Bông Vang", DepartmentId = 6, DepartmentName = "Tổ sản xuất",  PhoneNumber = "0901234582", Email = "quynh.mt@gmail.com.vn", IsActive = true  },
        new() { UserId = "17", EmployeeCode = "NV017", FullName = "Châu Văn Rộng",      PlantId = 3, PlantName = "Nhà máy nước Bông Vang", DepartmentId = 7, DepartmentName = "Tổ hậu cần",   PhoneNumber = "0901234583", Email = "rong.cv@gmail.com.vn",  IsActive = true  },
        new() { UserId = "18", EmployeeCode = "NV018", FullName = "Trịnh Thị Sen",      PlantId = 3, PlantName = "Nhà máy nước Bông Vang", DepartmentId = 7, DepartmentName = "Tổ hậu cần",   PhoneNumber = "0901234584", Email = "sen.tt@gmail.com.vn",   IsActive = true },
        new() { UserId = "19", EmployeeCode = "NV019", FullName = "Dương Văn Thắng",    PlantId = 3, PlantName = "Nhà máy nước Bông Vang", DepartmentId = 6, DepartmentName = "Tổ sản xuất",  PhoneNumber = "0901234585", Email = "thang.dv@gmail.com.vn", IsActive = true  },
        new() { UserId = "20", EmployeeCode = "NV020", FullName = "Nguyễn Thị Uyên",    PlantId = 3, PlantName = "Nhà máy nước Bông Vang", DepartmentId = 7, DepartmentName = "Tổ hậu cần",   PhoneNumber = "0901234586", Email = "uyen.nt@gmail.com.vn",  IsActive = true  },
    };
}
