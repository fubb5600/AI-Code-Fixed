using webapi.DTOs;

namespace webapi.ViewModels;

public class AnnouncePublishFileViewModel
{
    public int Id { get; set; }

    public FormFilesDTO? FormFilesDTO { get; set; }
}
