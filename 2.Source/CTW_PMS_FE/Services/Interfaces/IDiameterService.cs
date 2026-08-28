using CTW_PMS_FE.Models;
using CTW_PMS_FE.Models.Common;

namespace CTW_PMS_FE.Services.Interfaces;

public interface IDiameterService
{
    Task<List<DiameterModel>> GetAllAsync(string keyword = "", int? status = -1);
    Task<DiameterModel?> GetByIdAsync(int id);
    Task<DiameterModel?> GetByNameAsync(string name);
    Task<ApiResult<DiameterModel>> CreateAsync(DiameterModel diameter);
    Task<ApiResult<DiameterModel>> UpdateAsync(int id, DiameterModel diameter);
    Task<ApiResult<bool>> DeleteAsync(int id);
}


