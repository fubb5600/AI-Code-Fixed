using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;


namespace webapi.Models;

public class Authority
{
    [Key]
    public int Id { get; set; } // Primary Key


    #region 關聯表
    public int GroupId { get; set; }

    [ForeignKey("GroupId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual Group? Group { get; set; }

    public int PageFunctionID { get; set; }

    [ForeignKey("PageFunctionID")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual PageFunction? PageFunction { get; set; }
    #endregion

}
