using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace webapi.Models;

public class CooperationUnit
{
    [Key]
    public int Id { get; set; } // Primary Key

    [Display(Name = "合作單位")]
    [MaxLength(30, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(30)")]
    public string UnitName { get; set; } = string.Empty;

    [Display(Name = "狀態")]
    public bool Status { get; set; }
}
