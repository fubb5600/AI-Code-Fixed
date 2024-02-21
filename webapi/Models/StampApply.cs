using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using webapi.Enums;
using System.Xml.Linq;

namespace webapi.Models;

public class StampApply
{
    [Key]
    public int Id { get; set; } // Primary Key

    [Display(Name = "用印日期")]
    [Column(TypeName = "datetime")]
    public DateTime? StampDate { get; set; } 

    [Display(Name = "發文字號")]
    [MaxLength(30, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(30)")]
    public string IssueNumber { get; set; } = string.Empty;

    [Display(Name = "用印說明")]
    [MaxLength(100, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(100)")]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "建立日期")]
    [Column(TypeName = "datetime")]
    public DateTime CreateDate { get; set; } = DateTime.Now;

    [Display(Name = "審核狀態")]
    public bool? ApprovalStatus { get; set; }

    [Display(Name = "審核內容")]
    [MaxLength(50, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(50)")]
    public string ApprovalContent { get; set; } = string.Empty;

    [Display(Name = "審核日期")]
    [Column(TypeName = "datetime")]
    public DateTime? ApprovalDate { get; set; }

    [Display(Name = "用印文書類別(其他補充)")]
    [MaxLength(20, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(20)")]
    public string DocumentCategoryOther { get; set; } = string.Empty;


    #region 關聯表
    public int UserInfoId { get; set; }

    [ForeignKey("UserInfoId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual UserInfo? UserInfo { get; set; }

    public StampEnum StampTypeId { get; set; }

    [ForeignKey("StampTypeId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual StampType? StampType { get; set; }

    public int? DocumentTypeId { get; set; }

    [ForeignKey("DocumentTypeId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual DocumentType? DocumentType { get; set; }

    public int CooperationUnitId { get; set; }

    [ForeignKey("CooperationUnitId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual CooperationUnit? CooperationUnit { get; set; }

    public int? ApprovalPersonId { get; set; }

    [ForeignKey("ApprovalPersonId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] //審核人員
    public virtual UserInfo? ApprovalPerson { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual ICollection<StampApplyFile>? StampApplyFile { get; set; }
    #endregion
}

