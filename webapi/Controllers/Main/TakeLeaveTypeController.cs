using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;
using webapi.Interface.Repository;
using webapi.Models;
using webapi.Repository;

namespace webapi.Controllers.Main;

[ApiController]
[Route("api/Main/[controller]")]

public class TakeLeaveTypeController : ControllerBase
{
    private readonly ITakeLeaveTypeRepository _takeLeaveTypeRepository;
    public TakeLeaveTypeController(ITakeLeaveTypeRepository takeLeaveTypeRepository)
    {
        _takeLeaveTypeRepository = takeLeaveTypeRepository;
    }

    /// <summary>
    /// 取得 假別
    /// </summary>
    /// <returns>查詢結果</returns>
    [HttpGet]
    public IActionResult Get()
    {
        Expression<Func<TakeLeaveType, bool>> condition = item => true;

        var takeLeaveType = _takeLeaveTypeRepository.GetByCondition(condition);

        return Ok(takeLeaveType ?? Enumerable.Empty<TakeLeaveType>());
    }
}
