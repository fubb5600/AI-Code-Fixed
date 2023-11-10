using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;
using webapi.Interface.Repository;
using webapi.Models;
using webapi.ViewModels;

namespace webapi.Controllers.Main;

[ApiController]
[Route("api/Main/[controller]")]
public class TakeLeaveDaysRuleController : ControllerBase
{
    private readonly ITakeLeaveDaysRuleRepository  _takeLeaveDaysRuleRepository;
    private readonly IMapper _mapper;

    public TakeLeaveDaysRuleController(ITakeLeaveDaysRuleRepository takeLeaveDaysRuleRepository, IMapper mapper)
    {
        _takeLeaveDaysRuleRepository = takeLeaveDaysRuleRepository;
        _mapper = mapper;
    }

    /// <summary>
    /// 取得 假別規則資訊
    /// </summary>
    /// <returns>查詢結果</returns>
    [HttpGet]
    public IActionResult Get()
    {
        Expression<Func<TakeLeaveDaysRule, bool>> condition = item => true;

        var leaveDaysRule = _takeLeaveDaysRuleRepository.GetByCondition(condition);

        return Ok(leaveDaysRule ?? Enumerable.Empty<TakeLeaveDaysRule>());
    }

    /// <summary>
    /// 新增 假別規則資訊
    /// </summary>
    /// <param name="request">假別規則資訊模型</param>
    /// <returns>新增結果</returns>
    [HttpPost]
    public IActionResult Post([FromBody] TakeLeaveDaysRuleViewModel request)
    {
        try
        {
            if (request.Id == 0)
            {
                TakeLeaveDaysRule leaveDaysRule = _mapper.Map<TakeLeaveDaysRule>(request);
                leaveDaysRule.EditDate = DateTime.Now;
                _takeLeaveDaysRuleRepository.Add(leaveDaysRule);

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
    /// 更新 假別規則資訊
    /// </summary>
    /// <param name="request">假別規則資訊模型</param>
    /// <returns>更新結果</returns>
    [HttpPut]
    public IActionResult Put([FromBody] TakeLeaveDaysRuleViewModel request)
    {
        try
        {
            if (request.Id > 0)
            {
                TakeLeaveDaysRule leaveDaysRule = _mapper.Map<TakeLeaveDaysRule>(request);
                leaveDaysRule.EditDate = DateTime.Now;
                _takeLeaveDaysRuleRepository.Update(leaveDaysRule);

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
    /// 刪除 假別規則資訊
    /// </summary>
    /// <param name="Id">假別規則Id</param> 
    /// <returns>刪除結果</returns>
    [HttpDelete]
    public IActionResult Delete(int Id)
    {
        var leaveDaysRule = _takeLeaveDaysRuleRepository.GetById(Id);

        if (leaveDaysRule == null)
        {
            return NotFound("沒有該筆資料");
        }

        _takeLeaveDaysRuleRepository.Delete(leaveDaysRule);

        return Ok("刪除成功");
    }
}
