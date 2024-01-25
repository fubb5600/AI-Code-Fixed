using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using webapi.Enums;

namespace webapi.Models;

public class SignIn
{
    [Key]
    public int Id { get; set; } // Primary Key

    [Display(Name = "登錄時間")]
    [Column(TypeName = "datetime")]
    public DateTime SignInDate { get; set; }


    #region 關聯表      
    public int UserInfoId { get; set; }

    [ForeignKey("UserInfoId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual UserInfo? UserInfo { get; set; }

    public SignInStatusTypeEnum SignInStatusTypeId { get; set; }

    [ForeignKey("SignInStatusTypeId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual SignInStatusType? SignInStatusType { get; set; }
    #endregion
}
