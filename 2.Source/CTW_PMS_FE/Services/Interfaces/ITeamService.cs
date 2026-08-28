using CTW_PMS_FE.Models;
using CTW_PMS_FE.Models.Common;
using CTW_PMS_FE.Models.Team;

namespace CTW_PMS_FE.Services.Interfaces;

public interface ITeamService
{
    Task<PagedResult<TeamModel>> GetAllAsync(
        string? keyword = null,
        int? plantId = null,
        bool? isActive = null,
        int pageNumber = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<TeamModel>> GetTeamsAsync(string? search = null, int? plantId = null,
        bool? isActive = null, CancellationToken cancellationToken = default);
    Task<TeamModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<(bool Success, string Message)> CreateAsync(TeamModel model, CancellationToken cancellationToken = default);
    Task<(bool Success, string Message)> UpdateAsync(TeamModel model, CancellationToken cancellationToken = default);
    Task<ApiResult<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default);
    bool AddMember(TeamModel team, TeamMemberModel member);
    void RemoveMember(TeamModel team, string userId);
    bool SelectLeader(TeamModel team, string userId);
}
