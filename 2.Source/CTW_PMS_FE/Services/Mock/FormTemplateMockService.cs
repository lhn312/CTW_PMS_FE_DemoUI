using CTW_PMS_FE.Models;
using CTW_PMS_FE.Enums;
using CTW_PMS_FE.Models.Field;
using CTW_PMS_FE.Models.FormTemplate;
using CTW_PMS_FE.Services.Interfaces;

namespace CTW_PMS_FE.Services.Mock;

public class FormTemplateMockService : IFormTemplateService
{
    private readonly IFieldService _fieldService;
    private readonly IPlantClusterService _plantClusterService;
    private readonly List<FormTemplateModel> _seed;
    private readonly List<FormFieldModel> _formFields;
    private readonly object _lock = new();

    public FormTemplateMockService(IFieldService fieldService, IPlantClusterService plantClusterService)
    {
        _fieldService = fieldService;
        _plantClusterService = plantClusterService;
        (_seed, _formFields) = BuildSeedData();
    }

    public Task<IReadOnlyList<FormTemplateModel>> GetFormTemplatesAsync(
        string? search = null,
        int? plantId = null,
        bool? isActive = null,
        CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            IEnumerable<FormTemplateModel> query = _seed;
            if (plantId.HasValue) query = query.Where(x => x.PlantId == plantId.Value);
            if (isActive.HasValue) query = query.Where(x => x.IsActive == isActive.Value);
            if (!string.IsNullOrWhiteSpace(search))
            {
                var keyword = search.Trim();
                query = query.Where(x => x.Code.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                                      || x.Name.Contains(keyword, StringComparison.CurrentCultureIgnoreCase));
            }

            IReadOnlyList<FormTemplateModel> result = query
                .OrderBy(x => x.PlantId)
                .ThenBy(x => x.DisplayOrder)
                .ThenBy(x => x.Code)
                .Select(x => CloneTemplate(x, includeFields: false))
                .ToList();
            return Task.FromResult(result);
        }
    }

    public Task<FormTemplateModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            var item = _seed.FirstOrDefault(x => x.Id == id);
            if (item is null) return Task.FromResult<FormTemplateModel?>(null);
            var clone = CloneTemplate(item, includeFields: true);
            clone.FormFields = _formFields
                .Where(f => f.FormTemplateId == id)
                .OrderBy(f => f.DisplayOrder)
                .Select(CloneFormField)
                .ToList();
            return Task.FromResult<FormTemplateModel?>(clone);
        }
    }

    public Task<IReadOnlyList<FormFieldModel>> GetFormFieldsAsync(
        int formTemplateId, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            IReadOnlyList<FormFieldModel> result = _formFields
                .Where(f => f.FormTemplateId == formTemplateId)
                .OrderBy(f => f.DisplayOrder)
                .Select(CloneFormField)
                .ToList();
            return Task.FromResult(result);
        }
    }

    public Task<(bool Success, string Message)> CreateAsync(
        FormTemplateModel model,
        IReadOnlyList<FormFieldModel> formFields,
        CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            if (HasDuplicateCode(model.PlantId, model.Code))
                return Task.FromResult((false, "Mã biểu mẫu đã tồn tại trong nhà máy này."));

            var item = CloneTemplate(model, includeFields: false);
            item.Id = _seed.Count == 0 ? 1 : _seed.Max(x => x.Id) + 1;
            Normalize(item);
            _seed.Add(item);

            PersistFormFields(item.Id, formFields);
            return Task.FromResult((true, "Thêm biểu mẫu thành công."));
        }
    }

    public Task<(bool Success, string Message)> UpdateAsync(
        FormTemplateModel model,
        IReadOnlyList<FormFieldModel> formFields,
        CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            var current = _seed.FirstOrDefault(x => x.Id == model.Id);
            if (current is null) return Task.FromResult((false, "Không tìm thấy biểu mẫu."));
            if (HasDuplicateCode(model.PlantId, model.Code, model.Id))
                return Task.FromResult((false, "Mã biểu mẫu đã tồn tại trong nhà máy này."));

            current.PlantId = model.PlantId;
            current.Code = model.Code;
            current.Name = model.Name;
            current.Description = model.Description;
            current.DisplayOrder = model.DisplayOrder;
            current.IsActive = model.IsActive;
            current.PlantClusterId = model.PlantClusterId;
            Normalize(current);

            _formFields.RemoveAll(f => f.FormTemplateId == current.Id);
            PersistFormFields(current.Id, formFields);
            return Task.FromResult((true, "Cập nhật biểu mẫu thành công."));
        }
    }

    public Task<ApiResult<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        lock (_lock)
        {
            var item = _seed.FirstOrDefault(x => x.Id == id);
            if (item is null) return Task.FromResult(new ApiResult<bool>(false, false, "Không tìm thấy biểu mẫu."));
            _seed.Remove(item);
            _formFields.RemoveAll(x => x.FormTemplateId == id);
            return Task.FromResult(new ApiResult<bool>(true, true, "Xóa biểu mẫu thành công."));
        }
    }

    private bool HasDuplicateCode(int plantId, string code, int? excludedId = null) =>
        _seed.Any(x => x.Id != excludedId
            && x.PlantId == plantId
            && x.Code.Equals(code.Trim(), StringComparison.OrdinalIgnoreCase));

    private static void Normalize(FormTemplateModel model)
    {
        model.Code = model.Code.Trim().ToUpperInvariant();
        model.Name = model.Name.Trim();
        model.Description = model.Description?.Trim();
    }

    private void PersistFormFields(int formTemplateId, IReadOnlyList<FormFieldModel> fields)
    {
        var fieldsById = _fieldService.GetFieldsAsync().GetAwaiter().GetResult()
            .ToDictionary(f => f.Id);

        var order = 1;
        foreach (var f in fields)
        {
            if (!fieldsById.TryGetValue(f.FieldId, out var fieldMeta)) continue;
            _formFields.Add(new FormFieldModel
            {
                Id = 0,
                FormTemplateId = formTemplateId,
                FieldId = fieldMeta.Id,
                DisplayOrder = order++,
                FieldCode = fieldMeta.Code,
                FieldName = fieldMeta.Name,
                FieldGroupName = fieldMeta.FieldGroupName,
                Unit = fieldMeta.Unit,
                FieldScope = fieldMeta.FieldScope,
                IsScada = !string.IsNullOrWhiteSpace(fieldMeta.ScadaTagKey)
            });
        }
    }

    private static FormTemplateModel CloneTemplate(FormTemplateModel x, bool includeFields) => new()
    {
        Id = x.Id,
        PlantId = x.PlantId,
        PlantName = x.PlantName,
        Code = x.Code,
        Name = x.Name,
        Description = x.Description,
        DisplayOrder = x.DisplayOrder,
        IsActive = x.IsActive,
        PlantClusterId = x.PlantClusterId,
        FormFields = includeFields ? new List<FormFieldModel>(x.FormFields) : new()
    };

    private static FormFieldModel CloneFormField(FormFieldModel x) => new()
    {
        Id = x.Id,
        FormTemplateId = x.FormTemplateId,
        FieldId = x.FieldId,
        DisplayOrder = x.DisplayOrder,
        FieldCode = x.FieldCode,
        FieldName = x.FieldName,
        FieldGroupName = x.FieldGroupName,
        Unit = x.Unit,
        FieldScope = x.FieldScope,
        IsScada = x.IsScada
    };

    private (List<FormTemplateModel> Templates, List<FormFieldModel> Fields) BuildSeedData()
    {
        var fields = _fieldService.GetFieldsAsync().GetAwaiter().GetResult();
        var byCode = fields.ToDictionary(f => f.Code);

        var clusters = _plantClusterService.GetPlantClustersAsync(isActive: true)
            .GetAwaiter().GetResult();
        var clusterIdByCode = clusters.ToDictionary(c => (c.PlantId, c.Code), c => c.Id);

        var templates = new List<FormTemplateModel>
        {
            new() { Id = 1, PlantId = 1, PlantName = "Nhà máy nước Cần Thơ 1", Code = "FORM_CUM1",  Name = "Nhật ký vận hành Cụm 1",   Description = "Biểu mẫu nhật ký cho cụm 1",        DisplayOrder = 1, IsActive = true, PlantClusterId = clusterIdByCode.TryGetValue((1, "CUM1_01"), out var id1) ? id1 : null },
            new() { Id = 2, PlantId = 1, PlantName = "Nhà máy nước Cần Thơ 1", Code = "FORM_CUM2",  Name = "Nhật ký vận hành Cụm 2",   Description = "Biểu mẫu nhật ký cho cụm 2",        DisplayOrder = 2, IsActive = true, PlantClusterId = clusterIdByCode.TryGetValue((1, "CUM2_01"), out var id2) ? id2 : null },
            new() { Id = 3, PlantId = 1, PlantName = "Nhà máy nước Cần Thơ 1", Code = "FORM_CUM34", Name = "Nhật ký vận hành Cụm 3-4", Description = "Biểu mẫu nhật ký cho cụm 3-4",      DisplayOrder = 3, IsActive = true, PlantClusterId = clusterIdByCode.TryGetValue((1, "CUM34_01"), out var id3) ? id3 : null },
            new() { Id = 4, PlantId = 1, PlantName = "Nhà máy nước Cần Thơ 1", Code = "FORM_EPBUN", Name = "Nhật ký vận hành Ép bùn",  Description = "Biểu mẫu nhật ký cho cụm ép bùn",    DisplayOrder = 4, IsActive = true, PlantClusterId = clusterIdByCode.TryGetValue((1, "EPBUN_01"), out var id4) ? id4 : null },
        };

        var formFields = new List<FormFieldModel>();
        var fid = 1;

        // InShift + EndShift selections per template.
        var seedAssignments = new Dictionary<int, (string[] InShift, string[] EndShift)>
        {
            [1] = (new[] { "RAW_FLOW", "RAW_PRESSURE", "CLEAN_FLOW", "CLEAN_PRESSURE", "RESERVOIR_LEVEL", "RAW_TURBIDITY", "SETTLED_TURBIDITY", "CLEAN_CHLORINE", "CLEAN_PH", "PAC_DOSAGE", "CHLORINE_DOSAGE" },
                   new[] { "POWER_TOTAL", "CHEMICAL_USED", "PUMP_RUNTIME" }),
            [2] = (new[] { "CLEAN_FLOW", "CLEAN_PRESSURE", "CLEAN_CHLORINE", "CLEAN_PH" },
                   new[] { "PUMP_RUNTIME", "POWER_TOTAL" }),
            [3] = (new[] { "PAC_DOSAGE", "CHLORINE_DOSAGE", "RAW_TURBIDITY", "SETTLED_TURBIDITY", "CLEAN_CHLORINE" },
                   new[] { "POWER_TOTAL", "CHEMICAL_USED" }),
            [4] = (new[] { "PAC_DOSAGE", "CHLORINE_DOSAGE" },
                   new[] { "PUMP_RUNTIME", "OPERATION_NOTE", "PENDING_WORK" }),
            [5] = (new[] { "RAW_FLOW", "RAW_PRESSURE", "CLEAN_FLOW", "CLEAN_PRESSURE", "RAW_TURBIDITY", "SETTLED_TURBIDITY" },
                   new[] { "POWER_TOTAL", "CHEMICAL_USED" }),
            [6] = (new[] { "CLEAN_FLOW", "CLEAN_PRESSURE", "CLEAN_CHLORINE", "CLEAN_PH" },
                   new[] { "PUMP_RUNTIME", "POWER_TOTAL" }),
            [7] = (new[] { "PAC_DOSAGE", "CHLORINE_DOSAGE", "RAW_TURBIDITY", "SETTLED_TURBIDITY", "CLEAN_CHLORINE" },
                   new[] { "POWER_TOTAL", "CHEMICAL_USED" }),
            [8] = (new[] { "PAC_DOSAGE", "CHLORINE_DOSAGE" },
                   new[] { "PUMP_RUNTIME", "OPERATION_NOTE", "PENDING_WORK" }),
        };

        foreach (var (templateId, (inShift, endShift)) in seedAssignments)
        {
            var order = 1;
            foreach (var code in inShift)
            {
                if (!byCode.TryGetValue(code, out var f) || f.FieldScope != FieldScope.InShift) continue;
                formFields.Add(new FormFieldModel
                {
                    Id = fid++,
                    FormTemplateId = templateId,
                    FieldId = f.Id,
                    DisplayOrder = order++,
                    FieldCode = f.Code,
                    FieldName = f.Name,
                    FieldGroupName = f.FieldGroupName,
                    Unit = f.Unit,
                    FieldScope = f.FieldScope,
                    IsScada = !string.IsNullOrWhiteSpace(f.ScadaTagKey)
                });
            }
            foreach (var code in endShift)
            {
                if (!byCode.TryGetValue(code, out var f) || f.FieldScope != FieldScope.EndShift) continue;
                formFields.Add(new FormFieldModel
                {
                    Id = fid++,
                    FormTemplateId = templateId,
                    FieldId = f.Id,
                    DisplayOrder = order++,
                    FieldCode = f.Code,
                    FieldName = f.Name,
                    FieldGroupName = f.FieldGroupName,
                    Unit = f.Unit,
                    FieldScope = f.FieldScope,
                    IsScada = !string.IsNullOrWhiteSpace(f.ScadaTagKey)
                });
            }
        }

        return (templates, formFields);
    }
}
