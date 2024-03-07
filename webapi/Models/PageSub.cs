using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace webapi.Models;

public class PageSub
{
    [Key]
    public int Id { get; set; } // Primary Key

    [Display(Name = "次頁面名稱")]
    [MaxLength(20, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(20)")]
    public string PageSubName { get; set; } = string.Empty;


    #region 關聯表
    public int PageID { get; set; }

    [ForeignKey("PageID")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual Page? Page { get; set; }
    #endregion
}
