using ClosedXML.Excel;
using CTW_PMS_FE.Enums;
using CTW_PMS_FE.Helper;
using CTW_PMS_FE.Models.Field;
using CTW_PMS_FE.Models.FieldGroup;
using CTW_PMS_FE.Models.ScadaTag;
using CTW_PMS_FE.Services.Import;
using CTW_PMS_FE.Services.Interfaces;

namespace CTW_PMS_FE.Services.Mock;

// Đọc Excel + validate + mapping + ghi vào IFieldService.
// UI chỉ gọi service này; sau này thay = FieldImportApiService (gọi API) mà UI giữ nguyên.
public class FieldImportMockService : IFieldImportService
{
    private const long MaxImportFileSize = 10L * 1024 * 1024;
    private static readonly string[] AllowedExtensions = [".xlsx", ".xls"];

    private readonly IFieldService _fieldService;
    private readonly IFieldGroupService _fieldGroupService;
    private readonly IScadaTagService _scadaTagService;
    private readonly ILogger<FieldImportMockService> _logger;

    public FieldImportMockService(
        IFieldService fieldService,
        IFieldGroupService fieldGroupService,
        IScadaTagService scadaTagService,
        ILogger<FieldImportMockService> logger)
    {
        _fieldService = fieldService;
        _fieldGroupService = fieldGroupService;
        _scadaTagService = scadaTagService;
        _logger = logger;
    }

    // ---------- Template ----------
    public byte[] BuildTemplate()
    {
        using var wb = new XLWorkbook();
        var ws = wb.Worksheets.Add("Fields");

        var headers = new[]
        {
            "Mã chỉ số", "Tên chỉ số", "Nhóm chỉ số", "Đơn vị",
            "Kiểu dữ liệu", "Số chữ số thập phân", "Phạm vi",
            "SCADA TagKey", "Mô tả", "Trạng thái"
        };
        for (var i = 0; i < headers.Length; i++)
        {
            var cell = ws.Cell(1, i + 1);
            cell.Value = headers[i];
            cell.Style.Font.Bold = true;
            cell.Style.Fill.BackgroundColor = XLColor.LightGray;
            cell.Style.Border.BottomBorder = XLBorderStyleValues.Thin;
        }

        ws.Cell(2, 1).Value = "FLOW_001";
        ws.Cell(2, 2).Value = "Lưu lượng nước thô";
        ws.Cell(2, 3).Value = "WATER_RAW";
        ws.Cell(2, 4).Value = "m³/h";
        ws.Cell(2, 5).Value = "Số";
        ws.Cell(2, 6).Value = 2;
        ws.Cell(2, 7).Value = "Trong ca";
        ws.Cell(2, 8).Value = "RAW_WATER_FLOW";
        ws.Cell(2, 9).Value = "Đo lưu lượng đầu vào";
        ws.Cell(2, 10).Value = "Đang sử dụng";

        ws.SheetView.FreezeRows(1);
        for (var i = 1; i <= headers.Length; i++) ws.Column(i).AdjustToContents();
        ws.Column(2).Width = Math.Max(ws.Column(2).Width, 28);
        ws.Column(9).Width = Math.Max(ws.Column(9).Width, 30);

        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }

    // ---------- Parse ----------
    public async Task<FieldImportResult> ParseAsync(Stream stream, CancellationToken ct = default)
    {
        var result = new FieldImportResult();

        // Snapshot lookup data
        var groups = await _fieldGroupService.GetFieldGroupsAsync(isActive: true, cancellationToken: ct);
        var scadaTags = await _scadaTagService.GetScadaTagsAsync(isActive: true, cancellationToken: ct);
        var existing = await _fieldService.GetFieldsAsync(cancellationToken: ct);
        var existingCodes = new HashSet<string>(
            existing.Select(f => f.Code.Trim().ToUpperInvariant()),
            StringComparer.OrdinalIgnoreCase);

        var byGroupCode = groups.ToDictionary(
            g => ExcelImportHelper.NormalizeHeader(g.Code),
            g => g,
            StringComparer.OrdinalIgnoreCase);
        var byGroupName = groups.ToDictionary(
            g => ExcelImportHelper.NormalizeHeader(g.Name),
            g => g,
            StringComparer.OrdinalIgnoreCase);
        var byTagKey = scadaTags.ToDictionary(
            t => t.TagKey.Trim(),
            t => t,
            StringComparer.OrdinalIgnoreCase);

        using var wb = new XLWorkbook(stream);
        var ws = wb.Worksheets.FirstOrDefault();
        if (ws is null)
        {
            result.FileError = "File Excel không có sheet nào.";
            return result;
        }

        var firstRow = ws.FirstRowUsed();
        var lastRow = ws.LastRowUsed();
        if (firstRow is null || lastRow is null)
        {
            result.FileError = "File Excel không có dữ liệu.";
            return result;
        }

        // Header map
        var headerMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
        var headerRow = firstRow.RowNumber();
        for (var c = 1; c <= lastRow.LastCellUsed()?.Address.ColumnNumber; c++)
        {
            var text = ws.Cell(headerRow, c).GetString();
            var key = ExcelImportHelper.NormalizeHeader(text);
            if (!string.IsNullOrEmpty(key) && !headerMap.ContainsKey(key))
                headerMap[key] = c;
        }

        // Resolve cột
        var colCode        = ExcelImportHelper.GetHeaderColumn(headerMap, "MACHISO", "MACHISOSO", "CODE");
        var colName        = ExcelImportHelper.GetHeaderColumn(headerMap, "TENCHISO", "TEN", "NAME");
        var colGroup       = ExcelImportHelper.GetHeaderColumn(headerMap, "NHOMCHISO", "NHOM", "FIELDGROUP", "FIELDGROUPNAME");
        var colUnit        = ExcelImportHelper.GetHeaderColumn(headerMap, "DONVI", "UNIT");
        var colDataType    = ExcelImportHelper.GetHeaderColumn(headerMap, "KIEUDULIEU", "DATATYPE");
        var colDecimal     = ExcelImportHelper.GetHeaderColumn(headerMap, "SOCHUSOTHAPPHAN", "DECIMALPLACES", "DECIMAL");
        var colScope       = ExcelImportHelper.GetHeaderColumn(headerMap, "PHAMVI", "LOAI", "SCOPE");
        var colScada       = ExcelImportHelper.GetHeaderColumn(headerMap, "SCADATAGKEY", "TAGKEY", "SCADATAG");
        var colDescription = ExcelImportHelper.GetHeaderColumn(headerMap, "MOTA", "DESCRIPTION", "NOTE");
        var colStatus      = ExcelImportHelper.GetHeaderColumn(headerMap, "TRANGTHAI", "STATUS", "ISACTIVE");

        var missing = new List<string>();
        if (colCode is null)     missing.Add("Mã chỉ số");
        if (colName is null)     missing.Add("Tên chỉ số");
        if (colDataType is null) missing.Add("Kiểu dữ liệu");
        if (colScope is null)    missing.Add("Phạm vi");
        if (colStatus is null)   missing.Add("Trạng thái");

        if (missing.Count > 0)
        {
            result.FileError = "Thiếu cột bắt buộc: " + string.Join(", ", missing) + ".";
            return result;
        }

        var seenInFile = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var firstDataRow = headerRow + 1;
        var lastDataRow = lastRow.RowNumber();

        for (var r = firstDataRow; r <= lastDataRow; r++)
        {
            ct.ThrowIfCancellationRequested();

            var row = new FieldImportRow { RowNumber = r };
            row.Code        = ReadCell(ws, r, colCode)?.Trim();
            row.Name        = ReadCell(ws, r, colName)?.Trim();
            row.FieldGroupCodeOrName = ReadCell(ws, r, colGroup)?.Trim();
            row.Unit        = ReadCell(ws, r, colUnit)?.Trim();
            row.DataTypeRaw = ReadCell(ws, r, colDataType)?.Trim();
            row.FieldScopeRaw = ReadCell(ws, r, colScope)?.Trim();
            row.ScadaTagKey = ReadCell(ws, r, colScada)?.Trim();
            row.Description = ReadCell(ws, r, colDescription)?.Trim();

            var decimalText = ReadCell(ws, r, colDecimal)?.Trim();
            if (!string.IsNullOrEmpty(decimalText))
            {
                if (int.TryParse(decimalText, out var d)) row.DecimalPlaces = d;
                else row.Errors.Add("Số chữ số thập phân phải là số nguyên.");
            }

            var statusText = ReadCell(ws, r, colStatus)?.Trim();
            if (string.IsNullOrEmpty(statusText))
            {
                row.IsActiveRaw = true;
            }
            else if (!TryParseStatus(statusText, out var active))
            {
                row.Errors.Add($"Trạng thái '{statusText}' không hợp lệ (chỉ nhận 'Đang sử dụng' / 'Ngừng sử dụng' / Active / Inactive / true / false).");
            }
            else
            {
                row.IsActiveRaw = active;
            }

            // Bỏ dòng hoàn toàn rỗng
            if (string.IsNullOrEmpty(row.Code)
                && string.IsNullOrEmpty(row.Name)
                && string.IsNullOrEmpty(row.FieldGroupCodeOrName)
                && string.IsNullOrEmpty(row.DataTypeRaw)
                && string.IsNullOrEmpty(row.FieldScopeRaw)
                && string.IsNullOrEmpty(row.ScadaTagKey)
                && string.IsNullOrEmpty(row.Unit)
                && string.IsNullOrEmpty(row.Description)
                && string.IsNullOrEmpty(decimalText)
                && string.IsNullOrEmpty(statusText))
            {
                continue;
            }

            // Required
            if (string.IsNullOrWhiteSpace(row.Code))
                row.Errors.Add("Mã chỉ số không được để trống.");
            if (string.IsNullOrWhiteSpace(row.Name))
                row.Errors.Add("Tên chỉ số không được để trống.");

            // Code trùng (seed hoặc trong file)
            if (!string.IsNullOrWhiteSpace(row.Code))
            {
                var normalized = row.Code.Trim().ToUpperInvariant();
                if (existingCodes.Contains(normalized))
                    row.Errors.Add($"Mã chỉ số '{row.Code}' đã tồn tại trong hệ thống.");
                else if (!seenInFile.Add(normalized))
                    row.Errors.Add($"Mã chỉ số '{row.Code}' bị trùng trong file import.");
            }

            // Resolve FieldGroup
            if (!string.IsNullOrWhiteSpace(row.FieldGroupCodeOrName))
            {
                var key = ExcelImportHelper.NormalizeHeader(row.FieldGroupCodeOrName);
                FieldGroupModel? group = null;
                if (!byGroupCode.TryGetValue(key, out group) && !byGroupName.TryGetValue(key, out group))
                    row.Errors.Add($"Nhóm chỉ số '{row.FieldGroupCodeOrName}' không tồn tại.");
                else
                    row.ResolvedFieldGroupId = group!.Id;
            }

            // Resolve DataType
            if (string.IsNullOrWhiteSpace(row.DataTypeRaw))
                row.Errors.Add("Kiểu dữ liệu không được để trống.");
            else if (!TryParseDataType(row.DataTypeRaw, out var dataType))
                row.Errors.Add($"Kiểu dữ liệu '{row.DataTypeRaw}' không hợp lệ.");
            else
                row.ResolvedDataType = dataType;

            // Decimal range
            if (row.DecimalPlaces.HasValue && (row.DecimalPlaces < 0 || row.DecimalPlaces > 10))
                row.Errors.Add("Số chữ số thập phân phải nằm trong khoảng 0–10.");

            // Resolve FieldScope
            if (string.IsNullOrWhiteSpace(row.FieldScopeRaw))
                row.Errors.Add("Phạm vi không được để trống.");
            else if (!TryParseScope(row.FieldScopeRaw, out var scope))
                row.Errors.Add($"Phạm vi '{row.FieldScopeRaw}' không hợp lệ (chỉ nhận 'Trong ca' hoặc 'Cuối ca').");
            else
                row.ResolvedFieldScope = scope;

            // Resolve ScadaTag
            if (!string.IsNullOrWhiteSpace(row.ScadaTagKey))
            {
                if (byTagKey.TryGetValue(row.ScadaTagKey, out var tag))
                    row.ResolvedScadaTagId = tag.Id;
                else
                    row.Errors.Add($"SCADA TagKey '{row.ScadaTagKey}' không tồn tại trong hệ thống.");
            }

            result.Rows.Add(row);
        }

        if (result.Rows.Count == 0 && string.IsNullOrEmpty(result.FileError))
            result.FileError = "File Excel không có dòng dữ liệu nào.";

        return result;
    }

    // ---------- Import ----------
    public async Task<FieldImportResult> ImportAsync(FieldImportResult preview, CancellationToken ct = default)
    {
        if (preview is null) throw new ArgumentNullException(nameof(preview));
        if (preview.HasErrors) return preview;     // UI không gọi khi có lỗi, nhưng giữ an toàn

        foreach (var row in preview.Rows.Where(r => r.IsValid))
        {
            ct.ThrowIfCancellationRequested();
            var model = new FieldModel
            {
                FieldGroupId = row.ResolvedFieldGroupId,
                Code = row.Code!.Trim(),
                Name = row.Name!.Trim(),
                Unit = row.Unit,
                Description = row.Description,
                DataType = row.ResolvedDataType!.Value,
                DecimalPlaces = row.DecimalPlaces ?? 0,
                FieldScope = row.ResolvedFieldScope!.Value,
                ScadaTagKey = row.ScadaTagKey,
                IsActive = row.IsActiveRaw ?? true
            };

            try
            {
                var (ok, msg) = await _fieldService.CreateAsync(model, ct);
                if (!ok) row.Errors.Add(msg);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Import row {Row}", row.RowNumber);
                row.Errors.Add("Lỗi khi lưu: " + ex.Message);
            }
        }

        return preview;
    }

    // ---------- Helpers ----------
    private static string? ReadCell(IXLWorksheet ws, int row, int? col)
    {
        if (col is null) return null;
        var cell = ws.Cell(row, col.Value);
        return cell.IsEmpty() ? null : cell.GetString().Trim();
    }

    private static bool TryParseStatus(string raw, out bool isActive)
    {
        var key = ExcelImportHelper.NormalizeHeader(raw);
        isActive = key switch
        {
            "DANGSUDUNG" or "ACTIVE" or "TRUE" or "1" => true,
            "NGUNGSUDUNG" or "INACTIVE" or "FALSE" or "0" => false,
            _ => false
        };
        return key is "DANGSUDUNG" or "NGUNGSUDUNG"
            or "ACTIVE" or "INACTIVE"
            or "TRUE" or "FALSE"
            or "1" or "0";
    }

    private static bool TryParseDataType(string raw, out FieldDataType dataType)
    {
        var key = ExcelImportHelper.NormalizeHeader(raw);
        switch (key)
        {
            case "SO":
            case "NUMBER":
                dataType = FieldDataType.Number; return true;
            case "VANBAN":
            case "TEXT":
                dataType = FieldDataType.Text; return true;
            case "COKHONG":
            case "BOOLEAN":
                dataType = FieldDataType.Boolean; return true;
            case "NGAY":
            case "DATE":
                dataType = FieldDataType.Date; return true;
            case "NGAYGIO":
            case "DATETIME":
                dataType = FieldDataType.DateTime; return true;
            case "GIO":
            case "TIME":
                dataType = FieldDataType.Time; return true;
        }
        dataType = default;
        return false;
    }

    private static bool TryParseScope(string raw, out FieldScope scope)
    {
        var key = ExcelImportHelper.NormalizeHeader(raw);
        switch (key)
        {
            case "TRONGCA":
            case "INSHIFT":
                scope = FieldScope.InShift; return true;
            case "CUOICA":
            case "ENGSHIFT":
                scope = FieldScope.EndShift; return true;
        }
        scope = default;
        return false;
    }
}
