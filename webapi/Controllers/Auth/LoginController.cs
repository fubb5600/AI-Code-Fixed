using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;
using webapi.Interface.Repository;
using webapi.Models;
using webapi.ViewModels;

namespace webapi.Controllers.auth
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoginController : ControllerBase
    {
        private readonly IUserInfoRepository _userInfoRepository;

        public LoginController(IUserInfoRepository userInfoRepository)
        {
            _userInfoRepository = userInfoRepository;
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
                return Ok();
            }
            else
            {
                return Unauthorized("登入失敗");
            }
        }
    }
}
