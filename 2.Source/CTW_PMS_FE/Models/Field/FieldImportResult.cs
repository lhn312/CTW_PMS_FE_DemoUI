namespace CTW_PMS_FE.Models.Field;

public class FieldImportResult
{
    public List<FieldImportRow> Rows { get; set; } = new();
    public string? FileError { get; set; }          // lỗi toàn cục (extension/sheet/header thiếu)

    public int SuccessCount => Rows.Count(r => r.IsValid);
    public int ErrorCount => Rows.Count(r => !r.IsValid);
    public bool HasErrors => !string.IsNullOrWhiteSpace(FileError) || Rows.Any(r => !r.IsValid);
}