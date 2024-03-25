namespace webapi.ViewModels;

public class AuthorityViewModel
{
    public int GroupId { get; set; }
    public List<int> AuthList { get; set; }  = new List<int>();
}
