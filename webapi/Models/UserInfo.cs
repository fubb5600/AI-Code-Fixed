using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace webapi.Models
{
    public class UserInfo
    {
        [Key]
        public int Id { get; set; } // Primary Key

        [Display(Name = "中文姓名")]
        [MaxLength(10, ErrorMessage = "[{0}]不可超過{1}字元")]
        [Column(TypeName = "nvarchar(10)")]
        public string UserName { get; set; } = string.Empty;

        [Display(Name = "英文名稱")]
        [MaxLength(20, ErrorMessage = "[{0}]不可超過{1}字元")]
        [Column(TypeName = "nvarchar(20)")]
        public string EnglishName { get; set; } = string.Empty;

        [Display(Name = "身分證字號")]
        [MaxLength(10, ErrorMessage = "[{0}]不可超過{1}字元")]
        [Column(TypeName = "nvarchar(10)")]
        public string? IDNo { get; set; } = string.Empty;

        [Display(Name = "聯絡電話")]
        [MaxLength(10, ErrorMessage = "[{0}]不可超過{1}字元")]

        [Column(TypeName = "nvarchar(10)")]
        public string? Tel { get; set; } = string.Empty;

        [Display(Name = "帳號(Email)")]
        [MaxLength(50, ErrorMessage = "[{0}]不可超過{1}字元")]
        [Column(TypeName = "nvarchar(50)")]
        public string Account { get; set; } = string.Empty;

        [Display(Name = "密碼")]
        [MaxLength(20, ErrorMessage = "[{0}]不可超過{1}字元")]
        [Column(TypeName = "nvarchar(20)")]
        public string Password { get; set; } = string.Empty;      

        [Display(Name = "到職日")]
        [Column(TypeName = "datetime")]
        public DateTime OnBoardDate { get; set; }

        [Display(Name = "狀態")]
        public bool? Status { get; set; }

        [Display(Name = "權限")]
        [MaxLength(8, ErrorMessage = "[{0}]不可超過{1}字元")]
        [Column(TypeName = "nvarchar(8)")]
        public string Permissions { get; set; } = string.Empty;

        [Display(Name = "編輯日期")]
        [Column(TypeName = "datetime")]
        public DateTime? EditDate { get; set; } = DateTime.Now;


        #region 關聯表      
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public virtual ICollection<SignIn>? SignIn { get; set; }
        #endregion
    }
}
