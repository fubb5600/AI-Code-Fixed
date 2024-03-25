using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace webapi.Models;

public class AnnualLeave
{
    [Key]
    public int Id { get; set; } // Primary Key

    [Display(Name = "特休年度")]
    public int AnnualLeaveYears { get; set; }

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

    [Display(Name = "特休已使用時數")]
    public float UsedHours { get; set; }

    [Display(Name = "特休未使用時數")]
    public float UnUsedHours { get; set; }

    [Display(Name = "結算狀態")]
    public bool? SettlementStatus { get; set; }

    [Display(Name = "結算日期")]
    [Column(TypeName = "datetime")]
    public DateTime? SettlementDate { get; set; }

    [Display(Name = "結算內容")]
    [MaxLength(50, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(50)")]
    public string SettlementContent { get; set; } = string.Empty;


    #region 關聯表       
    public int UserInfoId { get; set; }

    [ForeignKey("UserInfoId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual UserInfo? UserInfo { get; set; }

    public int? ApprovalPersonId { get; set; }

    [ForeignKey("ApprovalPersonId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] //結算人員
    public virtual UserInfo? ApprovalPerson { get; set; }
    #endregion
}
