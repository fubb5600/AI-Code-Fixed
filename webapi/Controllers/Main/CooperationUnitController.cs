using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;
using webapi.Interface.Repository;
using webapi.Models;

namespace webapi.Controllers.Main;


[ApiController]
[Route("api/Main/[controller]")]
public class CooperationUnitController : ControllerBase
{
    private readonly ICooperationUnitRepository _cooperationUnitRepository;

    public CooperationUnitController(ICooperationUnitRepository cooperationUnitRepository)
    {
        _cooperationUnitRepository = cooperationUnitRepository;
    }

    /// <summary>
    /// 取得 合作夥伴
    /// </summary>
    /// <returns>查詢結果</returns>
    [HttpGet]
    public IActionResult Get()
    {
        Expression<Func<CooperationUnit, bool>> condition = item => true;

        var cooperationUnit = _cooperationUnitRepository.GetByCondition(condition);

        return Ok(cooperationUnit ?? Enumerable.Empty<CooperationUnit>());
    }

}
