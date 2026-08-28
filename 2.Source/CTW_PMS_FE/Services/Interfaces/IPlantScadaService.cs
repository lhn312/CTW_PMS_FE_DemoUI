using CTW_PMS_FE.Models.ScadaTag;

namespace CTW_PMS_FE.Services.Interfaces;

public interface IPlantScadaService
{
    Task<IReadOnlyList<ScadaTagModel>> GetScadaTagsAsync(int plantId, CancellationToken ct = default);
    Task<decimal?> GetScadaValueAsync(int plantId, string tagKey, DateTime recordTime, CancellationToken ct = default);
}
