using webapi.Enums;

namespace webapi.ViewModels;

public class LoginTodayModel
{
    public int Id { get; set; }
    public string EnglishName { get; set; } =string.Empty;
    public DateTime? OnBoardDate { get; set; }
    public DateTime? SignInDate { get; set; }
    public int? SignInStatusTypeId { get; set; }
}
