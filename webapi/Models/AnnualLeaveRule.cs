using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using webapi.Enums;

namespace webapi.Models;

public class AnnualLeaveRule
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public AnnualLeaveRuleEnum Id { get; set; } // Primary Key

    [Display(Name = "英文")]
    [MaxLength(20, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(20)")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "中文")]
    [MaxLength(10, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(10)")]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "特休天數")]
    public int AnnualLeaveDays { get; set; }

    [Display(Name = "特休時數")]
    public int AnnualLeaveHours { get; set; }

    [Display(Name = "以年為單位表示")]
    public int AnnualLeaveYears { get; set; }
}
