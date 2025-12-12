using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace webapi.Models
{
    [Table("AddTime")]
    public class AddTime
    {
        [Key]
        [Column("ID")]                // DB 欄位是 ID (bigint)
        public long Id { get; set; }  // ← 改成 long

        [Display(Name = "姓名")]
        [MaxLength(50)]
        [Column(TypeName = "nvarchar(50)")]
        public string Name { get; set; } = string.Empty;

        [Display(Name = "日期時間")]
        [Column(TypeName = "datetime")]
        public DateTime Date { get; set; }
    }
}
