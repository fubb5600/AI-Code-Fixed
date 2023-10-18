using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using webapi.Enums;

namespace webapi.Models
{
    public class TakeLeaveType
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public TakeLeaveTypeEnum Id { get; set; } // Primary Key

        [Display(Name = "假別")]
        [MaxLength(10, ErrorMessage = "[{0}]不可超過{1}字元")]
        [Column(TypeName = "nvarchar(10)")]
        public string TypeName { get; set; } = string.Empty;
    }
}
