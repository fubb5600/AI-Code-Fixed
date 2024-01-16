using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace webapi.Models;

public class AnnouncePublish
{
    [Key]
    public int Id { get; set; } // Primary Key

    [Display(Name = "發布日期")]
    [Column(TypeName = "datetime")]
    public DateTime AnnounceDate { get; set; } = DateTime.Now;

    [Display(Name = "截止日期")]
    [Column(TypeName = "datetime")]
    public DateTime? ExpirDate { get; set; }

    [Display(Name = "主旨")]
    [MaxLength(50, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(50)")]
    public string Subject { get; set; } = string.Empty;

    [Display(Name = "內容")]
    [MaxLength(200, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(200)")]
    public string PublishContent { get; set; } = string.Empty;


    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual ICollection<AnnouncePublishFile>? AnnouncePublishFile { get; set; }
}
