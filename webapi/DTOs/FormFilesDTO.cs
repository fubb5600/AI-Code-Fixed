namespace webapi.DTOs;

public class FormFilesDTO
{
    public IFormFileCollection files { get; set; }
    public string filePath { get; set; } = string.Empty;
}
