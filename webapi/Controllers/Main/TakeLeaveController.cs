using AutoMapper;
using LinqKit;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;
using System.Linq.Expressions;
using webapi.DTOs;
using webapi.Interface.Repository;
using webapi.Models;
using webapi.Services;
using webapi.ViewModels;
using webapi.Utilities;
using Microsoft.EntityFrameworkCore;

namespace webapi.Controllers.Main;

[ApiController]
[Route("api/Main/[controller]")]
public class TakeLeaveController : ControllerBase
{
    private readonly TokenService _tokenService;
    private readonly CaculateUtility _caculateUtility;
    private readonly ITakeLeaveRepository _takeLeaveReponsitory;
    private readonly ITakeLeaveTypeRepository _takeLeaveTypeRepository;
    private readonly IMapper _mapper;

    public TakeLeaveController(TokenService tokenService, CaculateUtility caculateUtility, ITakeLeaveRepository takeLeaveReponsitory, ITakeLeaveTypeRepository takeLeaveTypeRepository, IMapper mapper)
    {
        _tokenService = tokenService;
        _caculateUtility = caculateUtility;
        _takeLeaveReponsitory = takeLeaveReponsitory;
        _takeLeaveTypeRepository = takeLeaveTypeRepository;
        _mapper = mapper;
    }

    /// <summary>
    /// 取得 請假資訊
    /// </summary>
    /// <param name="DateS">登綠時間(起)</param> 
    /// <param name="DateE">登綠時間(迄)</param> 
    /// <param name="UserInfoId">使用者主Key</param> 
    /// <param name="TimePeriod">快速選單</param> 
    /// <param name="TakeLeaveTypeId">假別</param>
    /// <returns>查詢結果</returns>
    [HttpGet]
    public IActionResult Get([FromQuery] TakeLeaveQueryViewModel query)
    {
        Expression<Func<TakeLeave, bool>> condition = item => true;

        if (query.UserInfoId > 0)
        {
            condition = condition.And(item => item.UserInfoId == query.UserInfoId);
        }
        if (query.DateS.HasValue)
        {
            condition = condition.And(item => item.TakeLeaveDateS >= query.DateS.Value);
        }
        if (query.DateE.HasValue)
        {
            condition = condition.And(item => item.TakeLeaveDateE < query.DateE.Value.AddDays(1));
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
                    condition = condition.And(item => item.TakeLeaveDateS.Date == today.Date);
                    break;
                case "最近一週":
                    condition = condition.And(item => item.TakeLeaveDateS >= thisWeekStart && item.TakeLeaveDateS <= thisWeekEnd);
                    break;
                case "本月":
                    condition = condition.And(item => item.TakeLeaveDateS >= firstDayOfMonth && item.TakeLeaveDateS <= lastDayOfMonth);
                    break;
                case "上個月":
                    condition = condition.And(item => item.TakeLeaveDateS >= firstDayOfLastMonth && item.TakeLeaveDateS <= lastDayOfLastMonth);
                    break;
                case "上週":
                    condition = condition.And(item => item.TakeLeaveDateS >= lastWeekStart && item.TakeLeaveDateS <= lastWeekEnd);
                    break;
            }
        }
        if (query.TakeLeaveTypeId > 0)
        {
            condition = condition.And(item => item.TakeLeaveDaysRule != null && item.TakeLeaveDaysRule.Id == query.TakeLeaveTypeId);
        }
        if (!string.IsNullOrEmpty(query.KeyWords))
        {
            condition = item => EF.Functions.Like(item.UserInfo!.EnglishName, $"%{query.KeyWords}%");
        }

        var takeLeave = _takeLeaveReponsitory.GetByCondition(condition);

        return Ok(takeLeave ?? Enumerable.Empty<TakeLeave>());
    }

    /// <summary>
    /// 取得 假別選單
    /// </summary>
    /// <returns>查詢結果</returns>
    [HttpGet("GetTakeLeaveType")]
    public IActionResult GetTakeLeaveType()
    {
        Expression<Func<TakeLeaveType, bool>> condition = item => true;

        var takeLeaveType = _takeLeaveTypeRepository.GetByCondition(condition);

        return Ok(takeLeaveType ?? Enumerable.Empty<TakeLeaveType>());
    }

    /// <summary>
    /// 新增 請假資訊
    /// </summary>
    /// <param name="request">請假資訊模型</param>
    /// <returns>新增結果</returns>
    [HttpPost]
    public IActionResult Post([FromBody] TakeLeaveViewModel request)
    {
        try
        {
            if (request.Id == 0)
            {
                UserDTO userDTO = _tokenService.GetUser(User);

                var tDateS = DateTime.ParseExact(
                     string.Format("{0:yyyy-MM-dd} {1:D2}:{2:D2}", request.TakeLeaveDateS, request.TSimeS, request.TSimeE), "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
                var tDateE = DateTime.ParseExact(
                    string.Format("{0:yyyy-MM-dd} {1:D2}:{2:D2}", request.TakeLeaveDateE, request.TEimeS, request.TEimeE), "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);

                double totalHours = _caculateUtility.CaculateTakeLeaveHours(request.TakeLeaveDateS.ToString("yyyy-MM-dd"), request.TSimeS, request.TSimeE,
                    request.TakeLeaveDateE.ToString("yyyy-MM-dd"), request.TEimeS, request.TEimeE);


                TakeLeave takeLeave = _mapper.Map<TakeLeave>(request);
                takeLeave.TakeLeaveDateS = tDateS;
                takeLeave.TakeLeaveDateE = tDateE;
                takeLeave.UserInfoId = userDTO.UserInfoId;
                takeLeave.TotalHours = (float)totalHours;
                takeLeave.SignStatus = false;
                takeLeave.CreateDate = DateTime.Now;

                _takeLeaveReponsitory.Add(takeLeave);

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
    /// 更新 請假資訊
    /// </summary>
    /// <param name="request">請假資訊模型</param>
    /// <returns>更新結果</returns>
    [HttpPut]
    public IActionResult Put([FromBody] TakeLeaveViewModel request)
    {
        try
        {
            if (request.Id > 0)
            {
                UserDTO userDTO = _tokenService.GetUser(User);

                var takeLeave = _takeLeaveReponsitory.GetById(request.Id);

                if (takeLeave == null)
                {
                    return NotFound("沒有該筆資料");
                }

                var tDateS = DateTime.ParseExact(
                    string.Format("{0:yyyy-MM-dd} {1:D2}:{2:D2}", request.TakeLeaveDateS, request.TSimeS, request.TSimeE), "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
                var tDateE = DateTime.ParseExact(
                    string.Format("{0:yyyy-MM-dd} {1:D2}:{2:D2}", request.TakeLeaveDateE, request.TEimeS, request.TEimeE), "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);

                double totalHours = _caculateUtility.CaculateTakeLeaveHours(request.TakeLeaveDateS.ToString("yyyy-MM-dd"), request.TSimeS, request.TSimeE,
                    request.TakeLeaveDateE.ToString("yyyy-MM-dd"), request.TEimeS, request.TEimeE);


                takeLeave.TakeLeaveDateS = tDateS;
                takeLeave.TakeLeaveDateE = tDateE;
                takeLeave.TotalHours = (float)totalHours;
                takeLeave.Memo = request.Memo;
                takeLeave.TakeLeaveDaysRuleId = request.TakeLeaveTypeId;

                _takeLeaveReponsitory.Update(takeLeave);

                return Ok("更新成功");
            }
            else { return BadRequest(); }
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// 刪除 請假資訊
    /// </summary>
    /// <param name="request">請假Id</param> 
    /// <returns>刪除結果</returns>
    [HttpDelete]
    public IActionResult Delete(DeleteViewModel request)
    {
        if (request.Id.Count > 0)
        {
            foreach (int id in request.Id)
            {
                var takeLeave = _takeLeaveReponsitory.GetById(id);

                if (takeLeave == null)
                {
                    return NotFound("沒有該筆資料");
                }

                _takeLeaveReponsitory.Delete(takeLeave);
            }

            return Ok("刪除成功");
        }

        return BadRequest();
    }    
}
