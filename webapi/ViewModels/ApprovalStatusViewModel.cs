namespace webapi.ViewModels;

public class ApprovalStatusViewModel
{
    public int Id { get; set; }
    public bool ApprovalStatus { get; set; }    
    public DateTime ApprovalDate { get; set; }
    public string ApprovalContent { get; set; } = string.Empty;
    public bool? PaymentStatus { get; set; }
}

