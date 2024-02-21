using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace webapi.Models;

public class DocumentType
{
    [Key]
    public int Id { get; set; } // Primary Key

    [Display(Name = "用印文書類別")]
    [MaxLength(20, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(20)")]
    public string TypeName { get; set; } = string.Empty;
}
