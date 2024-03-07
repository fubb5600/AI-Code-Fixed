using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;

namespace webapi.Models;

public class Page
{
    [Key]
    public int Id { get; set; } // Primary Key

    [Display(Name = "主頁面名稱")]
    [MaxLength(20, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(20)")]
    public string PageName { get; set; } = string.Empty;
}
