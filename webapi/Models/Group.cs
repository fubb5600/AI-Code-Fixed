using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace webapi.Models
{
    public class Group
    {
        [Key]
        public int Id { get; set; } // Primary Key

        [Display(Name = "群組名稱")]
        [MaxLength(20, ErrorMessage = "[{0}]不可超過{1}字元")]
        [Column(TypeName = "nvarchar(20)")]
        public string GroupName { get; set; } = string.Empty;


        #region 關聯表
        [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
        public virtual ICollection<Authority>? PermissionSetting { get; set; }
        #endregion
    }
}
