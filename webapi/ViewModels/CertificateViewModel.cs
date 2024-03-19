using webapi.DTOs;

namespace webapi.ViewModels;

public class CertificateViewModel
{
    public int Id { get; set; } 
    public string CertificateName { get; set; } = string.Empty;
    public string? FileName { get; set; } = string.Empty;
    public string? Path { get; set; } = string.Empty;
    public DateTime? UploadDate { get; set; } 
    public FormFilesDTO? FormFilesDTO { get; set; }
}
