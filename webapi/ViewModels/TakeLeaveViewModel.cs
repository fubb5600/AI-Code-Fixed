using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
using webapi.Enums;
using webapi.Models;

namespace webapi.ViewModels
{
    public class TakeLeaveViewModel
    {
        public int Id { get; set; } 
        public DateTime TakeLeaveDateS { get; set; }
        public string TSimeS { get; set; } = string.Empty;
        public string TSimeE { get; set; } = string.Empty;
        public DateTime TakeLeaveDateE { get; set; }
        public string TEimeS { get; set; } = string.Empty;
        public string TEimeE { get; set; } = string.Empty;
        public string LunchS { get; set; } = string.Empty;
        public string LunchE { get; set; } = string.Empty;
        public string WorkS { get; set; } = string.Empty;
        public string WorkE { get; set; } = string.Empty;
        public string? Memo { get; set; } = string.Empty;
        public int TakeLeaveTypeId { get; set; } 
    }
}
