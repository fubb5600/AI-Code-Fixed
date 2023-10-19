using AutoMapper;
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
        }
    }
}
