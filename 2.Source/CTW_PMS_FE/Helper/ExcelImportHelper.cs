namespace CTW_PMS_FE.Helper;

// Helper dùng chung cho việc đọc header Excel — bóc tách từ DiameterForm.
public static class ExcelImportHelper
{
    // Bỏ dấu, uppercase, bỏ space/underscore/dash để so khớp header linh hoạt.
    public static string NormalizeHeader(string? value)
    {
        if (string.IsNullOrWhiteSpace(value)) return string.Empty;
        return value.UnSign().ToUpperInvariant().Replace(" ", "").Replace("_", "").Replace("-", "");
    }

    // Tra cột theo danh sách alias đã được normalize; trả về số cột (1-based) hoặc null.
    public static int? GetHeaderColumn(IDictionary<string, int> headerMap, params string[] candidates)
    {
        foreach (var c in candidates)
        {
            var key = NormalizeHeader(c);
            if (headerMap.TryGetValue(key, out var col)) return col;
        }
        return null;
    }
}