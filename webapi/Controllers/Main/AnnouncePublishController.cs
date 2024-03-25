using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using webapi.Filters;
using webapi.Interface.Repository;
using webapi.Models;
using webapi.ViewModels;

namespace webapi.Controllers.Main;

[ApiController]
[Route("api/Main/[controller]")]
public class AnnouncePublishController : ControllerBase
{
    private readonly IAnnouncePublishRepository _announcePublishRepository;
    private readonly IAnnouncePublishFileRepository _announcePublishFileRepository;
    private readonly IWebHostEnvironment _webHostEnvironment;
    private readonly IMapper _mapper;

    public AnnouncePublishController(IAnnouncePublishRepository announcePublishRepository, IAnnouncePublishFileRepository announcePublishFileRepository, IWebHostEnvironment webHostEnvironment, IMapper mapper)
    {
        _announcePublishRepository = announcePublishRepository;
        _announcePublishFileRepository = announcePublishFileRepository;
        _webHostEnvironment = webHostEnvironment;
        _mapper = mapper;
    }

    /// <summary>
    /// 取得 公告發布
    /// </summary>
    /// <param name="KeyWords">關鍵字</param> 
    /// <returns>查詢結果</returns>
    [HttpGet]
    public IActionResult Get([FromQuery] string? KeyWords)
    {
        Expression<Func<AnnouncePublish, bool>> condition = item => true;

        if (!string.IsNullOrEmpty(KeyWords))
        {
            condition = item => EF.Functions.Like(item.Subject, $"%{KeyWords}%");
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
    [AuthFilterAttribute(powerId: 48)]
    public IActionResult Post([FromBody] AnnouncePublishViewModel request)
    {
        try
        {
            if (request.Id == 0)
            {
                AnnouncePublish announcePublish = _mapper.Map<AnnouncePublish>(request);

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
    [AuthFilterAttribute(powerId: 49)]
    public IActionResult Put([FromBody] AnnouncePublishViewModel request)
    {
        try
        {
            if (request.Id > 0)
            {
                var announcePublish = _announcePublishRepository.GetById(request.Id);

                if (announcePublish == null)
                {
                    return NotFound("沒有該筆資料");
                }

                announcePublish.Subject = request.Subject;
                announcePublish.PublishContent = request.PublishContent;
                announcePublish.ExpirDate =request.ExpirDate;
                announcePublish.AnnounceDate = DateTime.Now;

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
    /// <param name="request">公告發布Id</param> 
    /// <returns>刪除結果</returns>
    [HttpDelete]
    [AuthFilterAttribute(powerId: 50)]
    public IActionResult Delete(DeleteViewModel request)
    {
        if (request.Id.Count > 0)
        {
            foreach (int id in request.Id)
            { 
                var announcePublish = _announcePublishRepository.GetById(id);

                if (announcePublish == null)
                {
                    return NotFound("沒有該筆資料");
                }

                var announcePublishFile = _announcePublishFileRepository.GetByCondition(item => item.AnnouncePublishId == id);
                if (announcePublishFile != null)
                {
                    foreach (var file in announcePublishFile)
                    {
                        string fileFolder = Path.Combine(_webHostEnvironment.WebRootPath, "AnnouncePublishFiles", file.AnnouncePublishId.ToString());

                        if (Directory.Exists(fileFolder))
                        {
                            Directory.Delete(fileFolder, true);
                        }

                        _announcePublishFileRepository.Delete(file);
                    }                   
                }

                _announcePublishRepository.Delete(announcePublish);
            }

            return Ok("刪除成功");
        }

        return BadRequest();
    } 
}
