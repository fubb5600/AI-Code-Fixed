using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace webapi.Models;

public class SkillRecord
{
    [Key]
    public int Id { get; set; } // Primary Key

    [Display(Name = "個人專長")]
    [MaxLength(20, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(20)")]
    public string TechnicalSkill { get; set; } = string.Empty;



    #region 關聯表      
    public int PersonalInfoId { get; set; }

    [ForeignKey("PersonalInfoId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual PersonalInfo? PersonalInfo { get; set; }
    #endregion
}
