using AutoMapper;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using webapi.DTOs;
using webapi.Filters;
using webapi.Interface.Repository;
using webapi.Models;
using webapi.Services;
using webapi.ViewModels;
using static Microsoft.Extensions.Logging.EventSource.LoggingEventSource;

namespace webapi.Controllers.Main;

[ApiController]
[Route("api/Main/[controller]")]
public class UserInfoController : ControllerBase
{
    private readonly TokenService _tokenService;
    private readonly IUserInfoRepository _userInfoRepository;
    private readonly IMapper _mapper;

    public UserInfoController(TokenService tokenService, IUserInfoRepository userInfoRepository, IMapper mapper)
    {
        _tokenService = tokenService;
        _userInfoRepository = userInfoRepository;
        _mapper = mapper;      
    }


    /// <summary>
    /// 取得 使用者資訊
    /// </summary>
    /// <returns>查詢結果</returns>
    [HttpGet]
    [ProducesResponseType(typeof(UserInfo), 200)]
    public IActionResult Get([FromQuery] UserInfoQueryViewModel query)
    {
        Expression<Func<UserInfo, bool>> condition = item => true;

        if (query.Id > 0)
        {
            condition = item => item.Id == query.Id;
        }
        if (!string.IsNullOrEmpty(query.UserName))
        {
            condition = item => item.EnglishName == query.UserName;
        }

        var userInfo = _userInfoRepository.GetByCondition(condition);

        return Ok(userInfo ?? Enumerable.Empty<UserInfo>());
    }

    /// <summary>
    /// 取得 使用者資訊
    /// </summary>
    /// <returns>查詢結果</returns>
    [HttpGet("GetByUser")]
    public IActionResult GetByUser()
    {
        UserDTO userDTO = _tokenService.GetUser(User);

        var userInfo = _userInfoRepository.GetByCondition(item => item.Id == userDTO.UserInfoId).FirstOrDefault();

        return Ok(userInfo);
    }

    /// <summary>
    /// 新增 使用者資訊
    /// </summary>
    /// <param name="request">使用者資訊模型</param>
    /// <returns>新增結果</returns>
    [HttpPost]
    [AuthFilterAttribute(powerId: 1)]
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
    [AuthFilterAttribute(powerId: 2)]
    public IActionResult Put([FromBody] UserInfoViewModel request)
    {
        try
        {
            if (request.Id > 0)
            {
                var userInfo = _userInfoRepository.GetById(request.Id);

                if (userInfo == null)
                {
                    return NotFound("沒有該筆資料");
                }
               
                userInfo.UserName = request.UserName;
                userInfo.EnglishName = request.EnglishName;                
                userInfo.Password = request.Password;
                userInfo.Status = request.Status;
                userInfo.EditDate = DateTime.Now;
                userInfo.GroupId = request.GroupId;
                userInfo.OnBoardDate = request.OnBoardDate;
                userInfo.CompanyId = request.CompanyId;
                //userInfo.Account = request.Account;
                _userInfoRepository.Update(userInfo);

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
    [AuthFilterAttribute(powerId: 3)]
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
