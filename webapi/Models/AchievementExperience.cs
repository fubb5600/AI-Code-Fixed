using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace webapi.Models;

public class AchievementExperience
{
    [Key]
    public int Id { get; set; } // Primary Key

    [Display(Name = "實績經驗-服務對象")]
    [MaxLength(20, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(20)")]
    public string ServiceObject { get; set; } = string.Empty;

    [Display(Name = "實績經驗-專案名稱")]
    [MaxLength(20, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(20)")]
    public string ProjectName { get; set; } = string.Empty;

    [Display(Name = "實績經驗-擔任角色")]
    [MaxLength(20, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(20)")]
    public string Role { get; set; } = string.Empty;

    [Display(Name = "日期")]
    [Column(TypeName = "datetime")]
    public DateTime? ProjectDate { get; set; }



    #region 關聯表      
    public int PersonalInfoId { get; set; }

    [ForeignKey("PersonalInfoId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual PersonalInfo? PersonalInfo { get; set; }
    #endregion
}
