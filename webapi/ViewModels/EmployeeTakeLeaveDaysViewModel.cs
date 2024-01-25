namespace webapi.ViewModels;

public class EmployeeTakeLeaveDaysViewModel
{
    public TakeLeaveSettingViewModel? takeLeaveSetting { get; set; }
    public AnnualLeaveRuleViewModel? annualLeaveRule { get; set; }
    public List<TakeLeaveDaysRuleViewModel>? leaveDaysRule { get; set; }
    public float? TakeLeaveUsedHours { get; set; } // 已休時數
    public float? TakeLeaveRemainingHours { get; set; } // 剩餘時數
    public float? TakeLeaveReviewHours { get; set; } // 審核中時數
}
