using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;
using webapi.Interface.Repository;
using webapi.Models;
using webapi.Repository;
using webapi.Utilities;

namespace webapi.Controllers.Main;

[ApiController]
[Route("api/Main/[controller]")]
public class AttendanceController : ControllerBase
{
    private readonly CaculateUtility  _caculateUtility;

    public AttendanceController(CaculateUtility caculateUtility)
    {
        _caculateUtility = caculateUtility;
    }

    /// <summary>
    /// 取得 使用者年資
    /// </summary>
    /// <param name="OnBoardDate">到職日</param> 
    /// <returns>查詢結果</returns>
    [HttpGet("GetByUser")]
    public IActionResult GetByUser(DateTime OnBoardDate)
    {
        var seniority = _caculateUtility.CaculateSeniority(OnBoardDate);

        return Ok(seniority);
    }
}
