namespace webapi.ViewModels;

public class TakeLeaveSettingViewModel
{
    public int Id { get; set; } 
    public int Year { get; set; }
    public string? CalculateSign { get; set; } = string.Empty;
    public decimal? TakeLeaveHourSet { get; set; }
    public DateTime RestDateS { get; set; }
    public DateTime RestDateE { get; set; }    
    public DateTime EditDate { get; set; }
    public string? Memo { get; set; } = string.Empty;
    public int UserInfoId { get; set; }
    public int? LeaveSetterId { get; set; }
    public int TakeLeaveTypeId { get; set; }
    public int? AnnualLeaveRuleId { get; set; }   
    public int? TakeLeaveDaysRuleId { get; set; }
}
