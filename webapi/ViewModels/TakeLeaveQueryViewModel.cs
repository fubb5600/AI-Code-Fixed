using System.ComponentModel.DataAnnotations.Schema;
using webapi.Enums;

namespace webapi.ViewModels;

public class TakeLeaveQueryViewModel
{
    public DateTime? DateS { get; set; }
    public DateTime? DateE { get; set; }
    public int? UserInfoId { get; set; }
    public string? TimePeriod { get; set; } = string.Empty;
    public int? TakeLeaveTypeId { get; set; }
    public string? KeyWords { get; set; } = string.Empty;

    public string? Memo { get; set; } = string.Empty;
}
