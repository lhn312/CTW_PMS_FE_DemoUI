using CTW_PMS_FE.Models;
using CTW_PMS_FE.Models.JartestTemplate;

namespace CTW_PMS_FE.Services.Interfaces;

public interface IJartestTemplateService
{
    Task<IReadOnlyList<JartestTemplateModel>> GetJartestTemplatesAsync(
        string? search = null,
        int? plantId = null,
        int? clusterId = null,
        bool? isActive = null,
        CancellationToken cancellationToken = default);

    Task<JartestTemplateModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<JartestTemplateFieldModel>> GetFieldsAsync(
        int jartestTemplateId, CancellationToken cancellationToken = default);

    Task<(bool Success, string Message)> CreateAsync(
        JartestTemplateModel model,
        IReadOnlyList<JartestTemplateFieldModel> fields,
        CancellationToken cancellationToken = default);

    Task<(bool Success, string Message)> UpdateAsync(
        JartestTemplateModel model,
        IReadOnlyList<JartestTemplateFieldModel> fields,
        CancellationToken cancellationToken = default);

    Task<ApiResult<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
