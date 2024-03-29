namespace webapi.ViewModels;

public class AnnualLeaveQueryViewModel
{
    public DateTime? DateS { get; set; }
    public DateTime? DateE { get; set; }
    public int? UserInfoId { get; set; }
    public string? TimePeriod { get; set; } = string.Empty;
    public string? KeyWords { get; set; } = string.Empty;
}
