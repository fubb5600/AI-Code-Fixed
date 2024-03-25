using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using webapi.Enums;

namespace webapi.Models;

public class TakeLeave
{
    [Key]
    public int Id { get; set; } // Primary Key

    [Display(Name = "請假時間(起)")]
    [Column(TypeName = "datetime")]
    public DateTime TakeLeaveDateS { get; set; }

    [Display(Name = "請假時間(迄)")]
    [Column(TypeName = "datetime")]
    public DateTime TakeLeaveDateE { get; set; }

    [Display(Name = "合計時數(小時)")]
    public float TotalHours { get; set; }  

    [Display(Name = "備註")]
    [MaxLength(50, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(50)")]
    public string? Memo { get; set; } = string.Empty;

    [Display(Name = "審核狀態")]
    public bool? ApprovalStatus { get; set; }

    [Display(Name = "審核日期")]
    [Column(TypeName = "datetime")]
    public DateTime? ApprovalDate { get; set; }

    [Display(Name = "審核內容")]
    [MaxLength(50, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(50)")]
    public string ApprovalContent { get; set; } = string.Empty;

    [Display(Name = "建立日期")]
    [Column(TypeName = "datetime")]
    public DateTime CreateDate { get; set; } = DateTime.Now;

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
    public string? Path { get; set; } = string.Empty;


    #region 關聯表       
    public int UserInfoId { get; set; }

    [ForeignKey("UserInfoId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual UserInfo? UserInfo { get; set; }

    public TakeLeaveTypeEnum TakeLeaveTypeId { get; set; }

    [ForeignKey("TakeLeaveTypeId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual TakeLeaveType? TakeLeaveType { get; set; }

    public int? ApprovalPersonId { get; set; }

    [ForeignKey("ApprovalPersonId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] //審核人員
    public virtual UserInfo? ApprovalPerson { get; set; }
    #endregion
}
