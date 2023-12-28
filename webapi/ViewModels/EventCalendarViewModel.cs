namespace webapi.ViewModels;

public class EventCalendarViewModel
{
    public int Id { get; set; } 
    public string EventName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public string StartDate { get; set; } = string.Empty;
    public string StartTime { get; set; } = string.Empty;
    public string EndDate { get; set; } = string.Empty;
    public string EndTime { get; set; } = string.Empty;
    public bool AllDay { get; set; }
    public string Color { get; set; } = string.Empty;
    public List<int> UserInfoId { get; set; }  = new List<int>();
}
