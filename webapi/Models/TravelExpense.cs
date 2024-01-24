using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace webapi.Models;

public class TravelExpense
{
    [Key]
    public int Id { get; set; } // Primary Key

    [Display(Name = "差旅日期")]
    [Column(TypeName = "datetime")]
    public DateTime TravelDate { get; set; }

    [Display(Name = "差旅事由")]
    [MaxLength(50, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(50)")]
    public string TravelReason { get; set; } = string.Empty;

    [Display(Name = "交通")]
    [MaxLength(20, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(20)")]
    public string Traffic { get; set; } = string.Empty;

    [Display(Name = "交通費用")]
    public int TrafficCosts { get; set; }

    [Display(Name = "住宿費用")]
    public int AccommodationCosts { get; set; }

    [Display(Name = "餐飲費用")]
    public int FoodCosts { get; set; }

    [Display(Name = "停車費用")]
    public int ParkCosts { get; set; }

    [Display(Name = "其他費用")]
    public int OtherCosts { get; set; }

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

    public int? CooperationUnitId { get; set; }

    [ForeignKey("CooperationUnitId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual CooperationUnit? CooperationUnit { get; set; }

    public int RequestApprovalId { get; set; }

    [ForeignKey("RequestApprovalId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual RequestApproval? RequestApproval { get; set; }
    #endregion
}
