namespace webapi.ViewModels;

public class AuthViewModel
{
    public int UserInfoId { get; set; }
    public int GroupId { get; set; }
    public List<int> AuthList { get; set; } = new List<int>();
}
