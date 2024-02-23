namespace webapi.ViewModels;

public class FeeApplyViewModel
{
    public int Id { get; set; } 
    public string ProductName { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public int Count { get; set; }
    public int Price { get; set; }
    public string ReceiptNumber { get; set; } = string.Empty;
    public string InvoiceNumber { get; set; } = string.Empty;
    public DateTime? InvoiceDate { get; set; }    
    public string Memo { get; set; } = string.Empty;
    public int? UserInfoId { get; set; }
    public int? PaymentTypeId { get; set; }
    public int? FeeApplyApprovalId { get; set; }
}
