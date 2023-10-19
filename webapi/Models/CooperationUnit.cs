using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace webapi.Models;

public class CooperationUnit
{
    [Key]
    public int Id { get; set; } // Primary Key

    [Display(Name = "合作夥伴")]
    [MaxLength(20, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(20)")]
    public string UnitName { get; set; } = string.Empty;
}
