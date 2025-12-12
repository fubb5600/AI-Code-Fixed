using AutoMapper;
using LinqKit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using webapi.DTOs;
using webapi.Filters;
using webapi.Interface.Repository;
using webapi.Models;
using webapi.Services;
using webapi.Utilities;
using webapi.ViewModels;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace webapi.Controllers.Main;

[ApiController]
[Route("api/Main/[controller]")]
public class AnnualLeaveController : ControllerBase
{
    private readonly TokenService _tokenService;
    private readonly CaculateUtility _caculateUtility;
    private readonly IAnnualLeaveRepository _annualLeaveRepository;
    private readonly IAnnualLeaveRuleRepository _annualLeaveRuleRepository;
    private readonly ITakeLeaveRepository _takeLeaveReponsitory;
    private readonly IUserInfoRepository _userInfoRepository;
    private readonly ISettlementRepository _settlementRepository;
    private readonly IMapper _mapper;

    public AnnualLeaveController(TokenService tokenService, CaculateUtility caculateUtility, IAnnualLeaveRepository annualLeaveRepository, IAnnualLeaveRuleRepository annualLeaveRuleRepository, ITakeLeaveRepository takeLeaveReponsitory,IUserInfoRepository userInfoRepository, ISettlementRepository settlementRepository, IMapper mapper)
    {
        _tokenService = tokenService;
        _caculateUtility = caculateUtility;
        _annualLeaveRepository = annualLeaveRepository;
        _annualLeaveRuleRepository = annualLeaveRuleRepository;
        _takeLeaveReponsitory = takeLeaveReponsitory;
        _userInfoRepository = userInfoRepository;
        _settlementRepository = settlementRepository;
        _mapper = mapper;
    }


    /// <summary>
    /// 取得 未請休結算狀況
    /// </summary>
    /// <returns>查詢結果</returns>
    [HttpGet]
    public IActionResult Get([FromQuery] AnnualLeaveViewModel request)
    {
        Expression<Func<AnnualLeave, bool>> condition = item => item.Status == true;

        UserDTO userDTO = _tokenService.GetUser(User);

        if (userDTO.GroupId == 3)
        {
            condition = condition.And(item => item.UserInfoId == userDTO.UserInfoId);
        }
        else
        {
            if (request.UserInfoId > 0)
            {
                condition = condition.And(item => item.UserInfoId == request.UserInfoId);
            }
        }

        //var annualLeave = _annualLeaveRepository.GetByCondition(condition)
        //    .GroupBy(user => user.UserInfoId)
        //    .Select(t => t.OrderByDescending(t => t.AnnualLeaveRuleId).First())
        //    .OrderBy(t => t.UserInfoId);

        var annualLeaveViewModel = new List<AnnualLeaveViewModel>();

        var annualLeave = _annualLeaveRepository.GetByCondition(condition).ToList();

        if (annualLeave == null || annualLeave.Count == 0)
        {
            return Ok(annualLeaveViewModel);
        }

        var annualLeaveGroupBy = annualLeave.GroupBy(by => new { by.UserInfoId,  by.UserInfo!.EnglishName , by.SettlementDateS, by.SettlementDateE }).ToList();
        foreach (var item in annualLeaveGroupBy)
        {
            var onBoardDate = _userInfoRepository.GetByCondition(t => t.Id == item.Key.UserInfoId).Select(date => date.OnBoardDate).First();

            //已請特休，排除畫面當前編輯的資料
            var takeLeaveHours = _takeLeaveReponsitory.GetByCondition(t => t.TakeLeaveTypeId == Enums.TakeLeaveTypeEnum.特休 && t.UserInfoId == item.Key.UserInfoId && t.TakeLeaveDateS.Date >= item.Key.SettlementDateS.Date && t.TakeLeaveDateE.Date <= item.Key.SettlementDateE.Date && t.Id != request.TakeLeaveId).Sum(t => t.TotalHours);

            // 計算 特休剩餘時數
            // 1. 特休假轉薪資 (-特休時數) 
            var settlementHours = _settlementRepository.GetByCondition(t => t.UserInfoId == item.Key.UserInfoId && t.CreateDate.Date >= item.Key.SettlementDateS.Date && t.CreateDate.Date  <= item.Key.SettlementDateE.Date).Sum(t => t.SettlementHour);
            // 2. 另新增特休時數 (+特休時數) [用AnnualLeaveRuleId判斷]
            var annualLeaveAddHours = _annualLeaveRepository.GetByCondition(t => t.UserInfoId == item.Key.UserInfoId && t.AnnualLeaveRuleId == null).Sum(t => t.AnnualLeaveHours); 

            var annual = new AnnualLeaveViewModel
            {
                UserInfoId = item.Key.UserInfoId,
                EnglishName = item.Key.EnglishName,
                Seniority = _caculateUtility.CaculateSeniority(onBoardDate),
                SettlementDateS = item.Key.SettlementDateS,
                SettlementDateE = item.Key.SettlementDateE,
                AnnualLeaveDays = item.Sum(sum => sum.AnnualLeaveDays),
                UsedHours = takeLeaveHours,
                //UnUseHours = annualLeave.Where(t => t.UserInfoId == item.UserInfoId).Sum(t => t.AnnualLeaveHours) - takeLeaveHours - settlementHours + annualLeaveAddHours,
                UnUseHours = item.Sum(sum => sum.AnnualLeaveHours) - takeLeaveHours - settlementHours,
                Settlements = _settlementRepository.GetByCondition(t => t.UserInfoId == item.Key.UserInfoId)
                .Select(settlement => _mapper.Map<SettlementViewModel>(settlement)).ToList()
            };

            annualLeaveViewModel.Add(annual);
        }

        return Ok(annualLeaveViewModel);
    }



    /// <summary>
    /// 取得 未請休結算狀況(主管看整年度)
    /// </summary>
    /// <returns>查詢結果</returns>
    [HttpGet("GetAnnualLeaveMaster")]
    public IActionResult GetAnnualLeaveMaster([FromQuery]AnnualLeaveViewModel request)
    {
        DateTime dtStart = new DateTime(DateTime.Today.Year, 1, 1);
        DateTime dtEnd = new DateTime(DateTime.Today.Year, 12, 31);

        Expression<Func<AnnualLeave, bool>> condition = item => item.Status == true && item.SettlementDateS.Date >= dtStart.Date && item.SettlementDateE.Date <= dtEnd.Date;

        UserDTO userDTO = _tokenService.GetUser(User);

        if (userDTO.GroupId == 3)
        {
            condition = condition.And(item => item.UserInfoId == userDTO.UserInfoId);
        }
        else
        {
            if (request.UserInfoId > 0)
            {
                condition = condition.And(item => item.UserInfoId == request.UserInfoId);
            }
        }

        var annualLeave = _annualLeaveRepository.GetByCondition(condition).ToList();

        var annualLeaveViewModel = new List<AnnualLeaveViewModel>();

        var annualLeaveGroupBy = annualLeave.GroupBy(by => new { by.UserInfoId, by.UserInfo!.EnglishName }).ToList();
        foreach (var item in annualLeaveGroupBy)
        {
            var onBoardDate = _userInfoRepository.GetByCondition(t => t.Id == item.Key.UserInfoId).Select(date => date.OnBoardDate).First();

            //已請特休
            var takeLeaveHours = _takeLeaveReponsitory.GetByCondition(t => t.TakeLeaveTypeId == Enums.TakeLeaveTypeEnum.特休 && t.UserInfoId == item.Key.UserInfoId && t.TakeLeaveDateS.Date >= dtStart.Date && t.TakeLeaveDateE.Date <= dtEnd.Date).Sum(t => t.TotalHours);

            // 計算 特休剩餘時數
            // 1. 特休假轉薪資 (-特休時數) 
            var settlementHours = _settlementRepository.GetByCondition(t => t.UserInfoId == item.Key.UserInfoId && t.CreateDate.Date >= dtStart.Date && t.CreateDate.Date <= dtEnd.Date).Sum(t => t.SettlementHour);

            var annual = new AnnualLeaveViewModel
            {
                UserInfoId = item.Key.UserInfoId,
                EnglishName = item.Key.EnglishName,
                Seniority = _caculateUtility.CaculateSeniority(onBoardDate),
                UnUseHours = item.Sum(sum => sum.AnnualLeaveHours) - takeLeaveHours - settlementHours,
                Settlements = _settlementRepository.GetByCondition(t => t.UserInfoId == item.Key.UserInfoId)
                .Select(settlement => _mapper.Map<SettlementViewModel>(settlement)).ToList()
            };

            annualLeaveViewModel.Add(annual);
        }

        return Ok(annualLeaveViewModel);
    }

    /// <summary>
    /// 取得 特休規則
    /// </summary>
    /// <returns>查詢結果</returns>
    [HttpGet("Rule")]
    public IActionResult GetRule()
    {
        Expression<Func<AnnualLeaveRule, bool>> condition = item => true;

        var annualRule = _annualLeaveRuleRepository.GetByCondition(condition);

        return Ok(annualRule ?? Enumerable.Empty<AnnualLeaveRule>());
    }

    /// <summary>
    /// 新增 自訂特休天數
    /// </summary>
    /// <param name="request">特休天數模型</param>
    /// <returns>新增結果</returns>
    [HttpPost]
    public IActionResult Post([FromBody] AnnualLeaveDaysViewModel request)
    {
        try
        {
            if (request.Id == 0)
            {
                var userDTO = _tokenService.GetUser(User);
                if (userDTO.GroupId == 3 && request.UserInfoId != userDTO.UserInfoId)
                {
                    var errorResponse = new ApiResponse<object>
                    {
                        StatusCode = 401,
                        Data = "NoPermissions",
                        Message = "未授權"
                    };
                    return StatusCode(401, errorResponse);
                }
                AnnualLeave annualLeave = _mapper.Map<AnnualLeave>(request);
                annualLeave.AnnualLeaveHours = annualLeave.AnnualLeaveDays * 8;

                _annualLeaveRepository.Add(annualLeave);

                return StatusCode(201, "儲存成功");
            }
            else { return BadRequest(); }
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// 刪除 特休列表
    /// </summary>
    /// <param name="request">UserInfoId</param> 
    /// <returns>刪除結果</returns>
    [HttpDelete]
    [AuthFilterAttribute(powerId: 19)]
    public IActionResult Delete(int UserInfoId)
    {
        if (UserInfoId > 0)
        {
            var annualLeave = _annualLeaveRepository.GetByCondition(item => item.UserInfoId == UserInfoId);

            if (annualLeave == null)
            {
                return NotFound("沒有該筆資料");
            }

            foreach (var i in annualLeave)
            {
                _annualLeaveRepository.Delete(i);
            }
            
            return Ok("刪除成功");
        }

        return BadRequest();
    }
}
