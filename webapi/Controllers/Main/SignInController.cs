using AutoMapper;
using LinqKit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq.Expressions;
using webapi.Interface.Repository;
using webapi.Models;
using webapi.Repository;
using webapi.ViewModels;
using static Microsoft.Extensions.Logging.EventSource.LoggingEventSource;


namespace webapi.Controllers.Main;

[ApiController]
[Route("api/Main/[controller]")]
public class SignInController : ControllerBase
{
    private readonly ISignInRepository _signInRepository;
    private readonly IUserInfoRepository _userInfoRepository;
    private readonly IMapper _mapper;

    public SignInController(ISignInRepository signInRepository, IUserInfoRepository userInfoRepository, IMapper mapper)
    {
        _signInRepository = signInRepository;
        _userInfoRepository = userInfoRepository;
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
        if (query.DateS.HasValue)
        {
            condition = condition.And(item => item.SignInDate >= query.DateS.Value);
        }
        if (query.DateE.HasValue)
        {
            condition = condition.And(item => item.SignInDate < query.DateE.Value.AddDays(1));
        }
        if (!string.IsNullOrEmpty(query.TimePeriod))
        {
            DateTime today = DateTime.Today;
            DateTime thisWeekStart = today.AddDays(-(int)today.DayOfWeek);
            DateTime thisWeekEnd = thisWeekStart.AddDays(7).AddSeconds(-1);
            DateTime firstDayOfMonth = new DateTime(today.Year, today.Month, 1);
            DateTime lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddSeconds(-1);
            DateTime firstDayOfLastMonth = new DateTime(today.Year, today.Month, 1).AddMonths(-1);
            DateTime lastDayOfLastMonth = firstDayOfLastMonth.AddMonths(1).AddSeconds(-1);
            DateTime lastWeekStart = thisWeekStart.AddDays(-7);
            DateTime lastWeekEnd = thisWeekStart.AddSeconds(-1);

            switch (query.TimePeriod)
            {
                case "今日":
                    condition = condition.And(item => item.SignInDate.Date == today.Date);
                    break;
                case "最近一週":
                    condition = condition.And(item => item.SignInDate >= thisWeekStart && item.SignInDate <= thisWeekEnd);
                    break;
                case "本月":
                    condition = condition.And(item => item.SignInDate >= firstDayOfMonth && item.SignInDate <= lastDayOfMonth);
                    break;
                case "上個月":
                    condition = condition.And(item => item.SignInDate >= firstDayOfLastMonth && item.SignInDate <= lastDayOfLastMonth);
                    break;
                case "上週":
                    condition = condition.And(item => item.SignInDate >= lastWeekStart && item.SignInDate <= lastWeekEnd);
                    break;
            }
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
        if (!string.IsNullOrEmpty(query.KeyWords))
        {
            condition = item => EF.Functions.Like(item.UserInfo.EnglishName, $"%{query.KeyWords}%");
        }

        var signIn = _signInRepository.GetByCondition(condition);

        return Ok(signIn ?? Enumerable.Empty<SignIn>());
    }

    /// <summary>
    /// 取得 當日登錄資訊
    /// </summary>
    /// <returns>查詢結果</returns>
    [HttpGet("GetByLoginToday")]
    [ProducesResponseType(typeof(List<LoginTodayModel>), 200)]
    public IActionResult GetByLoginToday()
    {
        Expression<Func<SignIn, bool>> condition = item => item.SignInDate.Date == DateTime.Now.Date;

        var userInfo = _userInfoRepository.GetByCondition(item => true);

        var user = userInfo.Where(t => t.Status == true).Select(t => t.EnglishName).ToList(); // 在職

        var signIn = _signInRepository.GetByCondition(condition).ToList();

        var signInList = user.GroupJoin(signIn, a => a, b => b.UserInfo.EnglishName,
            (a, b) => new { Name = a, List = b }).SelectMany(p => p.List.DefaultIfEmpty(),
            (p, s1) => new LoginTodayModel
            {
                Id = s1 == null ? 0 : s1.UserInfo.Id,
                EnglishName = p.Name,
                OnBoardDate = s1 == null ? null : s1.UserInfo.OnBoardDate,
                SignInDate = s1 == null? null : s1.SignInDate,
                SignInStatusTypeId = s1 == null? 0 : (int)s1.SignInStatusTypeId
            }).ToList();

        return Ok(signInList ?? Enumerable.Empty<LoginTodayModel>());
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
                SignIn signIn = _mapper.Map<SignIn>(request);
                _signInRepository.Add(signIn);

                return StatusCode(201, "新增成功");
            }
            else { return BadRequest(); }
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// 刪除 登錄資訊
    /// </summary>
    /// <param name="request">登錄資訊Id</param> 
    /// <returns>刪除結果</returns>
    [HttpDelete]
    public IActionResult Delete(DeleteViewModel request)
    {
        if (request.Id.Count > 0)
        {
            foreach (int id in request.Id)
            {
                var signIn = _signInRepository.GetById(id);

                if (signIn == null)
                {
                    return NotFound("沒有該筆資料");
                }

                _signInRepository.Delete(signIn);
            }

            return Ok("刪除成功");
        }

        return BadRequest();
    }
}
