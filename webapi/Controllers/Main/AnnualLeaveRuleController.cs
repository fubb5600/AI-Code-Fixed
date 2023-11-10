using AutoMapper;
using LinqKit;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;
using webapi.Interface.Repository;
using webapi.Models;
using webapi.Utilities;
using webapi.ViewModels;

namespace webapi.Controllers.Main;


[ApiController]
[Route("api/Main/[controller]")]
public class AnnualLeaveRuleController : ControllerBase
{
    private readonly CaculateUtility _caculateUtility;
    private readonly IAnnualLeaveRuleRepository _annualLeaveRuleRepository;
    private readonly IUserInfoRepository _userInfoRepository;
    private readonly IMapper _mapper;

    public AnnualLeaveRuleController(CaculateUtility caculateUtility, IAnnualLeaveRuleRepository annualLeaveRuleRepository, IUserInfoRepository userInfoRepository, IMapper mapper)
    {
        _caculateUtility = caculateUtility;
        _annualLeaveRuleRepository = annualLeaveRuleRepository;
        _userInfoRepository = userInfoRepository;
        _mapper = mapper;
    }

    /// <summary>
    /// 取得 特休規則資訊
    /// </summary>
    /// <param name="Id">特休規則Id</param> 
    /// <returns>查詢結果</returns>
    [HttpGet]
    public IActionResult Get(int Id)
    {
        Expression<Func<AnnualLeaveRule, bool>> condition = item => true;

        if (Id > 0)
        {
            condition = condition.And(item => (int)item.Id == Id);
        }

        var annualLeave = _annualLeaveRuleRepository.GetByCondition(condition);

        return Ok(annualLeave ?? Enumerable.Empty<AnnualLeaveRule>());
    }

    ///// <summary>
    ///// 取得 特休規則資訊
    ///// </summary>
    ///// <param name="UserInfoId">員工Id</param> 
    ///// <returns>查詢結果</returns>
    //[HttpGet("GetAnnualLeaveInfo")]
    //public IActionResult GetAnnualLeaveInfo(int UserInfoId)
    //{
    //    EmployeeTakeLeaveDaysViewModel annualLeave = new EmployeeTakeLeaveDaysViewModel();
        
    //    var userInfo = _userInfoRepository.GetByCondition(item => item.Id == UserInfoId).FirstOrDefault();
    //    if (userInfo != null)
    //    {
    //        string seniority = _caculateUtility.caculateSeniority(userInfo.OnBoardDate);
    //        if (!string.IsNullOrEmpty(seniority))
    //        {
              
    //            int seniorityYears = Convert.ToInt32(seniority.Substring(0, 2));
    //            annualLeave = _caculateUtility.caculateAnnualLeave(userInfo.OnBoardDate, seniorityYears, UserInfoId);
    //        }

    //        annualLeave.UserInfoId = userInfo.Id;
    //        annualLeave.UserName = userInfo.EnglishName;
    //    }



    //    return Ok(annualLeave ?? new EmployeeTakeLeaveDaysViewModel());
    //}    
}
