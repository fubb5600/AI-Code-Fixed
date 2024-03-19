using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace webapi.Models;

public class WorkExperience
{
    [Key]
    public int Id { get; set; } // Primary Key

    [Display(Name = "服務單位")]
    [MaxLength(16, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(16)")]
    public string ServiceUnit { get; set; } = string.Empty;

    [Display(Name = "職務")]
    [MaxLength(20, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(20)")]
    public string Position { get; set; } = string.Empty;

    [Display(Name = "任職年月")]
    [Column(TypeName = "datetime")]
    public DateTime? StartDate { get; set; } 

    [Display(Name = "離職年月")]
    [Column(TypeName = "datetime")]
    public DateTime? EndDate { get; set; }

    [Display(Name = "離職原因")]
    [MaxLength(50, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(50)")]
    public string ReasonForLeaving { get; set; } = string.Empty;



    #region 關聯表      
    public int PersonalInfoId { get; set; }

    [ForeignKey("PersonalInfoId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual PersonalInfo? PersonalInfo { get; set; }
    #endregion
}
