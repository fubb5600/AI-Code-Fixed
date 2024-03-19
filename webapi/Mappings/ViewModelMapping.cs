using AutoMapper;
using System.Globalization;
using webapi.DTOs;
using webapi.Models;
using webapi.ViewModels;

namespace webapi.Mappings
{
    public class ViewModelMapping : Profile
    {
        public ViewModelMapping()
        {
            CreateMap<UserInfoViewModel, UserInfo>();
            CreateMap<TakeLeaveViewModel, TakeLeave>();
            CreateMap<FieldWorkViewModel, FieldWork>();
            CreateMap<TakeLeaveSettingViewModel, TakeLeaveSetting>();
            CreateMap<TakeLeaveDaysRuleViewModel, TakeLeaveDaysRule>();
            CreateMap<TakeLeaveDaysRule, TakeLeaveDaysRuleViewModel>();
            CreateMap<FieldLocationViewModel, FieldLocation>();
            CreateMap<AnnouncePublishViewModel, AnnouncePublish>();
            CreateMap<UploadFilesDTO, AnnouncePublishFile>()
                .ForMember(dest => dest.Path, opt => opt.MapFrom(src => src.FilePath));
            CreateMap<EventCalendarViewModel, EventCalendar>()
                .ForMember(dest => dest.StartDate, opt => opt.MapFrom(src => !string.IsNullOrEmpty(src.StartTime) ?
                DateTime.ParseExact($"{src.StartDate:yyyy-MM-dd} {src.StartTime}", "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture) : DateTime.Parse(src.StartDate)))
                .ForMember(dest => dest.EndDate, opt => opt.MapFrom(src => !string.IsNullOrEmpty(src.EndTime) ?
                    DateTime.ParseExact($"{src.EndDate:yyyy-MM-dd} {src.EndTime}", "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture) : DateTime.Parse(src.EndDate)))
                .ForMember(dest => dest.Color, opt => opt.MapFrom(src => !string.IsNullOrEmpty(src.StartTime) ? string.Empty : src.Color));
            CreateMap<StampApplyViewModel, StampApply>();
            CreateMap<FeeApplyViewModel, FeeApply>();
            CreateMap<FeeApplyApprovalViewModel, FeeApplyApproval>();
            CreateMap<FieldWork, FieldWorkStatisticsViewModel>();
            CreateMap<UploadFilesDTO, StampApplyFile>()
                .ForMember(dest => dest.Path, opt => opt.MapFrom(src => src.FilePath));
            CreateMap<ProjectManagementViewModel, ProjectManagement>();
            CreateMap<StampTypeViewModel, StampType>();
            CreateMap<DocumentTypeViewModel, DocumentType>();
            CreateMap<CompanyBenefitsViewModel, CompanyBenefits>();
            CreateMap<PersonalInfoViewModel, PersonalInfo>();
            CreateMap<WorkExperienceViewModel, WorkExperience>();
            CreateMap<FamilyBackgroundViewModel, FamilyBackground>();
            CreateMap<AchievementExperienceViewModel, AchievementExperience>();
            CreateMap<SkillRecordViewModel, SkillRecord>();
            CreateMap<CertificateViewModel, Certificate>();
        }
    }
}
