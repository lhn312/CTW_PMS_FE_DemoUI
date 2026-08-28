using CTW_PMS_FE.Models;
using CTW_PMS_FE.Models.Common;
using CTW_PMS_FE.Models.PlantCluster;

namespace CTW_PMS_FE.Services.Interfaces;

public interface IPlantClusterService
{
    Task<PagedResult<PlantClusterModel>> GetAllAsync(
        string? keyword = null,
        int? plantId = null,
        int? statusId = -1,
        int pageIndex = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default);

    Task<IReadOnlyList<PlantClusterModel>> GetPlantClustersAsync(
        string? search = null,
        int? plantId = null,
        bool? isActive = null,
        CancellationToken cancellationToken = default);

    Task<PlantClusterModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default);

    Task<(bool Success, string Message)> CreateAsync(
        PlantClusterModel model, CancellationToken cancellationToken = default);

    Task<(bool Success, string Message)> UpdateAsync(
        PlantClusterModel model, CancellationToken cancellationToken = default);

    Task<ApiResult<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default);
}
