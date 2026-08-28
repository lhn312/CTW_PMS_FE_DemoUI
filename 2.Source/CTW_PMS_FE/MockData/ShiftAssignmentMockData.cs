using CTW_PMS_FE.Models.ShiftAssignment;
using CTW_PMS_FE.Services.Interfaces;

namespace CTW_PMS_FE.MockData;

public class ShiftAssignmentMockData
{
    private readonly List<ShiftAssignmentModel> _assignments;
    private int _nextId;

    public ShiftAssignmentMockData(IEmployeeService employeeService, IShiftService shiftService, IPlantClusterService clusterService)
    {
        _assignments = BuildSeedData(employeeService, shiftService, clusterService);
        _nextId = _assignments.Count == 0 ? 1 : _assignments.Max(x => x.Id) + 1;
    }

    public Task<IReadOnlyList<ShiftAssignmentModel>> GetWeekAsync(int plantId, DateOnly from, DateOnly to)
    {
        IReadOnlyList<ShiftAssignmentModel> result = _assignments
            .Where(x => x.PlantId == plantId && x.AssignmentDate >= from && x.AssignmentDate <= to)
            .OrderBy(x => x.AssignmentDate)
            .ThenBy(x => x.ShiftId)
            .Select(Clone)
            .ToList();
        return Task.FromResult(result);
    }

    public Task<ShiftAssignmentModel?> GetAsync(int plantId, DateOnly date, int shiftId)
    {
        var item = _assignments.FirstOrDefault(x =>
            x.PlantId == plantId && x.AssignmentDate == date && x.ShiftId == shiftId);
        return Task.FromResult(item is null ? null : Clone(item));
    }

    public Task<(bool Success, string Message)> SaveAsync(ShiftAssignmentModel model)
    {
        foreach (var cluster in model.Clusters.Where(x => x.Members.Any()))
        {
            if (string.IsNullOrWhiteSpace(cluster.LeaderUserId))
                return Task.FromResult((false, $"Cụm {cluster.ClusterName}: bắt buộc chọn Trưởng ca."));
            if (!cluster.Members.Any(x => x.UserId == cluster.LeaderUserId))
                return Task.FromResult((false, $"Cụm {cluster.ClusterName}: Trưởng ca phải thuộc danh sách nhân viên."));
        }

        var existing = _assignments.FirstOrDefault(x =>
            x.PlantId == model.PlantId &&
            x.AssignmentDate == model.AssignmentDate &&
            x.ShiftId == model.ShiftId);

        if (existing is null)
        {
            var item = Clone(model);
            item.Id = _nextId++;
            _assignments.Add(item);
        }
        else
        {
            existing.PlantName = model.PlantName;
            existing.ShiftCode = model.ShiftCode;
            existing.ShiftName = model.ShiftName;
            existing.Note = model.Note;
            existing.Clusters = model.Clusters.Select(CloneCluster).ToList();
        }
        return Task.FromResult((true, "Lưu phân công thành công."));
    }

    public Task<bool> DeleteAsync(int id)
    {
        var item = _assignments.FirstOrDefault(x => x.Id == id);
        if (item is null) return Task.FromResult(false);
        _assignments.Remove(item);
        return Task.FromResult(true);
    }

    private static ShiftAssignmentModel Clone(ShiftAssignmentModel x) => new()
    {
        Id = x.Id,
        PlantId = x.PlantId,
        PlantName = x.PlantName,
        AssignmentDate = x.AssignmentDate,
        ShiftId = x.ShiftId,
        ShiftCode = x.ShiftCode,
        ShiftName = x.ShiftName,
        Note = x.Note,
        Clusters = x.Clusters.Select(CloneCluster).ToList()
    };

    private static ShiftAssignmentClusterModel CloneCluster(ShiftAssignmentClusterModel c) => new()
    {
        ClusterId = c.ClusterId,
        ClusterName = c.ClusterName,
        TeamId = c.TeamId,
        TeamName = c.TeamName,
        LeaderUserId = c.LeaderUserId,
        LeaderName = c.LeaderName,
        Note = c.Note,
        Members = c.Members.Select(CloneMember).ToList()
    };

    private static ShiftAssignmentMemberModel CloneMember(ShiftAssignmentMemberModel m) => new()
    {
        UserId = m.UserId,
        EmployeeCode = m.EmployeeCode,
        FullName = m.FullName,
        DepartmentName = m.DepartmentName,
        Note = m.Note
    };

    private static List<ShiftAssignmentModel> BuildSeedData(
        IEmployeeService employeeService,
        IShiftService shiftService,
        IPlantClusterService clusterService)
    {
        var employees = employeeService.GetEmployeesAsync(plantId: 1, isActive: true).GetAwaiter().GetResult();
        var shifts = shiftService.GetShiftsAsync(plantId: 1, isActive: true).GetAwaiter().GetResult();
        var clusters = clusterService.GetPlantClustersAsync(plantId: 1, isActive: true).GetAwaiter().GetResult();

        if (!shifts.Any() || !clusters.Any() || !employees.Any())
            return [];

        var today = DateOnly.FromDateTime(DateTime.Today);
        int dow = (int)today.DayOfWeek;
        int daysFromMonday = dow == 0 ? 6 : dow - 1;
        var monday = today.AddDays(-daysFromMonday);

        var result = new List<ShiftAssignmentModel>();
        var id = 1;

        ShiftAssignmentMemberModel ToMember(string userId)
        {
            var e = employees.FirstOrDefault(x => x.UserId == userId);
            return e is null ? null! : new ShiftAssignmentMemberModel
            {
                UserId = e.UserId!,
                EmployeeCode = e.EmployeeCode,
                FullName = e.FullName,
                DepartmentName = e.DepartmentName
            };
        }

        ShiftAssignmentClusterModel MakeCluster(
            int clusterId, string clusterName,
            int? teamId, string? teamName,
            string? leaderUserId,
            params string[] memberIds)
        {
            var members = memberIds.Select(ToMember).Where(m => m is not null).ToList();
            var leader = members.FirstOrDefault(m => m.UserId == leaderUserId);
            return new ShiftAssignmentClusterModel
            {
                ClusterId = clusterId,
                ClusterName = clusterName,
                TeamId = teamId,
                TeamName = teamName,
                LeaderUserId = leader?.UserId,
                LeaderName = leader?.FullName,
                Members = members
            };
        }

        var c = clusters.ToList();
        var s = shifts.ToList();

        // Phân công 4 cụm đầy đủ cho từng ca (Ca 1, Ca 2, Ca 3), xoay vòng team/leader giữa các ca.
        List<ShiftAssignmentClusterModel> FullClusters(int shiftIndex) => shiftIndex switch
        {
            0 => new()
            {
                MakeCluster(c[0].Id, c[0].Name, 1, "Kíp A", "1", "1", "2", "3"),
                MakeCluster(c[1].Id, c[1].Name, 1, "Kíp A", "5", "5", "6"),
                MakeCluster(c[2].Id, c[2].Name, 2, "Kíp B", "2", "2", "7"),
                MakeCluster(c[3].Id, c[3].Name, null, null, "6", "3", "6"),
            },
            1 => new()
            {
                MakeCluster(c[0].Id, c[0].Name, 2, "Kíp B", "2", "2", "3", "7"),
                MakeCluster(c[1].Id, c[1].Name, 2, "Kíp B", "5", "5", "6"),
                MakeCluster(c[2].Id, c[0].Name, 1, "Kíp A", "1", "1", "2"),
                MakeCluster(c[3].Id, c[3].Name, null, null, "7", "7", "6"),
            },
            _ => new()
            {
                MakeCluster(c[0].Id, c[0].Name, 1, "Kíp A", "1", "1", "2"),
                MakeCluster(c[1].Id, c[1].Name, 2, "Kíp B", "5", "5", "6"),
                MakeCluster(c[2].Id, c[2].Name, 1, "Kíp A", "2", "2", "7"),
                MakeCluster(c[3].Id, c[3].Name, null, null, "3", "3", "6"),
            },
        };

        // Tuần này: Thứ 2 → Thứ 7 đầy đủ 3 ca, Chủ nhật để trống (test cell "Chưa phân công").
        const int emptyDayOffset = 6;
        for (int dayOffset = 0; dayOffset < 7; dayOffset++)
        {
            if (dayOffset == emptyDayOffset) continue;
            var date = monday.AddDays(dayOffset);

            for (int i = 0; i < s.Count; i++)
            {
                var shift = s[i];
                result.Add(new ShiftAssignmentModel
                {
                    Id = id++,
                    PlantId = 1,
                    PlantName = "Nhà máy nước Cần Thơ 1",
                    AssignmentDate = date,
                    ShiftId = shift.Id,
                    ShiftCode = shift.Code,
                    ShiftName = shift.Name,
                    Clusters = c.Count >= 4 ? FullClusters(i) : []
                });
            }
        }

        return result;
    }
}
