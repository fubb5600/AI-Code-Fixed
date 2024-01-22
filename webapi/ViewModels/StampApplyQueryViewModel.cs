using webapi.Enums;

namespace webapi.ViewModels
{
    public class StampApplyQueryViewModel
    {
        public DateTime? DateS { get; set; }
        public DateTime? DateE { get; set; }
        public int? UserInfoId { get; set; }
        public int? StampTypeId { get; set; }
        public string? KeyWords { get; set; } = string.Empty;
    }
}
