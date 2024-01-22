using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using webapi.Enums;

namespace webapi.Models;

public class StampType
{
    [Key]
    [DatabaseGenerated(DatabaseGeneratedOption.None)]
    public StampEnum Id { get; set; } // Primary Key

    [Display(Name = "用印類別")]
    [MaxLength(10, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(10)")]
    public string TypeName { get; set; } = string.Empty;
}
