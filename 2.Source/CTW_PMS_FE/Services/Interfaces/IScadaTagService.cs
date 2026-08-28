using CTW_PMS_FE.Models;
using CTW_PMS_FE.Models.Common;
using CTW_PMS_FE.Models.ScadaTag;

namespace CTW_PMS_FE.Services.Interfaces;

public interface IScadaTagService
{
    Task<PagedResult<ScadaTagModel>> GetAllAsync(
        string? keyword = null,
        bool? isActive = null,
        int pageNumber = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<ScadaTagModel>> GetScadaTagsAsync(
        string? search = null,
        bool? isActive = null,
        CancellationToken cancellationToken = default);

    Task<ScadaTagModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default);
    Task<ApiResult<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
