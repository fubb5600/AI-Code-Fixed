using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace webapi.Models;

public class CompanyBenefits
{
    [Key]
    public int Id { get; set; } // Primary Key

    [Display(Name = "收支類型")]
    [MaxLength(10, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(10)")]
    public string Type { get; set; } = string.Empty;

    [Display(Name = "收支日期")]
    [Column(TypeName = "datetime")]
    public DateTime IEDate { get; set; }

    [Display(Name = "收據(發票)號碼")]
    [MaxLength(30, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(30)")]
    public string ReceiptNumber { get; set; } = string.Empty;

    [Display(Name = "類型")]
    [MaxLength(10, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(10)")]
    public string ProductType { get; set; } = string.Empty;

    [Display(Name = "品名")]
    [MaxLength(30, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(30)")]
    public string ProductName { get; set; } = string.Empty;

    [Display(Name = "金額")]
    public int Price { get; set; }

    [Display(Name = "備註說明")]
    [MaxLength(50, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(50)")]
    public string Memo { get; set; } = string.Empty;

    [Display(Name = "建立日期")]
    [Column(TypeName = "datetime")]
    public DateTime CreateDate { get; set; } = DateTime.Now;


    #region 關聯表
    public int UserInfoId { get; set; }

    [ForeignKey("UserInfoId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual UserInfo? UserInfo { get; set; }
    #endregion
}
