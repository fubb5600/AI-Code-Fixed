namespace webapi.ViewModels;

public class AchievementExperienceViewModel
{
    public int Id { get; set; }
    public string ServiceObject { get; set; } = string.Empty;
    public string ProjectName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public DateTime? ProjectDate { get; set; }
}
