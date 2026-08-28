using CTW_PMS_FE.Enums;

namespace CTW_PMS_FE.Models.Jartest;

public class JartestAttachmentModel
{
    public int Id { get; set; }
    public int JartestId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FileType { get; set; } = string.Empty;
    public long FileSize { get; set; }
    public string? PreviewUrl { get; set; }
    public JartestAttachmentType AttachmentType { get; set; } = JartestAttachmentType.Document;
}