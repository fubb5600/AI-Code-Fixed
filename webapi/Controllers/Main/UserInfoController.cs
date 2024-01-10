using AutoMapper;
using Azure.Core;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics.Contracts;
using System.Linq.Expressions;
using webapi.Interface.Repository;
using webapi.Models;
using webapi.ViewModels;

namespace webapi.Controllers.Main;

[ApiController]
[Route("api/Main/[controller]")]
public class UserInfoController : ControllerBase
{
    private readonly IUserInfoRepository _userInfoRepository;
    private readonly IMapper _mapper;

    public UserInfoController(IUserInfoRepository userInfoRepository, IMapper mapper)
    {
        _userInfoRepository = userInfoRepository;
        _mapper = mapper;
    }


    /// <summary>
    /// 取得 使用者資訊
    /// </summary>
    /// <returns>查詢結果</returns>
    [HttpGet]
    [ProducesResponseType(typeof(UserInfo), 200)]
    public IActionResult Get()
    {
        Expression<Func<UserInfo, bool>> condition = item => item.Account != null;

        var userInfo = _userInfoRepository.GetByCondition(condition);

        return Ok(userInfo ?? Enumerable.Empty<UserInfo>());
    }

    /// <summary>
    /// 取得 使用者資訊
    /// </summary>
    /// <param name="UserName">使用者</param> 
    /// <param name="Id">使用者主Key</param> 
    /// <returns>查詢結果</returns>
    [HttpGet("GetByUser")]
    public IActionResult GetByUser(string? UserName, int Id)
    {
        Expression<Func<UserInfo, bool>> condition = item => true;

        if (!string.IsNullOrEmpty(UserName))
        {
            condition = item => item.EnglishName == UserName;
        }
        else if (Id > 0)
        {
            condition = item => item.Id == Id;
        }
        else
        {
            condition = item => item.Account != null;
        }

        var userInfo = _userInfoRepository.GetByCondition(condition);

        return Ok(userInfo ?? Enumerable.Empty<UserInfo>());
    }

    /// <summary>
    /// 新增 使用者資訊
    /// </summary>
    /// <param name="request">使用者資訊模型</param>
    /// <returns>新增結果</returns>
    [HttpPost]
    public IActionResult Post([FromBody] UserInfoViewModel request)
    {
        try
        {
            if (request.Id == 0)
            {
                UserInfo userInfo = _mapper.Map<UserInfo>(request);
                _userInfoRepository.Add(userInfo);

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
    /// 更新 使用者資訊
    /// </summary>
    /// <param name="request">使用者資訊模型</param>
    /// <returns>更新結果</returns>
    [HttpPut]
    public IActionResult Put([FromBody] UserInfoViewModel request)
    {
        try
        {
            if (request.Id > 0)
            {
                UserInfo user = _mapper.Map<UserInfo>(request);
                _userInfoRepository.Update(user);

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
    /// 刪除 使用者資訊
    /// </summary>
    /// <param name="request">使用者Id</param> 
    /// <returns>刪除結果</returns>
    [HttpDelete]
    public IActionResult Delete(DeleteViewModel request)
    {
        if (request.Id.Count > 0)
        {
            foreach (int id in request.Id)
            {
                var userInfo = _userInfoRepository.GetById(id);

                if (userInfo == null)
                {
                    return NotFound("沒有該筆資料");
                }

                _userInfoRepository.Delete(userInfo); 
            }

            return Ok("刪除成功");
        }

        return BadRequest();
    }

   
}
