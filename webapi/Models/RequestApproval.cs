using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;
using webapi.Enums;

namespace webapi.Models;

public class RequestApproval
{
    [Key]
    public int Id { get; set; } // Primary Key

    [Display(Name = "申請名稱")]
    [MaxLength(50, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(50)")]
    public string ExpenseName { get; set; } = string.Empty;

    [Display(Name = "費用申請總金額")]
    public int Total { get; set; }

    [Display(Name = "簽核狀態")]
    public bool Status { get; set; }

    [Display(Name = "簽核日期")]
    [Column(TypeName = "datetime")]
    public DateTime SignDate { get; set; }

    [Display(Name = "建立日期")]
    [Column(TypeName = "datetime")]
    public DateTime CreateDate { get; set; } = DateTime.Now;


    #region 關聯表
    public int UserInfoId { get; set; }

    [ForeignKey("UserInfoId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual UserInfo? UserInfo { get; set; }

    public int SignUserId { get; set; }

    [ForeignKey("SignUserId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual UserInfo? SignUser { get; set; }
    #endregion
}
