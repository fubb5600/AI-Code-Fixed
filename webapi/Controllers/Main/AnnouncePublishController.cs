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
public class AnnouncePublishController : ControllerBase
{
    private readonly IAnnouncePublishRepository _announcePublishRepository;
    private readonly IMapper _mapper;

    public AnnouncePublishController(IAnnouncePublishRepository announcePublishRepository, IMapper mapper)
    {
        _announcePublishRepository = announcePublishRepository;
        _mapper = mapper;
    }

    /// <summary>
    /// 取得 公告發布
    /// </summary>
    /// <param name="KeyWords">關鍵字</param> 
    /// <returns>查詢結果</returns>
    [HttpGet]
    public IActionResult Get([FromQuery] AnnouncePublishQueryViewModel query)
    {
        Expression<Func<AnnouncePublish, bool>> condition = item => true;

        if (!string.IsNullOrEmpty(query.KeyWords))
        {
            condition = item => EF.Functions.Like(item.Subject, $"%{query.KeyWords}%");
        }

        var announcePublish = _announcePublishRepository.GetByCondition(condition);

        return Ok(announcePublish ?? Enumerable.Empty<AnnouncePublish>());
    }

    /// <summary>
    /// 新增 公告發布
    /// </summary>
    /// <param name="request">公告發布模型</param>
    /// <returns>新增結果</returns>
    [HttpPost]
    public IActionResult Post([FromBody] AnnouncePublishViewModel request)
    {
        try
        {
            if (request.Id == 0)
            {
                AnnouncePublish announcePublish = _mapper.Map<AnnouncePublish>(request);
                announcePublish.AnnounceDate = DateTime.Now;

                _announcePublishRepository.Add(announcePublish);

                return StatusCode(201, announcePublish.Id);
            }
            else { return BadRequest(); }
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// 更新 公告發布
    /// </summary>
    /// <param name="request">公告發布模型</param>
    /// <returns>更新結果</returns>
    [HttpPut]
    public IActionResult Put([FromBody] AnnouncePublishViewModel request)
    {
        try
        {
            if (request.Id > 0)
            {
                AnnouncePublish announcePublish = _mapper.Map<AnnouncePublish>(request);

                _announcePublishRepository.Update(announcePublish);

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
    /// 刪除 公告發布
    /// </summary>
    /// <param name="Id">公告發布Id</param> 
    /// <returns>刪除結果</returns>
    [HttpDelete]
    public IActionResult Delete(int Id)
    {
        var announcePublish = _announcePublishRepository.GetById(Id);

        if (announcePublish == null)
        {
            return NotFound("沒有該筆資料");
        }

        _announcePublishRepository.Delete(announcePublish);

        return Ok("刪除成功");
    }   
}
