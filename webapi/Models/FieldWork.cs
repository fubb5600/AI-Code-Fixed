using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace webapi.Models;

public class FieldWork
{
    [Key]
    public int Id { get; set; } // Primary Key

    [Display(Name = "外勤日期(起)")]
    [Column(TypeName = "datetime")]
    public DateTime FieldWorkDateS { get; set; }

    [Display(Name = "外勤日期(迄)")]
    [Column(TypeName = "datetime")]
    public DateTime FieldWorkDateE { get; set; }

    [Display(Name = "勤務說明")]
    [MaxLength(50, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(50)")]
    public string? Memo { get; set; } = string.Empty;

    [Display(Name = "編輯日期")]
    [Column(TypeName = "datetime")]
    public DateTime EditDate { get; set; } = DateTime.Now;


    #region 關聯表       
    public int UserInfoId { get; set; }

    [ForeignKey("UserInfoId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual UserInfo? UserInfo { get; set; }

    public int? CooperationUnitId { get; set; }

    [ForeignKey("CooperationUnitId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual CooperationUnit? CooperationUnit { get; set; }
    #endregion
}
