using CTW_PMS_FE.Enums;
using CTW_PMS_FE.Models;
using CTW_PMS_FE.Models.Field;
using CTW_PMS_FE.Models.JartestTemplate;
using CTW_PMS_FE.Models.Plant;
using CTW_PMS_FE.Models.PlantCluster;
using CTW_PMS_FE.Services.Interfaces;

namespace CTW_PMS_FE.Services.Mock;

public class JartestTemplateMockService : IJartestTemplateService
{
    private readonly IFieldService _fieldService;
    private readonly IPlantService _plantService;
    private readonly IPlantClusterService _plantClusterService;
    private readonly List<JartestTemplateModel> _seed;
    private readonly List<JartestTemplateFieldModel> _fields;
    private readonly object _lock = new();

    public JartestTemplateMockService(
        IFieldService fieldService,
        IPlantService plantService,
        IPlantClusterService plantClusterService)
    {
        _fieldService = fieldService;
        _plantService = plantService;
        _plantClusterService = plantClusterService;
        (_seed, _fields) = BuildSeedData();
    }

    public Task<IReadOnlyList<JartestTemplateModel>> GetJartestTemplatesAsync(
        string? search = null,
        int? plantId = null,
        int? clusterId = null,
        bool? isActive = null,
        CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            IEnumerable<JartestTemplateModel> query = _seed;
            if (plantId.HasValue) query = query.Where(x => x.PlantId == plantId.Value);
            if (clusterId.HasValue) query = query.Where(x => x.ClusterId == clusterId.Value);
            if (isActive.HasValue) query = query.Where(x => x.IsActive == isActive.Value);
            if (!string.IsNullOrWhiteSpace(search))
            {
                var keyword = search.Trim();
                query = query.Where(x => x.Code.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                                      || x.Name.Contains(keyword, StringComparison.CurrentCultureIgnoreCase));
            }

            IReadOnlyList<JartestTemplateModel> result = query
                .OrderBy(x => x.PlantId)
                .ThenBy(x => x.DisplayOrder)
                .ThenBy(x => x.Code)
                .Select(t => CloneTemplate(t, includeFields: false))
                .ToList();
            return Task.FromResult(result);
        }
    }

    public Task<JartestTemplateModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            var item = _seed.FirstOrDefault(x => x.Id == id);
            if (item is null) return Task.FromResult<JartestTemplateModel?>(null);
            var clone = CloneTemplate(item, includeFields: true);
            clone.Fields = _fields
                .Where(f => f.JartestTemplateId == id)
                .OrderBy(f => f.DisplayOrder)
                .Select(CloneField)
                .ToList();
            return Task.FromResult<JartestTemplateModel?>(clone);
        }
    }

    public Task<IReadOnlyList<JartestTemplateFieldModel>> GetFieldsAsync(
        int jartestTemplateId, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            IReadOnlyList<JartestTemplateFieldModel> result = _fields
                .Where(f => f.JartestTemplateId == jartestTemplateId)
                .OrderBy(f => f.DisplayOrder)
                .Select(CloneField)
                .ToList();
            return Task.FromResult(result);
        }
    }

    public Task<(bool Success, string Message)> CreateAsync(
        JartestTemplateModel model,
        IReadOnlyList<JartestTemplateFieldModel> fields,
        CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            if (HasDuplicateCode(model.PlantId, model.Code))
                return Task.FromResult((false, "Mã biểu mẫu Jartest đã tồn tại trong nhà máy này."));

            var item = CloneTemplate(model, includeFields: false);
            item.Id = _seed.Count == 0 ? 1 : _seed.Max(x => x.Id) + 1;
            Normalize(item);
            _seed.Add(item);

            PersistFields(item.Id, fields);
            return Task.FromResult((true, "Thêm biểu mẫu Jartest thành công."));
        }
    }

    public Task<(bool Success, string Message)> UpdateAsync(
        JartestTemplateModel model,
        IReadOnlyList<JartestTemplateFieldModel> fields,
        CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            var current = _seed.FirstOrDefault(x => x.Id == model.Id);
            if (current is null) return Task.FromResult((false, "Không tìm thấy biểu mẫu Jartest."));
            if (HasDuplicateCode(model.PlantId, model.Code, model.Id))
                return Task.FromResult((false, "Mã biểu mẫu Jartest đã tồn tại trong nhà máy này."));

            current.PlantId = model.PlantId;
            current.ClusterId = model.ClusterId;
            current.Code = model.Code;
            current.Name = model.Name;
            current.Description = model.Description;
            current.DisplayOrder = model.DisplayOrder;
            current.IsActive = model.IsActive;
            Normalize(current);

            _fields.RemoveAll(f => f.JartestTemplateId == current.Id);
            PersistFields(current.Id, fields);
            return Task.FromResult((true, "Cập nhật biểu mẫu Jartest thành công."));
        }
    }

    public Task<ApiResult<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            var item = _seed.FirstOrDefault(x => x.Id == id);
            if (item is null) return Task.FromResult(new ApiResult<bool>(false, false, "Không tìm thấy biểu mẫu Jartest."));
            _seed.Remove(item);
            _fields.RemoveAll(x => x.JartestTemplateId == id);
            return Task.FromResult(new ApiResult<bool>(true, true, "Xóa biểu mẫu Jartest thành công."));
        }
    }

    private bool HasDuplicateCode(int plantId, string code, int? excludedId = null) =>
        _seed.Any(x => x.Id != excludedId
            && x.PlantId == plantId
            && x.Code.Equals(code.Trim(), StringComparison.OrdinalIgnoreCase));

    private static void Normalize(JartestTemplateModel model)
    {
        model.Code = model.Code.Trim().ToUpperInvariant();
        model.Name = model.Name.Trim();
        model.Description = model.Description?.Trim();
    }

    private void PersistFields(int templateId, IReadOnlyList<JartestTemplateFieldModel> fields)
    {
        var fieldsById = _fieldService.GetFieldsAsync(isActive: true).GetAwaiter().GetResult()
            .Where(f => f.FieldScope == FieldScope.InShift)
            .ToDictionary(f => f.Id);

        var order = 1;
        foreach (var f in fields)
        {
            if (!fieldsById.TryGetValue(f.FieldId, out var meta)) continue;
            _fields.Add(new JartestTemplateFieldModel
            {
                Id = 0,
                JartestTemplateId = templateId,
                FieldId = meta.Id,
                FieldGroupId = meta.FieldGroupId,
                FieldGroupName = meta.FieldGroupName,
                FieldCode = meta.Code,
                FieldName = meta.Name,
                DataType = meta.DataType,
                Unit = meta.Unit,
                DisplayOrder = order++,
                IsActive = meta.IsActive
            });
        }
    }

    private static JartestTemplateModel CloneTemplate(JartestTemplateModel x, bool includeFields) => new()
    {
        Id = x.Id,
        PlantId = x.PlantId,
        PlantName = x.PlantName,
        ClusterId = x.ClusterId,
        ClusterName = x.ClusterName,
        Code = x.Code,
        Name = x.Name,
        Description = x.Description,
        DisplayOrder = x.DisplayOrder,
        IsActive = x.IsActive,
        Fields = includeFields ? new List<JartestTemplateFieldModel>(x.Fields) : new()
    };

    private static JartestTemplateFieldModel CloneField(JartestTemplateFieldModel x) => new()
    {
        Id = x.Id,
        JartestTemplateId = x.JartestTemplateId,
        FieldId = x.FieldId,
        FieldGroupId = x.FieldGroupId,
        FieldGroupName = x.FieldGroupName,
        FieldCode = x.FieldCode,
        FieldName = x.FieldName,
        DataType = x.DataType,
        Unit = x.Unit,
        DisplayOrder = x.DisplayOrder,
        IsActive = x.IsActive
    };

    private (List<JartestTemplateModel> Templates, List<JartestTemplateFieldModel> Fields) BuildSeedData()
    {
        var fields = _fieldService.GetFieldsAsync(isActive: true).GetAwaiter().GetResult()
            .Where(f => f.FieldScope == FieldScope.InShift)
            .ToDictionary(f => f.Code);

        var plants = _plantService.GetPlantsAsync().GetAwaiter().GetResult();
        var clusters = _plantClusterService.GetPlantClustersAsync(isActive: true)
            .GetAwaiter().GetResult();

        var clusterLookup = clusters.ToDictionary(c => (c.PlantId, c.Code), c => (c.Id, c.Name));

        var templates = new List<JartestTemplateModel>();
        var fieldRows = new List<JartestTemplateFieldModel>();

        var plant1 = plants.FirstOrDefault(p => p.Code == "CTW01");
        if (plant1 is not null)
        {
            var cum1Id = clusterLookup.TryGetValue((plant1.Id, "CUM1_01"), out var c1) ? (int?)c1.Id : null;
            templates.Add(new JartestTemplateModel
            {
                Id = 1,
                PlantId = plant1.Id,
                PlantName = plant1.Name,
                ClusterId = cum1Id,
                ClusterName = cum1Id.HasValue ? clusterLookup[(plant1.Id, "CUM1_01")].Name : null,
                Code = "JT_CUM1",
                Name = "Biểu mẫu Jartest Cụm 1",
                Description = "Jartest cho cụm xử lý 1",
                DisplayOrder = 1,
                IsActive = true
            });

            var fid = 1;
            var codes = new[] { "RAW_FLOW", "RAW_TURBIDITY", "RAW_PH", "CLEAN_CHLORINE", "CLEAN_PH", "PAC_DOSAGE", "CHLORINE_DOSAGE" };
            var order = 1;
            foreach (var code in codes)
            {
                if (!fields.TryGetValue(code, out var f)) continue;
                fieldRows.Add(new JartestTemplateFieldModel
                {
                    Id = fid++,
                    JartestTemplateId = 1,
                    FieldId = f.Id,
                    FieldGroupId = f.FieldGroupId,
                    FieldGroupName = f.FieldGroupName,
                    FieldCode = f.Code,
                    FieldName = f.Name,
                    DataType = f.DataType,
                    Unit = f.Unit,
                    DisplayOrder = order++,
                    IsActive = f.IsActive
                });
            }
        }

        

        return (templates, fieldRows);
    }
}
