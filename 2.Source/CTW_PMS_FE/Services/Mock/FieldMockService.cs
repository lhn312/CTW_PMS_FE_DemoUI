using CTW_PMS_FE.Enums;
using CTW_PMS_FE.Models;
using CTW_PMS_FE.Models.Common;
using CTW_PMS_FE.Models.Field;
using CTW_PMS_FE.Models.FieldGroup;
using CTW_PMS_FE.Services.Interfaces;

namespace CTW_PMS_FE.Services.Mock;

public class FieldMockService : IFieldService
{
    private readonly IReadOnlyList<FieldGroupModel> _fieldGroups;
    private readonly List<FieldModel> _seed;
    public FieldMockService(IFieldGroupService fieldGroupService)
    {
        _fieldGroups = fieldGroupService.GetFieldGroupsAsync().GetAwaiter().GetResult();
        _seed = BuildSeedData();
    }

    public Task<PagedResult<FieldModel>> GetAllAsync(
        string? keyword = null,
        int? fieldGroupId = null,
        FieldScope? fieldScope = null,
        bool? isActive = null,
        int pageNumber = 1,
        int pageSize = 10,
        CancellationToken cancellationToken = default)
    {
        var filtered = ApplyFilters(_seed, keyword, fieldGroupId, fieldScope, isActive)
            .OrderBy(x => x.FieldGroupId)
            .ThenBy(x => x.Code, StringComparer.OrdinalIgnoreCase)
            .ThenBy(x => x.Id)
            .ToList();

        var totalCount = filtered.Count;
        var items = filtered
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .Select(Clone)
            .ToList();

        return Task.FromResult(new PagedResult<FieldModel>
        {
            Items = items,
            TotalCount = totalCount,
            PageIndex = pageNumber,
            PageSize = pageSize
        });
    }

    public Task<IReadOnlyList<FieldModel>> GetFieldsAsync(
        string? search = null,
        int? fieldGroupId = null,
        FieldScope? fieldScope = null,
        bool? isActive = null,
        CancellationToken cancellationToken = default)
    {
        IReadOnlyList<FieldModel> result = ApplyFilters(_seed, search, fieldGroupId, fieldScope, isActive)
            .OrderBy(x => x.FieldGroupId)
            .ThenBy(x => x.Code, StringComparer.OrdinalIgnoreCase)
            .ThenBy(x => x.Id)
            .Select(Clone)
            .ToList();
        return Task.FromResult(result);
    }

    public Task<FieldModel?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var item = _seed.FirstOrDefault(x => x.Id == id);
        return Task.FromResult(item is null ? null : Clone(item));
    }

    public Task<(bool Success, string Message)> CreateAsync(
        FieldModel model, CancellationToken cancellationToken = default)
    {
        var item = Clone(model);
        item.Id = _seed.Count == 0 ? 1 : _seed.Max(x => x.Id) + 1;
        Normalize(item);
        _seed.Add(item);
        return Task.FromResult((true, "Thêm chỉ số thành công."));
    }

    public Task<(bool Success, string Message)> UpdateAsync(
        FieldModel model, CancellationToken cancellationToken = default)
    {
        var current = _seed.FirstOrDefault(x => x.Id == model.Id);
        if (current is null) return Task.FromResult((false, "Không tìm thấy chỉ số."));
        current.FieldGroupId = model.FieldGroupId;
        current.Code = model.Code;
        current.Name = model.Name;
        current.Unit = model.Unit;
        current.Description = model.Description;
        current.DataType = model.DataType;
        current.DecimalPlaces = model.DecimalPlaces;
        current.FieldScope = model.FieldScope;
        current.ScadaTagKey = model.ScadaTagKey;
        current.IsActive = model.IsActive;
        Normalize(current);
        return Task.FromResult((true, "Cập nhật chỉ số thành công."));
    }

    public Task<ApiResult<bool>> DeleteAsync(int id, CancellationToken cancellationToken = default)
    {
        var item = _seed.FirstOrDefault(x => x.Id == id);
        if (item is null) return Task.FromResult(new ApiResult<bool>(false, false, "Không tìm thấy chỉ số."));
        _seed.Remove(item);
        return Task.FromResult(new ApiResult<bool>(true, true, "Xóa chỉ số thành công."));
    }

    private static IEnumerable<FieldModel> ApplyFilters(
        IEnumerable<FieldModel> source,
        string? search,
        int? fieldGroupId,
        FieldScope? fieldScope,
        bool? isActive)
    {
        IEnumerable<FieldModel> query = source;
        if (fieldGroupId.HasValue) query = query.Where(x => x.FieldGroupId == fieldGroupId.Value);
        if (fieldScope.HasValue) query = query.Where(x => x.FieldScope == fieldScope.Value);
        if (isActive.HasValue) query = query.Where(x => x.IsActive == isActive.Value);
        if (!string.IsNullOrWhiteSpace(search))
        {
            var keyword = search.Trim();
            query = query.Where(x => x.Code.Contains(keyword, StringComparison.OrdinalIgnoreCase)
                                  || x.Name.Contains(keyword, StringComparison.CurrentCultureIgnoreCase));
        }

        return query;
    }

    private void Normalize(FieldModel model)
    {
        model.Code = model.Code.Trim().ToUpperInvariant();
        model.Name = model.Name.Trim();
        model.Unit = model.Unit?.Trim();

        // Tương thích dữ liệu cũ/UI cũ từng dùng 0 để biểu thị không chọn nhóm.
        if (model.FieldGroupId == 0) model.FieldGroupId = null;

        model.FieldGroupName = _fieldGroups.FirstOrDefault(x => x.Id == model.FieldGroupId)?.Name ?? string.Empty;
    }

    private static FieldModel Clone(FieldModel x) => new()
    {
        Id = x.Id,
        FieldGroupId = x.FieldGroupId,
        FieldGroupName = x.FieldGroupName,
        Code = x.Code,
        Name = x.Name,
        Unit = x.Unit,
        Description = x.Description,
        DataType = x.DataType,
        DecimalPlaces = x.DecimalPlaces,
        FieldScope = x.FieldScope,
        ScadaTagKey = x.ScadaTagKey,
        IsActive = x.IsActive
    };

    private List<FieldModel> BuildSeedData()
    {
        var byGroupCode = _fieldGroups.ToDictionary(g => g.Code);

        var id = 1;
        var items = new List<FieldModel>
        {
            new() { Id = id++, FieldGroupId = byGroupCode["WATER_RAW"].Id,      Code = "RAW_FLOW",          Name = "Lưu lượng nước thô",            Unit = "m³/h", DataType = FieldDataType.Number, DecimalPlaces = 2, FieldScope = FieldScope.InShift, ScadaTagKey = "RAW_WATER_FLOW",       IsActive = true },
            new() { Id = id++, FieldGroupId = byGroupCode["WATER_RAW"].Id,      Code = "RAW_PRESSURE",      Name = "Áp lực nước thô",               Unit = "bar",  DataType = FieldDataType.Number, DecimalPlaces = 2, FieldScope = FieldScope.InShift, ScadaTagKey = "RAW_WATER_PRESSURE",   IsActive = true },
            new() { Id = id++, FieldGroupId = byGroupCode["WATER_TREATED"].Id,  Code = "CLEAN_FLOW",        Name = "Lưu lượng nước sạch",           Unit = "m³/h", DataType = FieldDataType.Number, DecimalPlaces = 2, FieldScope = FieldScope.InShift, ScadaTagKey = "CLEAN_WATER_FLOW",     IsActive = true },
            new() { Id = id++, FieldGroupId = byGroupCode["WATER_TREATED"].Id,  Code = "CLEAN_PRESSURE",    Name = "Áp lực nước sạch",              Unit = "bar",  DataType = FieldDataType.Number, DecimalPlaces = 2, FieldScope = FieldScope.InShift, ScadaTagKey = "CLEAN_WATER_PRESSURE", IsActive = true },
            new() { Id = id++, FieldGroupId = byGroupCode["QUALITY"].Id,        Code = "RAW_TURBIDITY",     Name = "Độ đục nước thô",               Unit = "NTU",  DataType = FieldDataType.Number, DecimalPlaces = 2, FieldScope = FieldScope.InShift, ScadaTagKey = "RAW_WATER_TURBIDITY",  IsActive = true },
            new() { Id = id++, FieldGroupId = byGroupCode["QUALITY"].Id,        Code = "SETTLED_TURBIDITY", Name = "Độ đục sau lắng",               Unit = "NTU",  DataType = FieldDataType.Number, DecimalPlaces = 2, FieldScope = FieldScope.InShift, ScadaTagKey = "SETTLED_WATER_TURBIDITY", IsActive = true },
            new() { Id = id++, FieldGroupId = byGroupCode["QUALITY"].Id,        Code = "CLEAN_CHLORINE",    Name = "Clo dư nước sạch",              Unit = "mg/L", DataType = FieldDataType.Number, DecimalPlaces = 2, FieldScope = FieldScope.InShift, ScadaTagKey = "CLEAN_WATER_CHLORINE", IsActive = true },
            new() { Id = id++, FieldGroupId = byGroupCode["QUALITY"].Id,        Code = "CLEAN_PH",          Name = "pH nước sạch",                  Unit = "pH",   DataType = FieldDataType.Number, DecimalPlaces = 2, FieldScope = FieldScope.InShift, ScadaTagKey = "CLEAN_WATER_PH",       IsActive = true },
            new() { Id = id++, FieldGroupId = byGroupCode["CHEMICAL"].Id,       Code = "PAC_DOSAGE",        Name = "Liều lượng PAC",                Unit = "g/m³", DataType = FieldDataType.Number, DecimalPlaces = 2, FieldScope = FieldScope.InShift, ScadaTagKey = null,                    IsActive = true },
            new() { Id = id++, FieldGroupId = byGroupCode["CHEMICAL"].Id,       Code = "CHLORINE_DOSAGE",   Name = "Liều lượng Clo",                Unit = "kg/h", DataType = FieldDataType.Number, DecimalPlaces = 2, FieldScope = FieldScope.InShift, ScadaTagKey = null,                    IsActive = true },
            new() { Id = id++, FieldGroupId = byGroupCode["ELECTRIC"].Id,       Code = "POWER",             Name = "Công suất điện",                Unit = "kW",   DataType = FieldDataType.Number, DecimalPlaces = 2, FieldScope = FieldScope.InShift, ScadaTagKey = "POWER_CONSUMPTION",    IsActive = true },
            new() { Id = id++, FieldGroupId = byGroupCode["WATER_TREATED"].Id,  Code = "RESERVOIR_LEVEL",   Name = "Mực nước bể chứa",              Unit = "m",    DataType = FieldDataType.Number, DecimalPlaces = 2, FieldScope = FieldScope.InShift, ScadaTagKey = "RESERVOIR_LEVEL",      IsActive = true },
            new() { Id = id++, FieldGroupId = byGroupCode["PUMP"].Id,           Code = "PUMP_RUNTIME",     Name = "Giờ chạy máy bơm",              Unit = "giờ",  DataType = FieldDataType.Text, DecimalPlaces = 1, FieldScope = FieldScope.EndShift, ScadaTagKey = null,                    IsActive = true },
            new() { Id = id++, FieldGroupId = byGroupCode["ELECTRIC"].Id,       Code = "POWER_TOTAL",      Name = "Điện năng tiêu thụ trong ca",   Unit = "kWh",  DataType = FieldDataType.Number, DecimalPlaces = 2, FieldScope = FieldScope.EndShift, ScadaTagKey = null,                    IsActive = true },
            new() { Id = id++, FieldGroupId = byGroupCode["CHEMICAL"].Id,       Code = "CHEMICAL_USED",    Name = "Lượng hóa chất sử dụng",       Unit = "kg",   DataType = FieldDataType.Number, DecimalPlaces = 2, FieldScope = FieldScope.EndShift, ScadaTagKey = null,                    IsActive = true },
            new() { Id = id++, FieldGroupId = byGroupCode["HANDOVER"].Id,       Code = "OPERATION_NOTE",   Name = "Ghi chú vận hành",              Unit = null,   DataType = FieldDataType.Text,    DecimalPlaces = 0, FieldScope = FieldScope.EndShift, ScadaTagKey = null,                    IsActive = true },
            new() { Id = id++, FieldGroupId = byGroupCode["HANDOVER"].Id,       Code = "PENDING_WORK",     Name = "Công việc tồn đọng",            Unit = null,   DataType = FieldDataType.Text,    DecimalPlaces = 0, FieldScope = FieldScope.EndShift, ScadaTagKey = null,                    IsActive = true },
            // Mở rộng catalog chỉ số — bổ sung cho các nhóm còn thiếu + nhóm Bể lọc (chưa có field nào).
            new() { Id = id++, FieldGroupId = byGroupCode["WATER_RAW"].Id,      Code = "RAW_TEMP",          Name = "Nhiệt độ nước thô",             Unit = "°C",    DataType = FieldDataType.Number, DecimalPlaces = 1, FieldScope = FieldScope.InShift, ScadaTagKey = "RAW_WATER_TEMP",          IsActive = true },
            new() { Id = id++, FieldGroupId = byGroupCode["WATER_RAW"].Id,      Code = "RAW_PH",            Name = "pH nước thô",                   Unit = "pH",    DataType = FieldDataType.Number, DecimalPlaces = 2, FieldScope = FieldScope.InShift, ScadaTagKey = "RAW_WATER_PH",            IsActive = true },
            new() { Id = id++, FieldGroupId = byGroupCode["WATER_TREATED"].Id,  Code = "CLEAN_TEMP",        Name = "Nhiệt độ nước sạch",            Unit = "°C",    DataType = FieldDataType.Number, DecimalPlaces = 1, FieldScope = FieldScope.InShift, ScadaTagKey = "CLEAN_WATER_TEMP",        IsActive = true },
            new() { Id = id++, FieldGroupId = byGroupCode["QUALITY"].Id,        Code = "COLOR",             Name = "Màu sắc nước sạch",             Unit = "Pt-Co", DataType = FieldDataType.Number, DecimalPlaces = 1, FieldScope = FieldScope.InShift, ScadaTagKey = "CLEAN_WATER_COLOR",       IsActive = true },
            new() { Id = id++, FieldGroupId = byGroupCode["QUALITY"].Id,        Code = "CONDUCTIVITY",      Name = "Độ dẫn điện nước sạch",         Unit = "µS/cm", DataType = FieldDataType.Number, DecimalPlaces = 0, FieldScope = FieldScope.InShift, ScadaTagKey = "CLEAN_WATER_CONDUCTIVITY", IsActive = true },
            new() { Id = id++, FieldGroupId = byGroupCode["CHEMICAL"].Id,       Code = "LIME_DOSAGE",       Name = "Liều lượng vôi",                Unit = "kg/h",  DataType = FieldDataType.Number, DecimalPlaces = 2, FieldScope = FieldScope.InShift, ScadaTagKey = null,                     IsActive = true },
            new() { Id = id++, FieldGroupId = byGroupCode["ELECTRIC"].Id,       Code = "VOLTAGE",           Name = "Điện áp",                       Unit = "V",     DataType = FieldDataType.Number, DecimalPlaces = 1, FieldScope = FieldScope.InShift, ScadaTagKey = "VOLTAGE",                 IsActive = true },
            new() { Id = id++, FieldGroupId = byGroupCode["ELECTRIC"].Id,       Code = "CURRENT",           Name = "Dòng điện",                     Unit = "A",     DataType = FieldDataType.Number, DecimalPlaces = 1, FieldScope = FieldScope.InShift, ScadaTagKey = "CURRENT",                 IsActive = true },
            new() { Id = id++, FieldGroupId = byGroupCode["ELECTRIC"].Id,       Code = "POWER_FACTOR",      Name = "Hệ số công suất",               Unit = "cosφ",  DataType = FieldDataType.Number, DecimalPlaces = 2, FieldScope = FieldScope.InShift, ScadaTagKey = "POWER_FACTOR",            IsActive = true },
            new() { Id = id++, FieldGroupId = byGroupCode["PUMP"].Id,           Code = "PUMP_STATUS",       Name = "Trạng thái bơm chính",          Unit = null,    DataType = FieldDataType.Text,    DecimalPlaces = 0, FieldScope = FieldScope.InShift, ScadaTagKey = "PUMP_STATUS",             IsActive = true },
            new() { Id = id++, FieldGroupId = byGroupCode["PUMP"].Id,           Code = "SLUDGE_PUMP_1",     Name = "Máy bơm 1",           Unit = null,    DataType = FieldDataType.Boolean, DecimalPlaces = 0, FieldScope = FieldScope.InShift, ScadaTagKey = null,                      IsActive = true },
            new() { Id = id++, FieldGroupId = byGroupCode["PUMP"].Id,           Code = "SLUDGE_PUMP_2",     Name = "Máy bơm 2",           Unit = null,    DataType = FieldDataType.Boolean, DecimalPlaces = 0, FieldScope = FieldScope.InShift, ScadaTagKey = null,                      IsActive = true },
            new() { Id = id++, FieldGroupId = byGroupCode["FILTER"].Id,         Code = "FILTER_DIFF_PRESSURE", Name = "Áp lực vi sai bể lọc",        Unit = "bar",   DataType = FieldDataType.Number, DecimalPlaces = 2, FieldScope = FieldScope.InShift, ScadaTagKey = "FILTER_DIFF_PRESSURE",   IsActive = true },
            new() { Id = id++, FieldGroupId = byGroupCode["FILTER"].Id,         Code = "FILTER_RUN_TIME",   Name = "Thời gian chạy bể lọc trong ca", Unit = "giờ",   DataType = FieldDataType.Number, DecimalPlaces = 1, FieldScope = FieldScope.EndShift, ScadaTagKey = null,                     IsActive = true },
            new() { Id = id++, FieldGroupId = byGroupCode["FILTER"].Id,         Code = "FILTER_BACKWASH",   Name = "Số lần rửa ngược trong ca",      Unit = "lần",   DataType = FieldDataType.Number, DecimalPlaces = 0, FieldScope = FieldScope.EndShift, ScadaTagKey = null,                     IsActive = true },
        };

        foreach (var item in items)
        {
            item.FieldGroupName = _fieldGroups.First(g => g.Id == item.FieldGroupId).Name;
        }

        return items;
    }
}
