using webapi.Models;

namespace webapi.ViewModels;

public class ExtendedPropsViewModel
{
    public string startTime { get; set; } = string.Empty;

    public string endTime { get; set; } = string.Empty;

    public string content { get; set; } = string.Empty;

    public string location { get; set; } = string.Empty;

    public string color { get; set; } = string.Empty;

    public List<EventCalendarWithPeople> user { get; set; } = new List<EventCalendarWithPeople>();
}
