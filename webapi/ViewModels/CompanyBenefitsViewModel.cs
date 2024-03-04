namespace webapi.ViewModels;

public class CompanyBenefitsViewModel
{
    public int Id { get; set; }
    public string Type { get; set; } = string.Empty;
    public DateTime IEDate { get; set; }
    public string ReceiptNumber { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public string ProductType { get; set; } = string.Empty;
    public int Price { get; set; }
    public string Memo { get; set; } = string.Empty;
    public int UserInfoId { get; set; }
}
