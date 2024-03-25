using AutoMapper;
using Microsoft.AspNetCore.Mvc;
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
public class AuthorityController : ControllerBase
{
    private readonly TokenService _tokenService;
    private readonly IAuthorityRepository _authorityRepository;

    public AuthorityController(TokenService tokenService, IAuthorityRepository authorityRepository)
    {
        _tokenService = tokenService;
        _authorityRepository = authorityRepository;
    }

    /// <summary>
    /// 取得 使用者權限
    /// </summary>
    /// <returns>查詢結果</returns>
    [HttpGet("GetByUser")]
    public IActionResult GetByUser()
    {
        UserDTO userDTO = _tokenService.GetUser(User);

        var authority = _authorityRepository.GetByCondition(item => item.GroupId == userDTO.GroupId);

        var auth = new AuthViewModel
        {
            UserInfoId = userDTO.UserInfoId,
            GroupId = userDTO.GroupId,
            AuthList = authority.Select(t => t.PageFunctionID).ToList()
        };
        
        return Ok(auth);
    }

    /// <summary>
    /// 取得 角色頁面權限
    /// </summary>
    /// <returns>查詢結果</returns>
    [HttpGet]
    public IActionResult Get([FromQuery] AuthorityQueryViewModel query)
    {
        var authority = _authorityRepository.GetByCondition(item => item.GroupId == query.GroupId);

        var auth = new AuthorityViewModel
        {
            GroupId = query.GroupId,
            AuthList = authority.Select(t => t.PageFunctionID).ToList()
        };

        return Ok(auth);
    }

    /// <summary>
    /// 新增 角色頁面權限
    /// </summary>
    /// <param name="request">角色頁面權限模型</param>
    /// <returns>新增結果</returns>
    [HttpPost]
    //[AuthFilterAttribute(powerId: 58)]
    public IActionResult Post([FromBody] AuthorityViewModel request)
    {
        try
        {
            if (request.GroupId > 0)
            {
                var authList = new List<Authority>();

                foreach (var auth in request.AuthList)
                {
                    var eventCalendarWithPeople = new Authority
                    {
                        GroupId = request.GroupId,
                        PageFunctionID = auth
                    };

                    authList.Add(eventCalendarWithPeople);
                }

                _authorityRepository.AddRange(authList);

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
    /// 刪除 角色頁面權限
    /// </summary>
    /// <param name="request">GroupId</param> 
    /// <returns>刪除結果</returns>
    [HttpDelete]
    //[AuthFilterAttribute(powerId: 58)]
    public IActionResult Delete(DeleteViewModel request)
    {
        if (request.Id.Count > 0)
        {
            foreach (int id in request.Id)
            {
                var authority = _authorityRepository.GetByCondition(item => item.GroupId == id);

                if (authority == null)
                {
                    return NotFound("沒有該筆資料");
                }

                foreach (var group in authority)
                {
                    _authorityRepository.Delete(group);
                }
            }

            return Ok("刪除成功");
        }

        return BadRequest();
    }
}
