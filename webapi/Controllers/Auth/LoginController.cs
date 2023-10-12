using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;
using webapi.Interface.Repository;
using webapi.Models;
using webapi.ViewModels;
using AutoMapper;

namespace webapi.Controllers.auth
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoginController : ControllerBase
    {
        private readonly IUserInfoRepository _userInfoRepository;
        private readonly ISignInRepository _signInRepository;
        private readonly IMapper _mapper;

        public LoginController(IUserInfoRepository userInfoRepository, ISignInRepository signInRepository, IMapper mapper)
        {
            _userInfoRepository = userInfoRepository;
            _signInRepository = signInRepository;
            _mapper = mapper;
        }

        /// <summary>
        /// 登入 API
        /// </summary>
        /// <param name="request">登入請求模型</param>
        /// <returns>登入結果</returns>
        [HttpPost]
        public IActionResult Login([FromBody] LoginViewModel request)
        {
            Expression<Func<UserInfo, bool>> userInfoCondition = item => item.Account == request.Account && item.Password == request.Password;

            var userInfo = _userInfoRepository.GetByCondition(userInfoCondition).FirstOrDefault();

            if (userInfo != null)
            {
                Expression<Func<SignIn, bool>> condition = item => item.SignInDate.Date == DateTime.Now.Date && item.UserInfoId == userInfo.Id;

                var signIn = _signInRepository.GetByCondition(condition).Count();
                if (signIn == 0)
                {
                    SignIn sign = new();
                    sign.SignInDate = DateTime.Now;
                    sign.UserInfoId = userInfo.Id;
                    sign.SignInStatusTypeId = Enums.SignInStatusTypeEnum.已登錄;

                    _signInRepository.Add(sign);
                }

                return Ok("登入成功");
            }
            else
            {
                return Unauthorized("登入失敗");
            }
        }
    }
}
