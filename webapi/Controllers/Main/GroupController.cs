using Microsoft.AspNetCore.Mvc;
using webapi.DTOs;
using webapi.Interface.Repository;
using webapi.Models;
using webapi.Services;

namespace webapi.Controllers.Main;

[ApiController]
[Route("api/Main/[controller]")]
public class GroupController : ControllerBase
{
    private readonly IGroupRepository _groupRepository;

    public GroupController(IGroupRepository groupRepository)
    {
        _groupRepository = groupRepository;
    }

    /// <summary>
    /// 取得 群組
    /// </summary>
    /// <returns>查詢結果</returns>
    [HttpGet]
    public IActionResult Get()
    {
        var group = _groupRepository.GetByCondition(item => true);

        return Ok(group ?? Enumerable.Empty<Group>());
    }
}
