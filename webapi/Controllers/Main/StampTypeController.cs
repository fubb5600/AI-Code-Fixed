using AutoMapper;
using Azure.Core;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;
using webapi.DTOs;
using webapi.Filters;
using webapi.Interface.Repository;
using webapi.Models;
using webapi.Repository;
using webapi.Services;
using webapi.ViewModels;

namespace webapi.Controllers.Main;


[ApiController]
[Route("api/Main/[controller]")]
public class StampTypeController : ControllerBase
{
    private readonly TokenService _tokenService;
    private readonly IStampTypeRepository _stampTypeRepository;
    private readonly IStampTypeFileRepository _stampTypeFileRepository;
    private readonly IWebHostEnvironment _webHostEnvironment;
    private readonly IMapper _mapper;

    public StampTypeController(TokenService tokenService, IStampTypeRepository stampTypeRepository, IStampTypeFileRepository stampTypeFileRepository, IWebHostEnvironment webHostEnvironment, IMapper mapper)
    {
        _tokenService = tokenService;
        _stampTypeRepository = stampTypeRepository;
        _stampTypeFileRepository = stampTypeFileRepository;
        _webHostEnvironment = webHostEnvironment;
       _mapper = mapper;
    }

    /// <summary>
    /// 取得 用印類別
    /// </summary>
    /// <returns>查詢結果</returns>
    [HttpGet]
    public IActionResult Get()
    {
        var stampType = _stampTypeRepository.GetByCondition(item => true);

        return Ok(stampType ?? Enumerable.Empty<StampType>());
    }

    /// <summary>
    /// 新增 用印類別
    /// </summary>
    /// <param name="request">用印類別模型</param>
    /// <returns>新增結果</returns>
    [HttpPost]
    [AuthFilterAttribute(powerId: 40)]
    public IActionResult Post([FromBody] StampTypeViewModel request)
    {
        try
        {
            if (request.Id == 0)
            {
                UserDTO userDTO = _tokenService.GetUser(User);

                StampType stampType = _mapper.Map<StampType>(request);
                stampType.UserInfoId = userDTO.UserInfoId;

                _stampTypeRepository.Add(stampType);

                return StatusCode(201, stampType.Id);
            }
            else { return BadRequest(); }
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// 更新 用印類別
    /// </summary>
    /// <param name="request">用印類別模型</param>
    /// <returns>更新結果</returns>
    [HttpPut]
    [AuthFilterAttribute(powerId: 42)]
    public IActionResult Put([FromBody] StampTypeViewModel request)
    {
        try
        {
            if (request.Id > 0)
            {
                UserDTO userDTO = _tokenService.GetUser(User);

                var stampType = _stampTypeRepository.GetById(request.Id);

                if (stampType == null)
                {
                    return NotFound("沒有該筆資料");
                }

                stampType.UserInfoId = userDTO.UserInfoId;
                stampType.TypeName = request.TypeName;
                stampType.Memo = request.Memo;

                _stampTypeRepository.Update(stampType);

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
    /// 刪除 用印類別
    /// </summary>
    /// <param name="request">用印類別Id</param> 
    /// <returns>新增結果</returns>
    [HttpDelete]
    [AuthFilterAttribute(powerId: 44)]
    public IActionResult Delete(DeleteViewModel request)
    {
        if (request.Id.Count > 0)
        {
            foreach (int id in request.Id)
            {
                var stampType = _stampTypeRepository.GetById(id);

                if (stampType == null)
                {
                    return NotFound("沒有該筆資料");
                }

                var stampTypeFile = _stampTypeFileRepository.GetByCondition(item => item.StampTypeId == id);
                if (stampTypeFile != null)
                {
                    foreach (var file in stampTypeFile)
                    {
                        string fileFolder = Path.Combine(_webHostEnvironment.WebRootPath, "StampTypeFiles", file.StampTypeId.ToString());

                        if (Directory.Exists(fileFolder))
                        {
                            Directory.Delete(fileFolder, true);
                        }

                        _stampTypeFileRepository.Delete(file);
                    }
                }

                _stampTypeRepository.Delete(stampType);
            }

            return Ok("刪除成功");
        }

        return BadRequest();
    }
}
