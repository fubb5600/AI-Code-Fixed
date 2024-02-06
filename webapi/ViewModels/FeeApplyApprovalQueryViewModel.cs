namespace webapi.ViewModels;

public class FeeApplyApprovalQueryViewModel
{
    public DateTime? DateS { get; set; }
    public DateTime? DateE { get; set; }
    public bool? ApprovalStatus { get; set; }
    public bool? PaymentStatus { get; set; }
    public int? User { get; set; }
}
