namespace webapi.ViewModels;

public class FieldWorkQueryViewModel
{
    public DateTime? DateS { get; set; }
    public DateTime? DateE { get; set; }
    public int? UserInfoId { get; set; }
    public string? TimePeriod { get; set; } = string.Empty;
    public int? CooperationUnitId { get; set; }
    public string? KeyWords { get; set; } = string.Empty;
}
