using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;


namespace webapi.Models;

public class FeeApplyApproval
{
    [Key]
    public int Id { get; set; } // Primary Key

    [Display(Name = "費用申請")]
    [MaxLength(50, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(50)")]
    public string FeeApplyName { get; set; } = string.Empty;

    [Display(Name = "金額")]
    public int Total { get; set; }

    [Display(Name = "審核狀態")]
    public bool? ApprovalStatus { get; set; }

    [Display(Name = "審核日期")]
    [Column(TypeName = "datetime")]
    public DateTime? ApprovalDate { get; set; }

    [Display(Name = "審核內容")]
    [MaxLength(50, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(50)")]
    public string ApprovalContent { get; set; } = string.Empty;

    [Display(Name = "撥款狀態")]
    public bool? PaymentStatus { get; set; }

    [Display(Name = "撥款日期")]
    [Column(TypeName = "datetime")]
    public DateTime? PaymentDate { get; set; }

    [Display(Name = "建立日期")]
    [Column(TypeName = "datetime")]
    public DateTime CreateDate { get; set; } = DateTime.Now;


    #region 關聯表
    public int? ApprovalPersonId { get; set; }

    [ForeignKey("ApprovalPersonId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] //審核人員
    public virtual UserInfo? ApprovalPerson { get; set; }

    public int? ProjectManagementId { get; set; }

    [ForeignKey("ProjectManagementId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] //專案Id
    public virtual ProjectManagement? ProjectManagement { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual ICollection<FeeApply>? FeeApply { get; set; }
    #endregion
}
