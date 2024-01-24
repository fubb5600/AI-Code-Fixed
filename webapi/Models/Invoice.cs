using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using webapi.Enums;

namespace webapi.Models;

public class Invoice
{
    [Key]
    public int Id { get; set; } // Primary Key

    [Display(Name = "費用項目")]
    [MaxLength(30, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(30)")]
    public string ExpenseItem { get; set; } = string.Empty;

    [Display(Name = "單位")]
    [MaxLength(2, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(2)")]
    public string Unit { get; set; } = string.Empty;

    [Display(Name = "數量")]
    public int Count { get; set; }

    [Display(Name = "金額")]
    public int Price { get; set; } 

    [Display(Name = "發票號碼")]
    [MaxLength(30, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(30)")]
    public string InvoiceNumber { get; set; } = string.Empty;

    [Display(Name = "發票日期")]
    [Column(TypeName = "datetime")]
    public DateTime? InvoiceDate { get; set; }

    [Display(Name = "備註說明")]
    [MaxLength(30, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(30)")]
    public string Memo { get; set; } = string.Empty;

    [Display(Name = "建立日期")]
    [Column(TypeName = "datetime")]
    public DateTime CreateDate { get; set; } = DateTime.Now;


    #region 關聯表
    public int UserInfoId { get; set; }

    [ForeignKey("UserInfoId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual UserInfo? UserInfo { get; set; }

    public RequestTypeEnum RequestTypeId { get; set; }

    [ForeignKey("RequestTypeId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual RequestType? RequestType { get; set; }

    public int RequestApprovalId { get; set; }

    [ForeignKey("RequestApprovalId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual RequestApproval? RequestApproval { get; set; }
    #endregion
}
