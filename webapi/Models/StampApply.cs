using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using webapi.Enums;

namespace webapi.Models;

public class StampApply
{
    [Key]
    public int Id { get; set; } // Primary Key

    [Display(Name = "用印說明")]
    [MaxLength(100, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(100)")]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "發文字號")]
    [MaxLength(30, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(30)")]
    public string IssueNumber { get; set; } = string.Empty;

    [Display(Name = "建立日期")]
    [Column(TypeName = "datetime")]
    public DateTime CreateDate { get; set; } = DateTime.Now;



    #region 關聯表
    public int UserInfoId { get; set; }

    [ForeignKey("UserInfoId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual UserInfo? UserInfo { get; set; }

    public StampEnum StampTypeId { get; set; }

    [ForeignKey("StampTypeId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual StampType? StampType { get; set; }

    public int CooperationUnitId { get; set; }

    [ForeignKey("CooperationUnitId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual CooperationUnit? CooperationUnit { get; set; }
    #endregion
}

