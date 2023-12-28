using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace webapi.Models;

public class EventCalendar
{
    [Key]
    public int Id { get; set; } // Primary Key

    [Display(Name = "事件")]
    [MaxLength(20, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(20)")]
    public string EventName { get; set; } = string.Empty;

    [Display(Name = "描述")]
    [MaxLength(20, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(20)")]
    public string Description { get; set; } = string.Empty;

    [Display(Name = "地點")]
    [MaxLength(30, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(30)")]
    public string Location { get; set; } = string.Empty;

    [Display(Name = "事件日期(起)")]
    [Column(TypeName = "datetime")]
    public DateTime StartDate { get; set; }

    [Display(Name = "事件日期(迄)")]
    [Column(TypeName = "datetime")]
    public DateTime EndDate { get; set; }

    [Display(Name = "整天")]
    public bool AllDay { get; set; }

    [Display(Name = "顏色")]
    [MaxLength(10, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(10)")]
    public string Color { get; set; } = string.Empty;

    [Display(Name = "建立日期")]
    [Column(TypeName = "datetime")]
    public DateTime CreateDate { get; set; } = DateTime.Now;



    #region 關聯表
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual ICollection<EventCalendarWithPeople>? EventCalendarWithPeople { get; set; }
    #endregion
}
