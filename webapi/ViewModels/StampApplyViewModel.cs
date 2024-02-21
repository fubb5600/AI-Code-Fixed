namespace webapi.ViewModels;

public class StampApplyViewModel
{
    public int Id { get; set; }
    public DateTime StampDate { get; set; }
    public string Description { get; set; } = string.Empty;
    public string IssueNumber { get; set; } = string.Empty;
    public string DocumentCategoryOther { get; set; } = string.Empty;
    public int StampTypeId { get; set; }
    public int DocumentTypeId { get; set; }
    public int CooperationUnitId { get; set; }
}
