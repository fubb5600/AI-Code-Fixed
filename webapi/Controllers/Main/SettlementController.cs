using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using webapi.Filters;
using webapi.Interface.Repository;
using webapi.Models;
using webapi.ViewModels;

namespace webapi.Controllers.Main;

[ApiController]
[Route("api/Main/[controller]")]
public class SettlementController : ControllerBase
{
    private readonly ISettlementRepository _settlementRepository;
    private readonly IMapper _mapper;

    public SettlementController(ISettlementRepository settlementRepository, IMapper mapper)
    {
        _settlementRepository = settlementRepository;
        _mapper = mapper;
    }


    /// <summary>
    /// 新增 特休轉薪資
    /// </summary>
    /// <param name="request">特休轉薪資模型</param>
    /// <returns>新增結果</returns>
    [HttpPost]
    [AuthFilterAttribute(powerId: 19)]
    public IActionResult Post([FromBody] SettlementViewModel request)
    {
        try
        {
            if (request.Id == 0)
            {
                Settlement settlement = _mapper.Map<Settlement>(request);

                _settlementRepository.Add(settlement);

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
    /// 刪除 特休轉薪資
    /// </summary>
    /// <param name="request">特休轉薪資Id</param> 
    /// <returns>刪除結果</returns>
    [HttpDelete]
    [AuthFilterAttribute(powerId: 19)]
    public IActionResult Delete(DeleteViewModel request)
    {
        if (request.Id.Count > 0)
        {
            foreach (int id in request.Id)
            {
                var settlement = _settlementRepository.GetById(id);

                if (settlement == null)
                {
                    return NotFound("沒有該筆資料");
                }

                _settlementRepository.Delete(settlement);
            }

            return Ok("刪除成功");
        }

        return BadRequest();
    }
}
