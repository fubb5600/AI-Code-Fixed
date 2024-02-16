namespace webapi.ViewModels;

public class FieldWorkStatisticsViewModel
{
    public int UserInfoId { get; set; } 
    public string EnglishName { get; set; } = string.Empty;
    public DateTime OnBoardDate { get; set; }
    public double? FieldTime { get; set; }
    public int? FieldTimes { get; set; }

}
