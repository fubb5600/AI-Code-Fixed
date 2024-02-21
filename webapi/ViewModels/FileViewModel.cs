using webapi.DTOs;

namespace webapi.ViewModels;

public class FileViewModel
{
    public int Id { get; set; }

    public FormFilesDTO? FormFilesDTO { get; set; }
}
