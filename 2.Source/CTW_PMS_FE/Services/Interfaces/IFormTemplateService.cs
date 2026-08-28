using CTW_PMS_FE.Models;
using CTW_PMS_FE.Models.FormTemplate;

namespace CTW_PMS_FE.Services.Interfaces;

public interface IFormTemplateService
{
    Task<IReadOnlyList<FormTemplateModel>> GetFormTemplatesAsync(
        string? search = null,
        int? plantId = null,
        bool? isActive = null,
        CancellationToken cancellationToken = default);

    Task<FormTemplateModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<IReadOnlyList<FormFieldModel>> GetFormFieldsAsync(
        int formTemplateId, CancellationToken cancellationToken = default);

    Task<(bool Success, string Message)> CreateAsync(
        FormTemplateModel model,
        IReadOnlyList<FormFieldModel> formFields,
        CancellationToken cancellationToken = default);

    Task<(bool Success, string Message)> UpdateAsync(
        FormTemplateModel model,
        IReadOnlyList<FormFieldModel> formFields,
        CancellationToken cancellationToken = default);

    Task<ApiResult<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
