using CTW_PMS_FE.Enums;
using CTW_PMS_FE.Models;
using CTW_PMS_FE.Models.Common;
using CTW_PMS_FE.Models.Field;

namespace CTW_PMS_FE.Services.Interfaces;

public interface IFieldService
{
    Task<PagedResult<FieldModel>> GetAllAsync(
        string? keyword = null,
        int? fieldGroupId = null,
        FieldScope? fieldScope = null,
        bool? isActive = null,
        int pageNumber = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FieldModel>> GetFieldsAsync(
        string? search = null,
        int? fieldGroupId = null,
        FieldScope? fieldScope = null,
        bool? isActive = null,
        CancellationToken cancellationToken = default);

    Task<FieldModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<(bool Success, string Message)> CreateAsync(
        FieldModel model, CancellationToken cancellationToken = default);

    Task<(bool Success, string Message)> UpdateAsync(
        FieldModel model, CancellationToken cancellationToken = default);

    Task<ApiResult<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
