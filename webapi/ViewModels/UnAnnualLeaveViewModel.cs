namespace webapi.ViewModels;

public class UnAnnualLeaveViewModel
{
    public int Id { get; set; }
    public DateTime SettlementDateS { get; set; }
    public DateTime SettlementDateE { get; set; }
    public float AnnualLeaveHours { get; set; }
    public float UsedHours { get; set; }
    public float UnUsedHours { get; set; }
    public bool? ApprovalStatus { get; set; }
    public string ApprovalContent { get; set; } = string.Empty;
    public int UserInfoId { get; set; }

}
