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

    [Display(Name = "簽核狀態")]
    public bool SignStatus { get; set; }

    [Display(Name = "備註")]
    [MaxLength(30, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(30)")]
    public string? Memo { get; set; } = string.Empty;

    [Display(Name = "建立日期")]
    [Column(TypeName = "datetime")]
    public DateTime CreateDate { get; set; }




    #region 關聯表       
    public int UserInfoId { get; set; }

    [ForeignKey("UserInfoId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual UserInfo? UserInfo { get; set; }

    public int? TakeLeaveDaysRuleId { get; set; }

    [ForeignKey("TakeLeaveDaysRuleId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual TakeLeaveDaysRule? TakeLeaveDaysRule { get; set; } // 假別

    public int? SignOfUserInfoId { get; set; }

    [ForeignKey("SignOfUserInfoId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] //簽核人員
    public virtual UserInfo? SignOfUserInfo { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual SickLeaveFile? SickLeaveFile { get; set; }
    #endregion
}
