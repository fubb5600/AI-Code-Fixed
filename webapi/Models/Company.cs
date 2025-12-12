using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace webapi.Models
{
    public class Company
    {
        [Key]
        public int Id { get; set; } // Primary Key
        [Display(Name = "分公司名稱")]
        [MaxLength(10, ErrorMessage = "[{0}]不可超過{1}字元")]
        [Column(TypeName = "nvarchar(10)")]
        public string CompanyName { get; set; } = string.Empty;
        [Display(Name = "上班時間開始")]
        [Column(TypeName = "TimeSpan")]
        public TimeSpan WorkHourStart { get; set; }
        [Display(Name = "上班時間結束")]
        [Column(TypeName = "TimeSpan")]
        public TimeSpan WorkHourEnd { get; set; }
        [Display(Name = "午休時間開始")]
        [Column(TypeName = "TimeSpan")]
        public TimeSpan LunchBreakStart { get; set; } 
        [Display(Name = "午休時間結束")]
        [Column(TypeName = "TimeSpan")]
        public TimeSpan LunchBreakEnd { get; set; } 
    }
}
