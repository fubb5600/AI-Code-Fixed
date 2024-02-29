using webapi.DTOs;

namespace webapi.ViewModels;

public class StampTypeViewModel
{
    public int Id { get; set; }
    public string TypeName { get; set; } = string.Empty;
    public string Memo { get; set; } = string.Empty;
}
