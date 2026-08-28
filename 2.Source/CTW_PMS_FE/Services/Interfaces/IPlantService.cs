using CTW_PMS_FE.Models;
using CTW_PMS_FE.Models.Common;
using CTW_PMS_FE.Models.Plant;

namespace CTW_PMS_FE.Services.Interfaces;

public interface IPlantService
{
    Task<PagedResult<PlantModel>> GetAllAsync(
        string? keyword = null,
        int? statusId = -1,
        int pageIndex = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PlantModel>> GetPlantsAsync(
        string? search = null,
        bool? isActive = null,
        CancellationToken cancellationToken = default);

    Task<PlantModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<(bool Success, string Message)> CreateAsync(
        PlantModel model, CancellationToken cancellationToken = default);

    Task<(bool Success, string Message)> UpdateAsync(
        PlantModel model, CancellationToken cancellationToken = default);

    Task<ApiResult<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
