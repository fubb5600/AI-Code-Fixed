using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace webapi.Models;

public class EventCalendarWithPeople
{
    [Key]
    public int Id { get; set; } // Primary Key



    #region 關聯表
    public int UserInfoId { get; set; }

    [ForeignKey("UserInfoId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual UserInfo? UserInfo { get; set; }

    public int EventCalendarId { get; set; }

    [ForeignKey("EventCalendarId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual EventCalendar? EventCalendar { get; set; }
    #endregion
}
