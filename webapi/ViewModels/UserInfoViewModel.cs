namespace webapi.ViewModels;

public class UserInfoViewModel
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string EnglishName { get; set; } = string.Empty;
    public string? IDNo { get; set; } = string.Empty;
    public string? Tel { get; set; } = string.Empty;
    public string Account { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string Permissions { get; set; } = string.Empty;
    public DateTime OnBoardDate { get; set; }               
    public bool? Status { get; set; }
}
