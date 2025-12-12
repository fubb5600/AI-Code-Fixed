using webapi.Models;

namespace webapi.ViewModels;

public class AnnualLeaveViewModel
{
    public string EnglishName { get; set; } = string.Empty;
    public string Seniority { get; set; } = string.Empty;
    public DateTime SettlementDateS { get; set; }
    public DateTime SettlementDateE { get; set; }
    public int AnnualLeaveDays { get; set; }
    public int AnnualLeaveHours { get; set; }
    public float UsedHours { get; set; }  // 已使用
    public float UnUseHours { get; set; } // 未使用
    public string Memo { get; set; } = string.Empty;
    public bool Status { get; set; }
    public int UserInfoId { get; set; }
    public int? AnnualLeaveRuleId { get; set; }
    public int TakeLeaveId { get; set; }

    public List<SettlementViewModel> Settlements { get; set; } = new List<SettlementViewModel>();

}
