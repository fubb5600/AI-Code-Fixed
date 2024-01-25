using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace webapi.Models
{
    public class SickLeaveFile
    {
        [Key]
        public int Id { get; set; } // Primary Key

        [Display(Name = "檔案名稱")]
        [MaxLength(50, ErrorMessage = "[{0}]不可超過{1}字元")]
        [Column(TypeName = "nvarchar(50)")]
        public string FileName { get; set; } = string.Empty;

        [Display(Name = "上傳日期")]
        [Column(TypeName = "datetime")]
        public DateTime? UploadDate { get; set; }

        [Display(Name = "檔案路徑")]
        [MaxLength(128, ErrorMessage = "[{0}]不可超過{1}字元")]
        [Column(TypeName = "varchar(128)")]
        public string? Path { get; set; }


        #region 關聯表
        public int TakeLeaveId { get; set; }

        [ForeignKey("TakeLeaveId")]
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public virtual TakeLeave? TakeLeave { get; set; }
        #endregion
    }
}
