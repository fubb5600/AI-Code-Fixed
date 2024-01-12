using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using webapi.Interface.Repository;
using webapi.Models;
using webapi.ViewModels;

namespace webapi.Controllers.Main;


[ApiController]
[Route("api/Main/[controller]")]
public class CooperationUnitController : ControllerBase
{
    private readonly ICooperationUnitRepository _cooperationUnitRepository;
    private readonly IMapper _mapper;

    public CooperationUnitController(ICooperationUnitRepository cooperationUnitRepository, IMapper mapper)
    {
        _cooperationUnitRepository = cooperationUnitRepository;
        _mapper = mapper;
    }

    /// <summary>
    /// 取得 合作單位
    /// </summary>
    /// <param name="KeyWords">關鍵字</param> 
    /// <returns>查詢結果</returns>
    [HttpGet]
    public IActionResult Get(string? KeyWords)
    {
        Expression<Func<CooperationUnit, bool>> condition = item => true;

        if (!string.IsNullOrEmpty(KeyWords))
        {
            condition = item => EF.Functions.Like(item.UnitName, $"%{KeyWords}%");
        }

        var cooperationUnit = _cooperationUnitRepository.GetByCondition(condition);

        return Ok(cooperationUnit ?? Enumerable.Empty<CooperationUnit>());
    }

    /// <summary>
    /// 新增 合作單位
    /// </summary>
    /// <param name="request">合作單位模型</param>
    /// <returns>新增結果</returns>
    [HttpPost]
    public IActionResult Post([FromBody] CooperationUnitViewModel request)
    {
        try
        {
            if (request.Id == 0)
            {
                CooperationUnit cooperationUnit = _mapper.Map<CooperationUnit>(request);

                _cooperationUnitRepository.Add(cooperationUnit);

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
    /// 更新 合作單位
    /// </summary>
    /// <param name="request">合作單位模型</param>
    /// <returns>更新結果</returns>
    [HttpPut]
    public IActionResult Put([FromBody] CooperationUnitViewModel request)
    {
        try
        {
            if (request.Id > 0)
            {
                var cooperationUnit = _cooperationUnitRepository.GetById(request.Id);

                if (cooperationUnit == null)
                {
                    return NotFound("沒有該筆資料");
                }

                cooperationUnit.UnitName = request.UnitName;
                cooperationUnit.Status = request.Status == "true" ? true: false;

                _cooperationUnitRepository.Update(cooperationUnit);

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
    /// 刪除 合作單位
    /// </summary>
    /// <param name="request">合作單位Id</param> 
    /// <returns>刪除結果</returns>
    [HttpDelete]
    public IActionResult Delete(DeleteViewModel request)
    {
        if (request.Id.Count > 0)
        {
            foreach (int id in request.Id)
            {
                var cooperationUnit = _cooperationUnitRepository.GetById(id);

                if (cooperationUnit == null)
                {
                    return NotFound("沒有該筆資料");
                }

                _cooperationUnitRepository.Delete(cooperationUnit);
            }

            return Ok("刪除成功");
        }

        return BadRequest();
    }
}
