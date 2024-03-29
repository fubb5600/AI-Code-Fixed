namespace webapi.ViewModels;

public class AnnualLeaveDaysViewModel
{
    public int Id { get; set; }
    public DateTime SettlementDateS { get; set; } 
    public DateTime SettlementDateE { get; set; }
    public int AnnualLeaveDays { get; set; }
    public string Memo { get; set; } = string.Empty;
    public bool Status { get; set; }
    public int UserInfoId { get; set; }
}
