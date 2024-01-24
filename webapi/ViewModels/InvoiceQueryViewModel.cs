namespace webapi.ViewModels;

public class InvoiceQueryViewModel
{
    public DateTime? DateS { get; set; }
    public DateTime? DateE { get; set; }
    public int? UserInfoId { get; set; }
    public string? KeyWords { get; set; } = string.Empty;
}
