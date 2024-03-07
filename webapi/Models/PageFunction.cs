using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace webapi.Models;

public class PageFunction
{
    [Key]
    public int Id { get; set; } // Primary Key

    [Display(Name = "頁面功能細化")]
    [MaxLength(20, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(20)")]
    public string FunctionName { get; set; } = string.Empty;


    #region 關聯表
    public int PageSubID { get; set; }

    [ForeignKey("PageSubID")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual PageSub? PageSub { get; set; }
    #endregion
}
