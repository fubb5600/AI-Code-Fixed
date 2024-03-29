using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using webapi.Enums;

namespace webapi.Models;

public class AnnualLeave
{
    [Key]
    public int Id { get; set; } // Primary Key

    [Display(Name = "結算日期(起)")]
    [Column(TypeName = "datetime")]
    public DateTime SettlementDateS { get; set; }

    [Display(Name = "結算日期(迄)")]
    [Column(TypeName = "datetime")]
    public DateTime SettlementDateE { get; set; }

    [Display(Name = "特休天數")]
    public int AnnualLeaveDays { get; set; }

    [Display(Name = "特休時數")]
    public int AnnualLeaveHours { get; set; }

    [Display(Name = "備註")]
    [MaxLength(60, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(60)")]
    public string Memo { get; set; } = string.Empty;

    [Display(Name = "使用狀態")]
    public bool Status { get; set; }

    [Display(Name = "建立日期")]
    [Column(TypeName = "datetime")]
    public DateTime CreateDate { get; set; } = DateTime.Now;



    #region 關聯表       
    public int UserInfoId { get; set; }

    [ForeignKey("UserInfoId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual UserInfo? UserInfo { get; set; }

    public AnnualLeaveRuleEnum? AnnualLeaveRuleId { get; set; }

    [ForeignKey("AnnualLeaveRuleId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] 
    public virtual AnnualLeaveRule? AnnualLeaveRule { get; set; }
    #endregion
}
