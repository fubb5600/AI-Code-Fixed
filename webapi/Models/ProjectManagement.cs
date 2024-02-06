using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace webapi.Models;

public class ProjectManagement
{
    [Key]
    public int Id { get; set; } // Primary Key

    [Display(Name = "專案名稱")]
    [MaxLength(50, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(50)")]
    public string ProjectName { get; set; } = string.Empty;

    [Display(Name = "備註")]
    [MaxLength(50, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(50)")]
    public string? Memo { get; set; } = string.Empty;

    [Display(Name = "建立日期")]
    [Column(TypeName = "datetime")]
    public DateTime CreateDate { get; set; } = DateTime.Now;



    #region 關聯表
    public int UserInfoId { get; set; }

    [ForeignKey("UserInfoId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)] // 專案建立人員
    public virtual UserInfo? UserInfo { get; set; }
    #endregion
}
