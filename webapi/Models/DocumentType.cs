using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace webapi.Models;

public class DocumentType
{
    [Key]
    public int Id { get; set; } // Primary Key

    [Display(Name = "用印文書類別")]
    [MaxLength(20, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(20)")]
    public string TypeName { get; set; } = string.Empty;

    [Display(Name = "說明")]
    [MaxLength(50, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(50)")]
    public string Memo { get; set; } = string.Empty;



    #region 關聯表
    public int UserInfoId { get; set; }

    [ForeignKey("UserInfoId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual UserInfo? UserInfo { get; set; }
    #endregion
}
