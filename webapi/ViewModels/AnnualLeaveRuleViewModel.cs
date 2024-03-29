namespace webapi.ViewModels;

public class AnnualLeaveRuleViewModel
{
    public int Id { get; set; }
    public int AnnualLeaveYears { get; set; }
    public int? AnnualLeaveDays { get; set; }
    public int? AnnualLeaveHours { get; set; }
    public float? UsedHours { get; set; } // 已休時數
    public float? RemainingHours { get; set; } // 剩餘時數
    public int UserInfoId { get; set; }
    public string UserName { get; set; } = string.Empty;
}
