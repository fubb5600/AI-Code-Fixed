using AutoMapper;
using LinqKit;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;
using webapi.Interface.Repository;
using webapi.Models;
using webapi.ViewModels;


namespace webapi.Controllers.Main.attendance;

[ApiController]
[Route("api/Main/attendance/[controller]")]
public class SignInController : ControllerBase
{
    private readonly ISignInRepository _SignInRepository;
    private readonly IMapper _mapper;

    public SignInController(ISignInRepository SignInRepository, IMapper mapper)
    {
        _SignInRepository = SignInRepository;
        _mapper = mapper;
    }

    /// <summary>
    /// 取得 登錄資訊
    /// </summary>
    /// <param name="UserInfoId">使用者主Key</param> 
    /// <param name="SignInDateS">登綠時間(起)</param> 
    /// <param name="SignInDateE">登綠時間(迄)</param> 
    ///  <param name="isLateDay">是否遲到</param> 
    /// <returns>查詢結果</returns>
    [HttpGet]
    public IActionResult Get([FromQuery] SignInQueryViewModel query)
    {
        Expression<Func<SignIn, bool>> condition = item => true;

        if (query.UserInfoId > 0)
        {
            condition = condition.And(item => item.UserInfoId == query.UserInfoId);
        }
        if (query.SignInDateS.HasValue)
        {
            condition = condition.And(item => item.SignInDate >= query.SignInDateS.Value);
        }
        if (query.SignInDateE.HasValue)
        {
            condition = condition.And(item => item.SignInDate >= query.SignInDateE.Value.AddDays(1));
        }
        if (query.isLateDay.HasValue && query.isLateDay.Value == true)
        {
            var currentTime = DateTime.Now.TimeOfDay;
            var nineAM = new TimeSpan(9, 0, 0); // 9點的時間

            if (currentTime > nineAM)
            {
                condition = condition.And(item => item.SignInDate.TimeOfDay > nineAM);
            }
        }

        var SignIn = _SignInRepository.GetByCondition(condition);

        return Ok(SignIn ?? Enumerable.Empty<SignIn>());
    }

    /// <summary>
    /// 取得 當日登錄資訊
    /// </summary>
    /// <returns>查詢結果</returns>
    [HttpGet("GetByLoginToday")]
    public IActionResult GetByLoginToday()
    {
        Expression<Func<SignIn, bool>> condition = item => item.SignInDate.Date == DateTime.Now.Date;

        var SignIn = _SignInRepository.GetByCondition(condition);

        return Ok(SignIn ?? Enumerable.Empty<SignIn>());
    }

    /// <summary>
    /// 新增 登錄資訊
    /// </summary>
    /// <param name="request">登錄資訊模型</param>
    /// <returns>新增結果</returns>
    [HttpPost]
    public IActionResult Post([FromBody] SignInViewModel request)
    {
        try
        {
            if (request.Id == 0)
            {
                SignIn SignIn = _mapper.Map<SignIn>(request);
                _SignInRepository.Add(SignIn);

                return StatusCode(201, "新增成功");
            }
            else { return BadRequest(); }
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
