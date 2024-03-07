using Microsoft.AspNetCore.Mvc;
using webapi.DTOs;
using webapi.Interface.Repository;
using webapi.Models;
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
    /// 取得 使用者頁面權限
    /// </summary>
    /// <returns>查詢結果</returns>
    [HttpGet]
    public IActionResult Get()
    {
        UserDTO userDTO = _tokenService.GetUser(User);

        var authority = _authorityRepository.GetByCondition(item => item.GroupId == userDTO.GroupId);

        var authList = new GroupViewModel
        {
            UserInfoId = userDTO.UserInfoId,
            GroupId = userDTO.GroupId,
            AuthList = new List<int>()  
        };

        foreach (var auth in authority)
        {
            authList.AuthList.Add(auth.Id); 
        }

        return Ok(authList);
    }
}
