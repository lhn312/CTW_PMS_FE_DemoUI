using CTW_PMS_FE.Models;
using CTW_PMS_FE.Models.Common;
using CTW_PMS_FE.Models.FieldGroup;

namespace CTW_PMS_FE.Services.Interfaces;

public interface IFieldGroupService
{
    Task<PagedResult<FieldGroupModel>> GetAllAsync(
        string? keyword = null,
        bool? isActive = null,
        int pageNumber = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FieldGroupModel>> GetFieldGroupsAsync(
        string? search = null,
        bool? isActive = null,
        CancellationToken cancellationToken = default);

    Task<FieldGroupModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<(bool Success, string Message)> CreateAsync(
        FieldGroupModel model, CancellationToken cancellationToken = default);

    Task<(bool Success, string Message)> UpdateAsync(
        FieldGroupModel model, CancellationToken cancellationToken = default);

    Task<ApiResult<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
