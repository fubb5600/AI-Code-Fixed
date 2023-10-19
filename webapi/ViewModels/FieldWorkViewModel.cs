namespace webapi.ViewModels;

public class FieldWorkViewModel
{
    public int Id { get; set; } 
    public DateTime FieldWorkDate { get; set; }
    public string TimeS { get; set; } = string.Empty;
    public string TimeE { get; set; } = string.Empty;
    public string? Memo { get; set; } = string.Empty;
    public int CooperationUnitId { get; set; }
}
