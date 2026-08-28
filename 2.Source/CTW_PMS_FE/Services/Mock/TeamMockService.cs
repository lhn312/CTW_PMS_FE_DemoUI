using CTW_PMS_FE.MockData;
using CTW_PMS_FE.Models;
using CTW_PMS_FE.Models.Common;
using CTW_PMS_FE.Models.Team;
using CTW_PMS_FE.Services.Interfaces;

namespace CTW_PMS_FE.Services.Mock;

public class TeamMockService : ITeamService
{
    private readonly TeamMockData _data;

    public TeamMockService(TeamMockData data)
    {
        _data = data;
    }

    public async Task<PagedResult<TeamModel>> GetAllAsync(
        string? keyword = null,
        int? plantId = null,
        bool? isActive = null,
        int pageNumber = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var source = await _data.GetListAsync();
        var filtered = ApplyFilters(source, keyword, plantId, isActive)
            .OrderBy(x => x.PlantId)
            .ThenBy(x => x.Code, StringComparer.OrdinalIgnoreCase)
            .ThenBy(x => x.Id)
            .ToList();

        var totalCount = filtered.Count;
        var items = filtered
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToList();

        return new PagedResult<TeamModel> { Items = items, TotalCount = totalCount };
    }

    public async Task<IReadOnlyList<TeamModel>> GetTeamsAsync(
        string? search = null,
        int? plantId = null,
        bool? isActive = null,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var source = await _data.GetListAsync();
        return ApplyFilters(source, search, plantId, isActive)
            .OrderBy(x => x.PlantId)
            .ThenBy(x => x.Code, StringComparer.OrdinalIgnoreCase)
            .ThenBy(x => x.Id)
            .ToList();
    }

    public Task<TeamModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default) =>
        _data.GetByIdAsync(id);

    public Task<(bool Success, string Message)> CreateAsync(
        TeamModel model, CancellationToken cancellationToken = default) => _data.AddAsync(model);

    public Task<(bool Success, string Message)> UpdateAsync(
        TeamModel model, CancellationToken cancellationToken = default) => _data.UpdateAsync(model);

    public async Task<ApiResult<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var deleted = await _data.DeleteAsync(id);
        return deleted
            ? new ApiResult<bool>(true, true, "Xóa kíp trực thành công.")
            : new ApiResult<bool>(false, false, "Không tìm thấy kíp trực.");
    }

    public bool AddMember(TeamModel team, TeamMemberModel member) => TeamMockData.AddMember(team, member);

    public void RemoveMember(TeamModel team, string userId) => TeamMockData.RemoveMember(team, userId);

    public bool SelectLeader(TeamModel team, string userId) => TeamMockData.SelectLeader(team, userId);

    private static IEnumerable<TeamModel> ApplyFilters(
        IEnumerable<TeamModel> source,
        string? keyword,
        int? plantId,
        bool? isActive)
    {
        var query = source;
        if (plantId.HasValue)
        {
            query = query.Where(x => x.PlantId == plantId.Value);
        }
        if (isActive.HasValue)
        {
            query = query.Where(x => x.IsActive == isActive.Value);
        }
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            var term = keyword.Trim();
            query = query.Where(x =>
                x.Code.Contains(term, StringComparison.OrdinalIgnoreCase)
                || x.Name.Contains(term, StringComparison.CurrentCultureIgnoreCase));
        }
        return query;
    }
}
