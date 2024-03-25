using AutoMapper;
using LinqKit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using webapi.DTOs;
using webapi.Filters;
using webapi.Interface.Repository;
using webapi.Models;
using webapi.Repository;
using webapi.Services;
using webapi.ViewModels;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory;

namespace webapi.Controllers.Main;


[ApiController]
[Route("api/Main/[controller]")]
public class FieldLocationController : ControllerBase
{
    private readonly TokenService _tokenService;
    private readonly IFieldLocationRepository _fieldLocationRepository;
    private readonly IFieldWorkRepository _fieldWorkReponsitory;
    private readonly IMapper _mapper;

    public FieldLocationController(TokenService tokenService, IFieldLocationRepository fieldLocationRepository, IFieldWorkRepository fieldWorkReponsitory, IMapper mapper)
    {
        _tokenService = tokenService;
        _fieldLocationRepository = fieldLocationRepository;
        _fieldWorkReponsitory = fieldWorkReponsitory;
        _mapper = mapper;
    }

    /// <summary>
    /// 取得 外勤地點
    /// </summary>
    /// <param name="DateS">時間範圍(起)</param> 
    /// <param name="DateE">時間範圍(迄)</param> 
    /// <param name="UseCount">使用次數(以下)</param> 
    /// <param name="KeyWords">關鍵字</param> 
    /// <returns>查詢結果</returns>
    [HttpGet]
    public IActionResult Get([FromQuery]  FieldLocationQueryViewModel query)
    {
        Expression<Func<FieldLocation, bool>> condition = item => true;

        if (query.DateS.HasValue)
        {
            condition = condition.And(item => item.CreateDate >= query.DateS.Value);
        }
        if (query.DateE.HasValue)
        {
            condition = condition.And(item => item.CreateDate < query.DateE.Value.AddDays(1));
        }
        if (!string.IsNullOrEmpty(query.KeyWords))
        {
            condition = item => EF.Functions.Like(item.UserInfo!.EnglishName, $"%{query.KeyWords}%");
        }
        if (query.UseCount > 0)
        {
            var groupByLocation = _fieldWorkReponsitory.GetByCondition(item => true)
                .GroupBy(loc => loc.FieldLocationId)
                .Select(group => new
                {
                    Location = group,
                    Count = group.Count()
                }) ;

            groupByLocation = groupByLocation.Where(t => t.Count <= query.UseCount).ToList();

            if (groupByLocation != null)
            {
                foreach (var loc in groupByLocation)
                {
                    condition = condition.And(item => loc.Location.ToString() == item.Location);
                }
            }                     
        }

        var fieldLocation = _fieldLocationRepository.GetByCondition(condition);

        return Ok(fieldLocation ?? Enumerable.Empty<FieldLocation>());
    }

    /// <summary>
    /// 新增 外勤地點
    /// </summary>
    /// <param name="request">外勤地點模型</param>
    /// <returns>新增結果</returns>
    [HttpPost]
    [AuthFilterAttribute(powerId: 59)]
    public IActionResult Post([FromBody] FieldLocationViewModel request)
    {
        try
        {
            if (request.Id == 0)
            {
                UserDTO userDTO = _tokenService.GetUser(User);

                FieldLocation fieldLocation = _mapper.Map<FieldLocation>(request);
                fieldLocation.UserInfoId = userDTO.UserInfoId;

                _fieldLocationRepository.Add(fieldLocation);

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
    /// 更新 外勤地點
    /// </summary>
    /// <param name="request">外勤地點模型</param>
    /// <returns>更新結果</returns>
    [HttpPut]
    [AuthFilterAttribute(powerId: 60)]
    public IActionResult Put([FromBody] FieldLocationViewModel request)
    {
        try
        {
            if (request.Id > 0)
            {
                UserDTO userDTO = _tokenService.GetUser(User);

                var fieldLocation = _fieldLocationRepository.GetById(request.Id);

                if (fieldLocation == null)
                {
                    return NotFound("沒有該筆資料");
                }

                fieldLocation.UserInfoId = userDTO.UserInfoId;
                fieldLocation.Location = request.Location;
                fieldLocation.Status = request.Status == "true" ? true : false;
                fieldLocation.Memo = request.Memo;

                _fieldLocationRepository.Update(fieldLocation);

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
    /// 刪除 外勤地點
    /// </summary>
    /// <param name="request">外勤地點Id</param> 
    /// <returns>刪除結果</returns>
    [HttpDelete]
    [AuthFilterAttribute(powerId: 61)]
    public IActionResult Delete(DeleteViewModel request)
    {
        if (request.Id.Count > 0)
        {
            foreach (int id in request.Id)
            {
                var fieldLocation = _fieldLocationRepository.GetById(id);

                if (fieldLocation == null)
                {
                    return NotFound("沒有該筆資料");
                }

                _fieldLocationRepository.Delete(fieldLocation);
            }

            return Ok("刪除成功");
        }

        return BadRequest();
    }
}
