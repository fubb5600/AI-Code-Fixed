using AutoMapper;
using LinqKit;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;
using webapi.DTOs;
using webapi.Interface.Repository;
using webapi.Models;
using webapi.Services;
using webapi.ViewModels;
using webapi.Utilities;
using Microsoft.EntityFrameworkCore;
using webapi.Filters;

namespace webapi.Controllers.Main;

[ApiController]
[Route("api/Main/[controller]")]
public class TakeLeaveController : ControllerBase
{
    private readonly TokenService _tokenService;
    private readonly CaculateUtility _caculateUtility;
    private readonly ITakeLeaveRepository _takeLeaveReponsitory;
    private readonly IMapper _mapper;

    public TakeLeaveController(TokenService tokenService, CaculateUtility caculateUtility, ITakeLeaveRepository takeLeaveReponsitory, IMapper mapper)
    {
        _tokenService = tokenService;
        _caculateUtility = caculateUtility;
        _takeLeaveReponsitory = takeLeaveReponsitory;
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
            condition = condition.And(item => (int)item.TakeLeaveTypeId == query.TakeLeaveTypeId);
        }
        if (!string.IsNullOrEmpty(query.KeyWords))
        {
            condition = item => EF.Functions.Like(item.UserInfo!.EnglishName, $"%{query.KeyWords}%");
        }

        var takeLeave = _takeLeaveReponsitory.GetByCondition(condition);

        return Ok(takeLeave ?? Enumerable.Empty<TakeLeave>());
    }

    /// <summary>
    /// 新增 請假資訊
    /// </summary>
    /// <param name="request">請假資訊模型</param>
    /// <returns>新增結果</returns>
    [HttpPost]
    [AuthFilterAttribute(powerId: 9)]
    public IActionResult Post([FromBody] TakeLeaveViewModel request)
    {
        try
        {
            if (request.Id == 0)
            {
                UserDTO userDTO = _tokenService.GetUser(User);

                double totalHours = _caculateUtility.CaculateTakeLeaveHours(request.TakeLeaveDateS.ToString("yyyy-MM-dd"), request.TSimeS, request.TSimeE,
                    request.TakeLeaveDateE.ToString("yyyy-MM-dd"), request.TEimeS, request.TEimeE);


                TakeLeave takeLeave = _mapper.Map<TakeLeave>(request);
                takeLeave.UserInfoId = userDTO.UserInfoId;
                takeLeave.TotalHours = (float)totalHours;
                takeLeave.ApprovalStatus = null;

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
    [AuthFilterAttribute(powerId: 10)]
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

                double totalHours = _caculateUtility.CaculateTakeLeaveHours(request.TakeLeaveDateS.ToString("yyyy-MM-dd"), request.TSimeS, request.TSimeE,
                    request.TakeLeaveDateE.ToString("yyyy-MM-dd"), request.TEimeS, request.TEimeE);

                takeLeave.TotalHours = (float)totalHours;
                takeLeave.Memo = request.Memo;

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
    /// 更新 請假審核
    /// </summary>
    /// <param name="request">請假審核模型</param>
    /// <returns>查詢結果</returns>
    [HttpPut("Approval")]
    [AuthFilterAttribute(powerId: 13)]
    public IActionResult PutApproval([FromBody] TakeLeaveApprovalViewModel request)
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

                takeLeave.ApprovalStatus = request.ApprovalStatus;
                takeLeave.ApprovalContent = request.ApprovalContent;
                takeLeave.ApprovalPersonId = userDTO.UserInfoId;
                takeLeave.ApprovalDate = DateTime.Now;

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
    [AuthFilterAttribute(powerId: 11)]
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


    /// <summary>
    /// 取得 特休資訊
    /// </summary>
    /// <param name="DateS">請假日期(起)</param> 
    /// <param name="DateE">請假日期(迄)</param> 
    /// <returns>查詢結果</returns>
    [HttpGet("AnnualLeave")]
    public IActionResult GetAnnualLeave([FromQuery] AnnualLeaveQueryViewModel query)
    {
        Expression<Func<TakeLeave, bool>> condition = item => true;
       
        if (query.DateS.HasValue)
        {
            condition = condition.And(item => item.TakeLeaveDateS >= query.DateS.Value);
        }
        if (query.DateE.HasValue)
        {
            condition = condition.And(item => item.TakeLeaveDateE < query.DateE.Value.AddDays(1));
        }

        condition = condition.And(item => (int)item.TakeLeaveTypeId == 1);

        var annualLeave = _takeLeaveReponsitory.GetByCondition(condition);

        return Ok(annualLeave ?? Enumerable.Empty<TakeLeave>());
    }
}
