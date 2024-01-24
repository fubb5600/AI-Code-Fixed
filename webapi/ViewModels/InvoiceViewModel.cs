namespace webapi.ViewModels;

public class InvoiceViewModel
{
    public int Id { get; set; } 
    public string ExpenseItem { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public int Count { get; set; }
    public int Price { get; set; }
    public string InvoiceNumber { get; set; } = string.Empty;
    public DateTime? InvoiceDate { get; set; }
    public string Memo { get; set; } = string.Empty;
    public DateTime CreateDate { get; set; } = DateTime.Now;
    public int UserInfoId { get; set; }
    public int RequestTypeId { get; set; }
    public int RequestApprovalId { get; set; }
    public string ExpenseName { get; set; } = string.Empty;
}
