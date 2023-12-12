using AutoMapper;
using webapi.DTOs;
using webapi.Models;
using webapi.ViewModels;

namespace webapi.Mappings
{
    public class ViewModelMapping: Profile
    {
        public  ViewModelMapping()
        {
            CreateMap<UserInfoViewModel, UserInfo>();
            CreateMap<TakeLeaveViewModel, TakeLeave>();
            CreateMap<FieldWorkViewModel, FieldWork>();
            CreateMap<TakeLeaveSettingViewModel, TakeLeaveSetting>();
            CreateMap<TakeLeaveDaysRuleViewModel, TakeLeaveDaysRule>();
            CreateMap<TakeLeaveDaysRule, TakeLeaveDaysRuleViewModel>();
            CreateMap<CooperationUnitViewModel, CooperationUnit>();
            CreateMap<AnnouncePublishViewModel, AnnouncePublish>();
            CreateMap<UploadFilesDTO, AnnouncePublishFile>()
                .ForMember(dest => dest.Path, opt => opt.MapFrom(src => src.FilePath)); 
        }
    
    }
}
