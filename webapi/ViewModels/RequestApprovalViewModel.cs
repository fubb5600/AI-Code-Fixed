namespace webapi.ViewModels;

public class RequestApprovalViewModel
{
    public int Id { get; set; } 
    public string ExpenseName { get; set; } = string.Empty;
    public int Total { get; set; }
    public bool Status { get; set; }
    public DateTime SignDate { get; set; }
    public DateTime CreateDate { get; set; } = DateTime.Now;
    public int UserInfoId { get; set; }
    public int SignUserId { get; set; }
    public List<int> InvoiceId { get; set; } = new List<int>();
}
