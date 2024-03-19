using webapi.DTOs;

namespace webapi.ViewModels;

public class PersonalInfoViewModel
{
    public int Id { get; set; }
    public string Gender { get; set; } = string.Empty;
    public string BloodType { get; set; } = string.Empty;
    public DateTime Birth { get; set; }
    public string MaritalStatus { get; set; } = string.Empty;
    public string IDNo { get; set; } = string.Empty;
    public string MobilePhone { get; set; } = string.Empty;
    public string ResidenceAddr { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string EmergencyContact { get; set; } = string.Empty;
    public string Relationships { get; set; } = string.Empty;
    public string HomePhone { get; set; } = string.Empty;
    public string CellPhone { get; set; } = string.Empty;
    public string CollegeGraduated { get; set; } = string.Empty;
    public string Department { get; set; } = string.Empty;
    public string Degree { get; set; } = string.Empty;
    public string GraduationOrNot { get; set; } = string.Empty;
    public DateTime? EnrollmentDate { get; set; }
    public DateTime? WithdrawalDate { get; set; }
    public string Memo { get; set; } = string.Empty;
    public int UserInfoId { get; set; }
}

