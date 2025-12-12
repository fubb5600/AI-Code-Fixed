using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using webapi.Enums;

namespace webapi.Models;

public class FeeApply
{
    [Key]
    public int Id { get; set; } // Primary Key

    [Display(Name = "品名")]
    [MaxLength(30, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(30)")]
    public string ProductName { get; set; } = string.Empty;

    [Display(Name = "類型")]
    [MaxLength(4, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(4)")]
    public string Type { get; set; } = string.Empty;

    [Display(Name = "單位")]
    [MaxLength(2, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(2)")]
    public string Unit { get; set; } = string.Empty;

    [Display(Name = "數量(公里)")]
    public int Count { get; set; }

    [Display(Name = "金額")]
    public int Price { get; set; } 

    [Display(Name = "收據號碼")]
    [MaxLength(30, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(30)")]
    public string ReceiptNumber { get; set; } = string.Empty;

    [Display(Name = "發票號碼")]
    [MaxLength(30, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(30)")]
    public string InvoiceNumber { get; set; } = string.Empty;

    [Display(Name = "發票日期")]
    [Column(TypeName = "datetime")]
    public DateTime? InvoiceDate { get; set; }    

    [Display(Name = "備註說明")]
    [MaxLength(50, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(50)")]
    public string Memo { get; set; } = string.Empty;

    [Display(Name = "專案名稱")]
    [MaxLength(50, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(50)")]
    public string ProjectName { get; set; } = string.Empty;

    [Display(Name = "建立日期")]
    [Column(TypeName = "datetime")]
    public DateTime CreateDate { get; set; } = DateTime.Now;


    #region 關聯表
    public int UserInfoId { get; set; }

    [ForeignKey("UserInfoId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual UserInfo? UserInfo { get; set; }

    public PaymentTypeEnum PaymentTypeId { get; set; }

    [ForeignKey("PaymentTypeId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual PaymentType? PaymentType { get; set; }

    public int? FeeApplyApprovalId { get; set; }

    [ForeignKey("FeeApplyApprovalId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual FeeApplyApproval? FeeApplyApproval { get; set; }
    #endregion
}
