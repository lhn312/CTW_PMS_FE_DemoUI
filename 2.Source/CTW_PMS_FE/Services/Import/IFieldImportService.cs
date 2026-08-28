using CTW_PMS_FE.Models.Field;

namespace CTW_PMS_FE.Services.Import;

public interface IFieldImportService
{
    // Đọc Excel, validate từng dòng — KHÔNG lưu. Trả preview cho UI.
    Task<FieldImportResult> ParseAsync(Stream stream, CancellationToken ct = default);

    // Lưu các dòng hợp lệ vào store (hiện tại là mock). Chỉ chạy khi preview không lỗi.
    Task<FieldImportResult> ImportAsync(FieldImportResult preview, CancellationToken ct = default);

    // Sinh file Excel mẫu để user tải về.
    byte[] BuildTemplate();
}