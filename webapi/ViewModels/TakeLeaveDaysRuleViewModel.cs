namespace webapi.ViewModels;

public class TakeLeaveDaysRuleViewModel
{
    public int Id { get; set; } 
    public int Days { get; set; }
    public int Hours { get; set; }
    public string? Description { get; set; } = string.Empty;
    public string? SalaryStandard { get; set; } = string.Empty;
    public string? AdvanceLeave { get; set; } = string.Empty;
    public string? Memo { get; set; } = string.Empty;  
    public int TakeLeaveTypeId { get; set; }
}
