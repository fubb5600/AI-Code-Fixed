using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;


namespace webapi.Models;

public class Settlement
{
    [Key]
    public int Id { get; set; } // Primary Key

    [Display(Name = "結算時數")]
    public int SettlementHour { get; set; }

    [Display(Name = "結算後金額")]
    public int SettlementAmount { get; set; }

    [Display(Name = "備註")]
    [MaxLength(60, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(60)")]
    public string Memo { get; set; } = string.Empty;

    [Display(Name = "建立時間")]
    [Column(TypeName = "datetime")]
    public DateTime CreateDate { get; set; } = DateTime.Now;


    #region 關聯表       
    public int UserInfoId { get; set; }

    [ForeignKey("UserInfoId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual UserInfo? UserInfo { get; set; }
    #endregion
}
