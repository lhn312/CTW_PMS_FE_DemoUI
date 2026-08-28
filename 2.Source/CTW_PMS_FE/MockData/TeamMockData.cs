using CTW_PMS_FE.Models.Employee;
using CTW_PMS_FE.Models.Plant;
using CTW_PMS_FE.Models.Team;
using CTW_PMS_FE.Services.Interfaces;

namespace CTW_PMS_FE.MockData;

public class TeamMockData
{
    private readonly IReadOnlyList<PlantModel> _plants;
    private readonly List<TeamModel> _teams;
    public TeamMockData(IEmployeeService employeeService, IPlantService plantService)
    {
        _plants = plantService.GetPlantsAsync().GetAwaiter().GetResult();
        var employees = employeeService.GetEmployeesAsync().GetAwaiter().GetResult();
        _teams = CreateDefaultData(employees);
    }

    public Task<List<TeamModel>> GetListAsync(int? plantId = null, string? search = null, bool? isActive = null)
    {
        IEnumerable<TeamModel> query = _teams;
        if (plantId.HasValue) query = query.Where(x => x.PlantId == plantId.Value);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim();
            query = query.Where(x => x.Code.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                                  || x.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase));
        }
        if (isActive.HasValue) query = query.Where(x => x.IsActive == isActive.Value);
        return Task.FromResult(query.OrderBy(x => x.PlantId).ThenBy(x => x.Code).Select(Clone).ToList());
    }

    public Task<TeamModel?> GetByIdAsync(int id)
    {
        var item = _teams.FirstOrDefault(x => x.Id == id);
        return Task.FromResult(item is null ? null : Clone(item));
    }

    public Task<(bool Success, string Message)> AddAsync(TeamModel model)
    {
        var validation = Validate(model);
        if (validation is not null) return Task.FromResult((false, validation));
        var item = Clone(model);
        item.Id = _teams.Count == 0 ? 1 : _teams.Max(x => x.Id) + 1;
        Normalize(item);
        _teams.Add(item);
        return Task.FromResult((true, "Thêm kíp trực thành công."));
    }

    public Task<(bool Success, string Message)> UpdateAsync(TeamModel model)
    {
        var current = _teams.FirstOrDefault(x => x.Id == model.Id);
        if (current is null) return Task.FromResult((false, "Không tìm thấy kíp trực."));
        var validation = Validate(model, model.Id);
        if (validation is not null) return Task.FromResult((false, validation));
        current.PlantId = model.PlantId;
        current.Code = model.Code;
        current.Name = model.Name;
        current.LeaderUserId = model.LeaderUserId;
        current.Description = model.Description;
        current.IsActive = model.IsActive;
        current.Members = model.Members.Select(CloneMember).ToList();
        Normalize(current);
        return Task.FromResult((true, "Cập nhật kíp trực thành công."));
    }

    public Task<bool> DeleteAsync(int id)
    {
        var item = _teams.FirstOrDefault(x => x.Id == id);
        if (item is null) return Task.FromResult(false);
        _teams.Remove(item);
        return Task.FromResult(true);
    }

    public static bool AddMember(TeamModel team, TeamMemberModel member)
    {
        if (team.Members.Any(x => x.UserId == member.UserId)) return false;
        team.Members.Add(CloneMember(member));
        return true;
    }

    public static void RemoveMember(TeamModel team, string userId)
    {
        team.Members.RemoveAll(x => x.UserId == userId);
        if (team.LeaderUserId == userId) team.LeaderUserId = null;
    }

    public static bool SelectLeader(TeamModel team, string userId)
    {
        if (!team.Members.Any(x => x.UserId == userId)) return false;
        team.LeaderUserId = userId;
        return true;
    }

    private string? Validate(TeamModel model, int? excludedId = null)
    {
        if (_teams.Any(x => x.Id != excludedId && x.PlantId == model.PlantId
            && x.Code.Equals(model.Code.Trim(), StringComparison.OrdinalIgnoreCase)))
            return "Mã kíp đã tồn tại trong nhà máy này.";
        if (model.Members.GroupBy(x => x.UserId).Any(x => x.Count() > 1))
            return "Danh sách thành viên có nhân viên bị trùng.";
        if (!string.IsNullOrWhiteSpace(model.LeaderUserId)
            && !model.Members.Any(x => x.UserId == model.LeaderUserId))
            return "Trưởng ca mặc định phải thuộc danh sách thành viên.";
        return null;
    }

    private void Normalize(TeamModel model)
    {
        model.PlantName = _plants.FirstOrDefault(x => x.Id == model.PlantId)?.Name ?? string.Empty;
        model.Code = model.Code.Trim().ToUpperInvariant();
        model.Name = model.Name.Trim();
        model.Description = model.Description?.Trim();
    }

    private static TeamModel Clone(TeamModel x) => new()
    {
        Id = x.Id, PlantId = x.PlantId, PlantName = x.PlantName, Code = x.Code, Name = x.Name,
        LeaderUserId = x.LeaderUserId, Description = x.Description, IsActive = x.IsActive,
        Members = x.Members.Select(CloneMember).ToList()
    };

    private static TeamMemberModel CloneMember(TeamMemberModel x) => new()
    {
        UserId = x.UserId, EmployeeCode = x.EmployeeCode, FullName = x.FullName, DepartmentName = x.DepartmentName
    };

    private static List<TeamModel> CreateDefaultData(IReadOnlyList<EmployeeModel> employees)
    {
        TeamModel Create(int id, int plantId, string code, string name, params string[] userIds)
        {
            var members = employees.Where(x => x.UserId is not null && userIds.Contains(x.UserId))
                .Select(x => new TeamMemberModel { UserId = x.UserId!, EmployeeCode = x.EmployeeCode, FullName = x.FullName, DepartmentName = x.DepartmentName }).ToList();
            return new TeamModel { Id = id, PlantId = plantId, PlantName = employees.First(x => x.PlantId == plantId).PlantName,
                Code = code, Name = name, LeaderUserId = members.FirstOrDefault()?.UserId, Description = $"{name} vận hành", IsActive = true, Members = members };
        }

        return
        [
            Create(1, 1, "KIPA", "Kíp A", "1", "2", "3", "5", "6"),
            Create(2, 1, "KIPB", "Kíp B", "2", "3", "5", "6", "7"),
            Create(3, 2, "KIPC", "Kíp C", "9", "10", "11", "13"),
            Create(4, 2, "KIPD", "Kíp D", "10", "11", "13", "14"),
            Create(5, 1, "KIPC", "Kíp C", "1", "3", "5", "6", "7")
        ];
    }
}
