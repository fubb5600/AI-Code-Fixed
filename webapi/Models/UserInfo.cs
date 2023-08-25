using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace webapi.Models
{
    public class UserInfo
    {
        [Key]
        public int UserInfoID { get; set; } // Primary Key

        [Display(Name = "使用者")]
        [MaxLength(10, ErrorMessage = "[{0}]不可超過{1}字元")]
        [Column(TypeName = "nvarchar(10)")]
        public string UserName { get; set; } = string.Empty;

        [Display(Name = "身分證字號")]
        [MaxLength(10, ErrorMessage = "[{0}]不可超過{1}字元")]
        [Column(TypeName = "nvarchar(10)")]
        public string IDNo { get; set; } = string.Empty;

        [Display(Name = "信箱")]
        [MaxLength(50, ErrorMessage = "[{0}]不可超過{1}字元")]
        [Column(TypeName = "nvarchar(50)")]
        public string? Email { get; set; } = string.Empty;

        [Display(Name = "電話")]
        [MaxLength(10, ErrorMessage = "[{0}]不可超過{1}字元")]

        [Column(TypeName = "nvarchar(10)")]
        public string? Tel { get; set; } = string.Empty;

        [Display(Name = "帳號")]
        [MaxLength(20, ErrorMessage = "[{0}]不可超過{1}字元")]
        [Column(TypeName = "nvarchar(20)")]
        public string Account { get; set; } = string.Empty;

        [Display(Name = "密碼")]
        [MaxLength(20, ErrorMessage = "[{0}]不可超過{1}字元")]
        [Column(TypeName = "nvarchar(20)")]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "狀態")]
        public bool Status { get; set; }

        [Display(Name = "到職日期")]
        [Column(TypeName = "datetime")]
        public DateTime? OnBoardDate { get; set; }

        [Display(Name = "建立日期")]
        [Column(TypeName = "datetime")]
        public DateTime CreateDate { get; set; }
    }
}
