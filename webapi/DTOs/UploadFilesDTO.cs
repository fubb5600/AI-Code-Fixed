namespace webapi.DTOs;

public class UploadFilesDTO
{
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public string? FileType { get; set; } = string.Empty;
    public DateTime UploadDate { get; set; }
}
