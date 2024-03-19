using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace webapi.Models;

public class PersonalInfo
{
    [Key]
    public int Id { get; set; } // Primary Key

    [Display(Name = "性別")]
    [MaxLength(4, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(4)")]
    public string Gender { get; set; } = string.Empty;

    [Display(Name = "血型")]
    [MaxLength(2, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(2)")]
    public string BloodType { get; set; } = string.Empty;

    [Display(Name = "生日")]
    [Column(TypeName = "datetime")]
    public DateTime Birth { get; set; } 

    [Display(Name = "婚姻狀況")]
    [MaxLength(4, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(4)")]
    public string MaritalStatus { get; set; } = string.Empty;

    [Display(Name = "身分證字號")]
    [MaxLength(10, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(10)")]
    public string IDNo { get; set; } = string.Empty;

    [Display(Name = "行動電話")]
    [MaxLength(10, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(10)")]
    public string MobilePhone { get; set; } = string.Empty;

    [Display(Name = "戶籍地址")]
    [MaxLength(50, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(50)")]
    public string ResidenceAddr { get; set; } = string.Empty;

    [Display(Name = "通訊地址")]
    [MaxLength(50, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(50)")]
    public string Address { get; set; } = string.Empty;

    [Display(Name = "緊急聯絡人")]
    [MaxLength(6, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(6)")]
    public string? EmergencyContact { get; set; } = string.Empty;

    [Display(Name = "關係")]
    [MaxLength(10, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(10)")]
    public string Relationships { get; set; } = string.Empty;

    [Display(Name = "緊急聯絡人市內電話")]
    [MaxLength(10, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(10)")]
    public string HomePhone { get; set; } = string.Empty;

    [Display(Name = "緊急聯絡人行動電話")]
    [MaxLength(10, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(10)")]
    public string CellPhone { get; set; } = string.Empty;

    [Display(Name = "畢業學校")]
    [MaxLength(16, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(16)")]
    public string CollegeGraduated { get; set; } = string.Empty;

    [Display(Name = "科系")]
    [MaxLength(12, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(12)")]
    public string Department { get; set; } = string.Empty;

    [Display(Name = "學位")]
    [MaxLength(6, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(6)")]
    public string Degree { get; set; } = string.Empty;

    [Display(Name = "畢或肄")]
    [MaxLength(2, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(2)")]
    public string GraduationOrNot { get; set; } = string.Empty;

    [Display(Name = "入學日期")]
    [Column(TypeName = "datetime")]
    public DateTime? EnrollmentDate { get; set; } 

    [Display(Name = "離校日期")]
    [Column(TypeName = "datetime")]
    public DateTime? WithdrawalDate { get; set; } 

    [Display(Name = "備註")]
    [MaxLength(50, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(50)")]
    public string Memo { get; set; } = string.Empty;

    [Display(Name = "檔案名稱")]
    [MaxLength(50, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "nvarchar(50)")]
    public string FileName { get; set; } = string.Empty;

    [Display(Name = "上傳日期")]
    [Column(TypeName = "datetime")]
    public DateTime? UploadDate { get; set; }

    [Display(Name = "檔案路徑")]
    [MaxLength(128, ErrorMessage = "[{0}]不可超過{1}字元")]
    [Column(TypeName = "varchar(128)")]
    public string? Path { get; set; } = string.Empty;

    [Display(Name = "編輯日期")]
    [Column(TypeName = "datetime")]
    public DateTime EditDate { get; set; } = DateTime.Now;


    #region 關聯表      
    public int UserInfoId { get; set; }

    [ForeignKey("UserInfoId")]
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual UserInfo? UserInfo { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual ICollection<WorkExperience>? WorkExperience { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual ICollection<FamilyBackground>? FamilyBackground { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual ICollection<AchievementExperience>? AchievementExperience { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual ICollection<SkillRecord>? SkillRecord { get; set; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    public virtual ICollection<Certificate>? Certificate { get; set; }
    #endregion
}

