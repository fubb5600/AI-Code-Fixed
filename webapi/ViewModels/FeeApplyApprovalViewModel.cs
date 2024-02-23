namespace webapi.ViewModels;

public class FeeApplyApprovalViewModel
{
    public int Id { get; set; } 
    public string FeeApplyName { get; set; } = string.Empty;
    public int Total { get; set; }
    public bool? ApprovalStatus { get; set; }
    public DateTime? ApprovalDate { get; set; }
    public string ApprovalContent { get; set; } = string.Empty;
    public bool? PaymentStatus { get; set; }
    public DateTime? PaymentDate { get; set; }
    public int? ProjectManagementId { get; set; }
    public List<int> InvoiceId { get; set; } = new List<int>();
}
