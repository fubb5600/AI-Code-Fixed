using AutoMapper;
using Azure.Core;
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
            CreateMap<TakeLeaveViewModel, TakeLeave>()
                .ForMember(dest => dest.TakeLeaveDateS, opt => opt.MapFrom(src => DateTime.ParseExact(string.Format("{0:yyyy-MM-dd} {1:D2}:{2:D2}", src.TakeLeaveDateS, src.TSimeS, src.TSimeE), "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)))
                .ForMember(dest => dest.TakeLeaveDateE, opt => opt.MapFrom(src => DateTime.ParseExact(string.Format("{0:yyyy-MM-dd} {1:D2}:{2:D2}", src.TakeLeaveDateE, src.TEimeS, src.TEimeE), "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture)));
            CreateMap<FieldWorkViewModel, FieldWork>();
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
            CreateMap<AuthorityViewModel, Authority>();
            CreateMap<Settlement,SettlementViewModel>();
            CreateMap<SettlementViewModel, Settlement>();
            CreateMap<AnnualLeaveDaysViewModel, AnnualLeave>();
        }
    }
}
