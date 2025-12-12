namespace webapi.ViewModels;

public class UserInfoViewModel
{
    public int Id { get; set; }
    public string UserName { get; set; } = string.Empty;
    public string EnglishName { get; set; } = string.Empty;
    public string Account { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public int GroupId { get; set; } 
    public DateTime OnBoardDate { get; set; }               
    public bool? Status { get; set; }
    public int? CompanyId { get; set; }

}
