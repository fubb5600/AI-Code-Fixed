namespace webapi.ViewModels;

public class SettlementViewModel
{
    public int Id { get; set; }
    public int SettlementAmount { get; set; }
    public int SettlementHour { get; set; }
    public string Memo { get; set; } = string.Empty;
    public int UserInfoId { get; set; }
    public int Price { get; set; }
}
