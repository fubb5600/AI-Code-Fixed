using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using webapi.Enums;

namespace webapi.Models;

public class TakeLeaveDaysRule
{
    [Key]
    public int Id { get; set; } // Primary Key

    [Display(Name = "勞基法規定天數")]
    public int? Days { get; set; }

    [Display(Name = "勞基法規定時數")]
    public int? Hours { get; set; }

    [Display(Name = "說明")]
    [MaxLength(30, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(30)")]
    public string? Description { get; set; } = string.Empty;

    [Display(Name = "給薪標準")]
    [MaxLength(20, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(20)")]
    public string? SalaryStandard { get; set; } = string.Empty;
   
    [Display(Name = "預支假別")]
    [MaxLength(6, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(6)")]
    public string? AdvanceLeave { get; set; } = string.Empty;

    [Display(Name = "編輯日期")]
    [Column(TypeName = "datetime")]
    public DateTime EditDate { get; set; }

    [Display(Name = "備註")]
    [MaxLength(30, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(30)")]
    public string? Memo { get; set; } = string.Empty;



    #region 關聯表      
    public TakeLeaveTypeEnum TakeLeaveTypeId { get; set; }

    [ForeignKey("TakeLeaveTypeId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual TakeLeaveType? TakeLeaveType { get; set; } 
    #endregion
}
