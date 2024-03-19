using System.Collections.Generic;

namespace webapi.ViewModels;

public class PersonalInfoBackgroundViewModel
{
    public int PersonalInfoId { get; set; }
    public List<WorkExperienceViewModel> WorkExperience { get; set; } = new List<WorkExperienceViewModel>();
    public List<FamilyBackgroundViewModel> FamilyBackground { get; set; } = new List<FamilyBackgroundViewModel>();
    public List<AchievementExperienceViewModel> AchievementExperience { get; set; } = new List<AchievementExperienceViewModel>();
    public List<SkillRecordViewModel> SkillRecord { get; set; } = new List<SkillRecordViewModel>();
    public List<CertificateViewModel> Certificate { get; set; } = new List<CertificateViewModel>();
}
