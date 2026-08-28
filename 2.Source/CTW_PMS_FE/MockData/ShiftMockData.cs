using CTW_PMS_FE.Models.Shift;
using CTW_PMS_FE.Models.Plant;
using CTW_PMS_FE.Services.Interfaces;

namespace CTW_PMS_FE.MockData;

public class ShiftMockData
{
    private readonly IReadOnlyList<PlantModel> _plants;
    private readonly List<ShiftModel> _shifts;
    public ShiftMockData(IPlantService plantService)
    {
        _plants = plantService.GetPlantsAsync().GetAwaiter().GetResult();
        _shifts = BuildSeedData();
    }

    public Task<List<ShiftModel>> GetListAsync(int? plantId = null, string? search = null, bool? isActive = null)
    {
        IEnumerable<ShiftModel> query = _shifts;
        if (plantId.HasValue) query = query.Where(x => x.PlantId == plantId.Value);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim();
            query = query.Where(x => x.Code.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                                  || x.Name.Contains(keyword, StringComparison.OrdinalIgnoreCase));
        }
        if (isActive.HasValue) query = query.Where(x => x.IsActive == isActive.Value);

        return Task.FromResult(query.OrderBy(x => x.PlantId).ThenBy(x => x.StartTime).Select(Clone).ToList());
    }

    public Task<ShiftModel?> GetByIdAsync(int id)
    {
        var item = _shifts.FirstOrDefault(x => x.Id == id);
        return Task.FromResult(item is null ? null : Clone(item));
    }

    public Task<(bool Success, string Message)> AddAsync(ShiftModel model)
    {
        var item = Clone(model);
        item.Id = _shifts.Count == 0 ? 1 : _shifts.Max(x => x.Id) + 1;
        Normalize(item);
        _shifts.Add(item);
        return Task.FromResult((true, "Thêm ca trực thành công."));
    }

    public Task<(bool Success, string Message)> UpdateAsync(ShiftModel model)
    {
        var current = _shifts.FirstOrDefault(x => x.Id == model.Id);
        if (current is null) return Task.FromResult((false, "Không tìm thấy ca trực."));
        current.PlantId = model.PlantId;
        current.Code = model.Code;
        current.Name = model.Name;
        current.StartTime = model.StartTime;
        current.EndTime = model.EndTime;
        current.Description = model.Description;
        current.IsActive = model.IsActive;
        Normalize(current);
        return Task.FromResult((true, "Cập nhật ca trực thành công."));
    }

    public Task<bool> DeleteAsync(int id)
    {
        var item = _shifts.FirstOrDefault(x => x.Id == id);
        if (item is null) return Task.FromResult(false);
        _shifts.Remove(item);
        return Task.FromResult(true);
    }

    private void Normalize(ShiftModel model)
    {
        model.PlantName = _plants.FirstOrDefault(x => x.Id == model.PlantId)?.Name ?? string.Empty;
        model.Code = model.Code.Trim().ToUpperInvariant();
        model.Name = model.Name.Trim();
        model.Description = model.Description?.Trim();
    }

    private static ShiftModel Clone(ShiftModel x) => new()
    {
        Id = x.Id, PlantId = x.PlantId, PlantName = x.PlantName, Code = x.Code, Name = x.Name,
        StartTime = x.StartTime, EndTime = x.EndTime, Description = x.Description, IsActive = x.IsActive
    };

    private List<ShiftModel> BuildSeedData()
    {
        var result = new List<ShiftModel>();
        var id = 1;
        foreach (var plant in _plants)
        {
            result.Add(new() { Id = id++, PlantId = plant.Id, PlantName = plant.Name, Code = "CA01", Name = "Ca 1", StartTime = new(6, 0), EndTime = new(13, 0), Description = "Ca sáng", IsActive = true });
            result.Add(new() { Id = id++, PlantId = plant.Id, PlantName = plant.Name, Code = "CA02", Name = "Ca 2", StartTime = new(14, 0), EndTime = new(21, 0), Description = "Ca chiều", IsActive = true });
            result.Add(new() { Id = id++, PlantId = plant.Id, PlantName = plant.Name, Code = "CA03", Name = "Ca 3", StartTime = new(22, 0), EndTime = new(5, 0), Description = "Ca đêm", IsActive = true });
        }
        return result;
    }
}
