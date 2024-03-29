using System.Globalization;

namespace webapi.ViewModels;

public class EventViewModel
{
    public int id { get; set; }
    public string title { get; set; } = string.Empty; 
    public DateTime start { get; set; }
    public string startStr => start.ToString("yyyy-MM-ddTHH:mm:ss");
    public DateTime end { get; set; }
    public string endStr => end.ToString("yyyy-MM-ddTHH:mm:ss");
    public bool allDay { get; set; }
    public string backgroundColor { get; set; } = string.Empty;
    public  ExtendedPropsViewModel? extendedProps { get; set; }
   
}
