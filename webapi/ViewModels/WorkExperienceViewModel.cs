namespace webapi.ViewModels;

public class WorkExperienceViewModel
{
    public int Id { get; set; }
    public string ServiceUnit { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;
    public DateTime? StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public string ReasonForLeaving { get; set; } = string.Empty;
}
