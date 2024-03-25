namespace webapi.ViewModels;

public class TakeLeaveApprovalViewModel
{
    public int Id { get; set; }
    public bool ApprovalStatus { get; set; }
    public string ApprovalContent { get; set; } = string.Empty;
}
