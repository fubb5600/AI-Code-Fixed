using AutoMapper;
using LinqKit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Globalization;
using System.Linq.Expressions;
using webapi.DTOs;
using webapi.Filters;
using webapi.Interface.Repository;
using webapi.Models;
using webapi.Services;
using webapi.Utilities;
using webapi.ViewModels;

namespace webapi.Controllers.Main;

[ApiController]
[Route("api/Main/[controller]")]
public class FieldWorkController : ControllerBase
{
    private readonly TokenService _tokenService;
    private readonly CaculateUtility _caculateUtility;
    private readonly IFieldWorkRepository _fieldWorkReponsitory;
    private readonly IUserInfoRepository _userInfoRepository;
    private readonly IMapper _mapper;

    public FieldWorkController(TokenService tokenService, CaculateUtility caculateUtility, IFieldWorkRepository fieldWorkReponsitory, IUserInfoRepository userInfoRepository, IMapper mapper)
    {
        _tokenService = tokenService;
        _caculateUtility = caculateUtility;
        _fieldWorkReponsitory = fieldWorkReponsitory;
        _userInfoRepository = userInfoRepository;
        _mapper = mapper;
    }

    /// <summary>
    /// 取得 外勤資訊
    /// </summary>
    /// <param name="UserInfoId">員工</param> 
    /// <param name="DateS">查詢時間(起)</param> 
    /// <param name="DateE">查詢時間(迄)</param> 
    /// <param name="TimePeriod">時間區間</param> 
    /// <param name="FieldLocationId">外勤單位</param> 
    /// <returns>查詢結果</returns>
    [HttpGet]
    public IActionResult Get([FromQuery] FieldWorkQueryViewModel query)
    {
        Expression<Func<FieldWork, bool>> condition = item => true;

        if (query.UserInfoId > 0)
        {
            condition = condition.And(item => item.UserInfoId == query.UserInfoId);
        }
        if (query.DateS.HasValue)
        {
            condition = condition.And(item => item.FieldWorkDateS >= query.DateS.Value);
        }
        if (query.DateE.HasValue)
        {
            condition = condition.And(item => item.FieldWorkDateE < query.DateE.Value.AddDays(1));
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
                    condition = condition.And(item => item.FieldWorkDateS.Date == today.Date);
                    break;
                case "最近一週":
                    condition = condition.And(item => item.FieldWorkDateS >= thisWeekStart && item.FieldWorkDateS <= thisWeekEnd);
                    break;
                case "本月":
                    condition = condition.And(item => item.FieldWorkDateS >= firstDayOfMonth && item.FieldWorkDateS <= lastDayOfMonth);
                    break;
                case "上個月":
                    condition = condition.And(item => item.FieldWorkDateS >= firstDayOfLastMonth && item.FieldWorkDateS <= lastDayOfLastMonth);
                    break;
                case "上週":
                    condition = condition.And(item => item.FieldWorkDateS >= lastWeekStart && item.FieldWorkDateS <= lastWeekEnd);
                    break;
            }
        }
        if (query.FieldLocationId > 0)
        {
            condition = condition.And(item => item.FieldLocationId == query.FieldLocationId);
        }
        if (!string.IsNullOrEmpty(query.KeyWords))
        {
            condition = item => EF.Functions.Like(item.UserInfo!.EnglishName, $"%{query.KeyWords}%");
        }

        var fieldWork = _fieldWorkReponsitory.GetByCondition(condition);

        return Ok(fieldWork ?? Enumerable.Empty<FieldWork>());
    }

    /// <summary>
    /// 取得 外勤資訊(管理員)
    /// </summary>
    /// <param name="UserInfoId">員工</param> 
    /// <param name="DateS">查詢時間(起)</param> 
    /// <param name="DateE">查詢時間(迄)</param> 
    /// <param name="TimePeriod">時間區間</param> 
    /// <param name="FieldLocationId">外勤單位</param> 
    /// <returns>查詢結果</returns>
    [HttpGet("GetMaster")]
    public IActionResult GetMaster([FromQuery] FieldWorkQueryViewModel query)
    {
        Expression<Func<FieldWork, bool>> condition = item => true;

        if (query.UserInfoId > 0)
        {
            condition = condition.And(item => item.UserInfoId == query.UserInfoId);
        }

        if (query.DateS.HasValue)
        {
            condition = condition.And(item => item.FieldWorkDateS >= query.DateS.Value);
        }
        if (query.DateE.HasValue)
        {
            condition = condition.And(item => item.FieldWorkDateE < query.DateE.Value.AddDays(1));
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
                    condition = condition.And(item => item.FieldWorkDateS.Date == today.Date);
                    break;
                case "最近一週":
                    condition = condition.And(item => item.FieldWorkDateS >= thisWeekStart && item.FieldWorkDateS <= thisWeekEnd);
                    break;
                case "本月":
                    condition = condition.And(item => item.FieldWorkDateS >= firstDayOfMonth && item.FieldWorkDateS <= lastDayOfMonth);
                    break;
                case "上個月":
                    condition = condition.And(item => item.FieldWorkDateS >= firstDayOfLastMonth && item.FieldWorkDateS <= lastDayOfLastMonth);
                    break;
                case "上週":
                    condition = condition.And(item => item.FieldWorkDateS >= lastWeekStart && item.FieldWorkDateS <= lastWeekEnd);
                    break;
            }
        }
        if (query.FieldLocationId > 0)
        {
            condition = condition.And(item => item.FieldLocationId == query.FieldLocationId);
        }
        if (!string.IsNullOrEmpty(query.KeyWords))
        {
            condition = item => EF.Functions.Like(item.UserInfo!.EnglishName, $"%{query.KeyWords}%");
        }

        var fieldWork = _fieldWorkReponsitory.GetByCondition(condition);

        var fieldWorkViewModels = new List<FieldWorkStatisticsViewModel>();

        fieldWorkViewModels = fieldWork.GroupBy(field => field.UserInfoId)
       .Select(g => new FieldWorkStatisticsViewModel
       {
           UserInfoId = g.Key,
           EnglishName = g.ToList().Select(item => item.UserInfo!.EnglishName).First(),
           OnBoardDate = g.ToList().Select(item => item.UserInfo!.OnBoardDate).First(),
           //FieldTime = g.Sum(field => (field.FieldWorkDateE - field.FieldWorkDateS).TotalHours),// 計算時間累加
           FieldTime = g.Sum(field => _caculateUtility.CaculateTakeLeaveHours(field.FieldWorkDateS.ToString("yyyy-MM-dd"), field.FieldWorkDateS.Hour.ToString(), field.FieldWorkDateS.Minute.ToString(),
                                                                                                                                              field.FieldWorkDateE.ToString("yyyy-MM-dd"), field.FieldWorkDateE.Hour.ToString(), field.FieldWorkDateE.Minute.ToString(),
                                                                                                                                              field.UserInfo.Company.LunchBreakStart.ToString(), field.UserInfo.Company.LunchBreakEnd.ToString(),
                                                                                                                                              field.UserInfo.Company.WorkHourStart.ToString(), field.UserInfo.Company.WorkHourEnd.ToString())),// 計算時間累加
           FieldTimes = g.Count()
       }).OrderBy(o => o.OnBoardDate).ToList();

        //241113 不需要再重新join
        //var userInfo = _userInfoRepository.GetByCondition(item => item.Status == true)
        //    .Select(t => new { t.EnglishName , t.OnBoardDate, t.Id })
        //    .ToList();

        //fieldWorkViewModels = userInfo.GroupJoin(fieldWorkViewModels, a => a.EnglishName, b => b.EnglishName,
        //(a, b) => new { EnglishName = a.EnglishName, OnBoardDate = a.OnBoardDate, UserInfoId = a.Id, List = b }).SelectMany(p => p.List.DefaultIfEmpty(),
        //        (p, s1) => new FieldWorkStatisticsViewModel
        //        {   UserInfoId = p.UserInfoId,
        //            EnglishName = p.EnglishName,
        //            OnBoardDate = p.OnBoardDate,
        //            FieldTime = s1 == null ? 0 : s1.FieldTime,
        //            FieldTimes = s1 == null ? 0 : s1.FieldTimes
        //        }).OrderBy(t => t.OnBoardDate).ToList();


        return Ok(fieldWorkViewModels ?? Enumerable.Empty<FieldWorkStatisticsViewModel>());
    }
   
    /// <summary>
    /// 新增 外勤資訊
    /// </summary>
    /// <param name="request">外勤資訊模型</param>
    /// <returns>新增結果</returns>
    [HttpPost]
    [AuthFilterAttribute(powerId: 19)]
    public IActionResult Post([FromBody] FieldWorkViewModel request)
    {
        try
        {           
            if (request.Id == 0)
            {
                UserDTO userDTO = _tokenService.GetUser(User);

                var fieldWorkDateS = DateTime.ParseExact(
                     string.Format("{0:yyyy-MM-dd} {1:D2}", request.FieldWorkDate, request.TimeS), "yyyy-MM-dd HH", CultureInfo.InvariantCulture);

                var fieldWorkDateE = DateTime.ParseExact(
                     string.Format("{0:yyyy-MM-dd} {1:D2}", request.FieldWorkDate, request.TimeE), "yyyy-MM-dd HH", CultureInfo.InvariantCulture);

                FieldWork fieldWork = _mapper.Map<FieldWork>(request);
                fieldWork.FieldWorkDateS = fieldWorkDateS;
                fieldWork.FieldWorkDateE = fieldWorkDateE;
                fieldWork.UserInfoId = userDTO.UserInfoId;

                _fieldWorkReponsitory.Add(fieldWork);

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
    /// 更新 外勤資訊
    /// </summary>
    /// <param name="request">外勤資訊模型</param>
    /// <returns>更新結果</returns>
    [HttpPut]
    [AuthFilterAttribute(powerId: 20)]
    public IActionResult Put([FromBody] FieldWorkViewModel request)
    {
        try
        {           
            if (request.Id > 0)
            {
                UserDTO userDTO = _tokenService.GetUser(User);

                var fieldWork = _fieldWorkReponsitory.GetById(request.Id);

                if (fieldWork == null)
                {
                    return NotFound("沒有該筆資料");
                }

                var fieldWorkDateS = DateTime.ParseExact(
                     string.Format("{0:yyyy-MM-dd} {1:D2}", request.FieldWorkDate, request.TimeS), "yyyy-MM-dd HH", CultureInfo.InvariantCulture);

                var fieldWorkDateE = DateTime.ParseExact(
                     string.Format("{0:yyyy-MM-dd} {1:D2}", request.FieldWorkDate, request.TimeE), "yyyy-MM-dd HH", CultureInfo.InvariantCulture);

                fieldWork.FieldWorkDateS = fieldWorkDateS;
                fieldWork.FieldWorkDateE = fieldWorkDateE;
                fieldWork.FieldLocationId = request.FieldLocationId;
                fieldWork.Memo = request.Memo;

                _fieldWorkReponsitory.Update(fieldWork);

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
    /// 刪除 外勤資訊
    /// </summary>
    /// <param name="request">外勤Id</param> 
    /// <returns>刪除結果</returns>
    [HttpDelete]
    [AuthFilterAttribute(powerId: 21)]
    public IActionResult Delete(DeleteViewModel request)
    {
        if (request.Id.Count > 0)
        {
            foreach (int id in request.Id)
            {
                var fieldWork = _fieldWorkReponsitory.GetById(id);

                if (fieldWork == null)
                {
                    return NotFound("沒有該筆資料");
                }

                _fieldWorkReponsitory.Delete(fieldWork);
            }

            return Ok("刪除成功");
        }

        return BadRequest();
    }
}
