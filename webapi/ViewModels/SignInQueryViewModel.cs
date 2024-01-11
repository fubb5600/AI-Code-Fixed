using System.ComponentModel.DataAnnotations.Schema;

namespace webapi.ViewModels
{
    public class SignInQueryViewModel
    {
        public DateTime? DateS { get; set; }
        public DateTime? DateE { get; set; }
        public int? UserInfoId { get; set; }
        public string? TimePeriod { get; set; } = string.Empty;
        public bool? isLateDay { get; set; }
        public string? KeyWords { get; set; } = string.Empty;
    }
}
