using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;
using webapi.Interface.Repository;
using webapi.Models;
using webapi.ViewModels;
using webapi.Services;
using webapi.Utilities;
using webapi.DTOs;

namespace webapi.Controllers.auth;

[ApiController]
[Route("api/[controller]")]
public class LoginController : ControllerBase
{
    private readonly TokenService _tokenService;
    private readonly CaculateUtility _caculateUtility;
    private readonly IUserInfoRepository _userInfoRepository;
    private readonly ISignInRepository _signInRepository;

    public LoginController(TokenService tokenService, CaculateUtility caculateUtility, IUserInfoRepository userInfoRepository, ISignInRepository signInRepository)
    {
        _tokenService = tokenService;
        _caculateUtility = caculateUtility;
        _userInfoRepository = userInfoRepository;
        _signInRepository = signInRepository;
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
            var jwtToken = _tokenService.GenerateJwtToken(userInfo.Id.ToString(), userInfo.GroupId.ToString());

            Expression<Func<SignIn, bool>> condition = item => item.SignInDate.Date == DateTime.Now.Date && item.UserInfoId == userInfo.Id;

            var signIn = _signInRepository.GetByCondition(condition).Count();
            if (signIn == 0)
            {
                SignIn sign = new();
                sign.SignInDate = DateTime.Now;
                sign.UserInfoId = userInfo.Id;
                sign.SignInStatusTypeId = Enums.SignInStatusTypeEnum.已登錄;
                _signInRepository.Add(sign);

                //每日計算特休假
               // _caculateUtility.CalculateAnnualTakeLeave(userInfo.Id, userInfo.OnBoardDate);
            }

            return Ok(jwtToken);
        }
        else
        {
            return Unauthorized("登入失敗");
        }
    }
}
