using CTW_PMS_FE.Models.ScadaTag;
using CTW_PMS_FE.Services.Interfaces;
using System.Collections.Concurrent;

namespace CTW_PMS_FE.Services.Mock;

public class PlantScadaMockService : IPlantScadaService
{
    private readonly IReadOnlyList<ScadaTagModel> _allTags;
    private readonly ConcurrentDictionary<(int PlantId, string TagKey, DateTime RecordTime), int> _readCounts = new();

    // Per-plant baseline + amplitude per TagKey. Synthesizes plausible water-treatment data.
    private static readonly Dictionary<int, Dictionary<string, (double Base, double Amp)>> _plantBaselines = new()
    {
        [1] = new()
        {
            ["RAW_WATER_FLOW"]          = (120.0, 15.0),
            ["RAW_WATER_PRESSURE"]      = (  2.5,  0.3),
            ["RAW_WATER_TEMP"]          = ( 28.0,  2.0),
            ["RAW_WATER_PH"]            = (  7.2,  0.2),
            ["CLEAN_WATER_FLOW"]        = (110.0, 12.0),
            ["CLEAN_WATER_PRESSURE"]    = (  3.2,  0.4),
            ["CLEAN_WATER_TEMP"]        = ( 28.0,  1.5),
            ["CLEAN_WATER_COLOR"]       = (  5.0,  1.0),
            ["CLEAN_WATER_CONDUCTIVITY"]= (450.0, 20.0),
            ["RAW_WATER_TURBIDITY"]     = (  8.0,  1.5),
            ["SETTLED_WATER_TURBIDITY"] = (  2.5,  0.4),
            ["CLEAN_WATER_CHLORINE"]    = (  0.6,  0.1),
            ["CLEAN_WATER_PH"]          = (  7.2,  0.2),
            ["POWER_CONSUMPTION"]       = (450.0, 30.0),
            ["VOLTAGE"]                 = (380.0,  5.0),
            ["CURRENT"]                 = (120.0, 10.0),
            ["POWER_FACTOR"]            = (  0.92, 0.02),
            ["PUMP_STATUS"]             = (  1.0,  0.0),
            ["FILTER_DIFF_PRESSURE"]    = (  0.8,  0.2),
            ["RESERVOIR_LEVEL"]         = (  3.5,  0.3),
            ["RESERVOIR_VOLUME"]        = ( 950.0, 50.0),
        },
        [2] = new()
        {
            ["RAW_WATER_FLOW"]          = ( 80.0, 10.0),
            ["RAW_WATER_PRESSURE"]      = (  2.2,  0.3),
            ["CLEAN_WATER_FLOW"]        = ( 75.0,  8.0),
            ["CLEAN_WATER_PRESSURE"]    = (  3.0,  0.3),
            ["RAW_WATER_TURBIDITY"]     = (  6.5,  1.0),
            ["SETTLED_WATER_TURBIDITY"] = (  2.2,  0.3),
            ["CLEAN_WATER_CHLORINE"]    = (  0.5,  0.1),
            ["CLEAN_WATER_PH"]          = (  7.0,  0.2),
            ["POWER_CONSUMPTION"]       = (310.0, 25.0),
            ["RESERVOIR_LEVEL"]         = (  3.2,  0.3),
            ["RESERVOIR_VOLUME"]        = ( 700.0, 40.0),
        },
        [3] = new()
        {
            ["RAW_WATER_FLOW"]          = ( 95.0, 12.0),
            ["RAW_WATER_PRESSURE"]      = (  2.4,  0.3),
            ["CLEAN_WATER_FLOW"]        = ( 88.0, 10.0),
            ["CLEAN_WATER_PRESSURE"]    = (  3.1,  0.4),
            ["RAW_WATER_TURBIDITY"]     = (  7.5,  1.3),
            ["SETTLED_WATER_TURBIDITY"] = (  2.4,  0.4),
            ["CLEAN_WATER_CHLORINE"]    = (  0.55, 0.1),
            ["CLEAN_WATER_PH"]          = (  7.1,  0.2),
            ["POWER_CONSUMPTION"]       = (380.0, 28.0),
            ["RESERVOIR_LEVEL"]         = (  3.3,  0.3),
            ["RESERVOIR_VOLUME"]        = ( 820.0, 45.0),
        },
    };

    public PlantScadaMockService(IScadaTagService scadaTagService)
    {
        _allTags = scadaTagService.GetScadaTagsAsync().GetAwaiter().GetResult();
    }

    public Task<IReadOnlyList<ScadaTagModel>> GetScadaTagsAsync(int plantId, CancellationToken ct = default)
    {
        // For mock: every plant exposes the same catalogue. Real impl: per-plant from Plant SCADA API.
        IReadOnlyList<ScadaTagModel> result = _allTags.ToList();
        return Task.FromResult(result);
    }

    public Task<decimal?> GetScadaValueAsync(int plantId, string tagKey, DateTime recordTime, CancellationToken ct = default)
    {
        if (!_plantBaselines.TryGetValue(plantId, out var plant)
            || !plant.TryGetValue(tagKey, out var cfg))
        {
            return Task.FromResult<decimal?>(null);
        }

        var (b, amp) = cfg;
        // Keep the value plausible for the requested business time, but add a small
        // per-read drift so repeated syncs at the same time are visible in the demo.
        var hour = recordTime.Hour + recordTime.Minute / 60.0;
        var diurnal = Math.Sin((hour / 24.0) * Math.PI * 2.0) * amp;
        var seed = (plantId * 1000) ^ tagKey.GetHashCode() ^ recordTime.Ticks.GetHashCode();
        var noise = ((seed & 0xFF) / 255.0 - 0.5) * amp * 0.2;
        var readCount = _readCounts.AddOrUpdate(
            (plantId, tagKey, recordTime),
            1,
            static (_, current) => current + 1);
        var liveDrift = ((readCount % 11) - 5) * amp * 0.01;
        var value = b + diurnal + noise + liveDrift;
        return Task.FromResult<decimal?>(Math.Round((decimal)value, 4));
    }
}
