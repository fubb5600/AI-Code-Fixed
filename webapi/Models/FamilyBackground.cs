using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace webapi.Models;

public class FamilyBackground
{
    [Key]
    public int Id { get; set; } // Primary Key

    [Display(Name = "家庭狀況-稱謂")]
    [MaxLength(6, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(6)")]
    public string RelativeTitle { get; set; } = string.Empty;

    [Display(Name = "家庭狀況-姓名")]
    [MaxLength(10, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(10)")]
    public string Name { get; set; } = string.Empty;

    [Display(Name = "家庭狀況-職業")]
    [MaxLength(16, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(16)")]
    public string Job { get; set; } = string.Empty;



    #region 關聯表      
    public int PersonalInfoId { get; set; }

    [ForeignKey("PersonalInfoId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual PersonalInfo? PersonalInfo { get; set; }
    #endregion
}
