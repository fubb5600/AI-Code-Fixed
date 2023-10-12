using System.ComponentModel.DataAnnotations.Schema;

namespace webapi.ViewModels
{
    public class SignInQueryViewModel
    {
        public int? UserInfoId { get; set; } 
        public DateTime? SignInDateS { get; set; }
        public DateTime? SignInDateE { get; set; }
        public bool? isLateDay { get; set; }
    }
}
