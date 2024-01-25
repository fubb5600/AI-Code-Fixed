using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using webapi.Enums;

namespace webapi.Models;

public class TakeLeaveSetting
{
    [Key]
    public int Id { get; set; } // Primary Key

    [Display(Name = "年度")]
    public int Year { get; set; }

    [Display(Name = "假數運算符號")]
    [MaxLength(10, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(10)")]
    public string? CalculateSign { get; set; } = string.Empty;

    [Display(Name = "設定假數")]
    public float? TakeLeaveHourSet { get; set; }   

    [Display(Name = "可休日期(起)")]
    [Column(TypeName = "datetime")]
    public DateTime RestDateS { get; set; }

    [Display(Name = "可休日期(迄)")]
    [Column(TypeName = "datetime")]
    public DateTime RestDateE { get; set; }

    [Display(Name = "備註")]
    [MaxLength(30, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(30)")]
    public string? Memo { get; set; } = string.Empty;

    [Display(Name = "編輯日期")]
    [Column(TypeName = "datetime")]
    public DateTime EditDate { get; set; }


    #region 關聯表       
    public int UserInfoId { get; set; }

    [ForeignKey("UserInfoId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual UserInfo? UserInfo { get; set; }

    public AnnualLeaveRuleEnum? AnnualLeaveRuleId { get; set; }

    [ForeignKey("AnnualLeaveRuleId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual AnnualLeaveRule? AnnualLeaveRule { get; set; } // 勞基法特休規則(可休天數/時數)

    public int? LeaveSetterId { get; set; }

    [ForeignKey("LeaveSetterId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual UserInfo? LeaveSetter { get; set; } // 設定人

    public int? TakeLeaveDaysRuleId { get; set; }

    [ForeignKey("TakeLeaveDaysRuleId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual TakeLeaveDaysRule? TakeLeaveDaysRule { get; set; } // 假別
    #endregion
}

