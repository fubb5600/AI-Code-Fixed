using AutoMapper;
using LinqKit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using webapi.DTOs;
using webapi.Filters;
using webapi.Interface.Repository;
using webapi.Models;
using webapi.Services;
using webapi.ViewModels;

namespace webapi.Controllers.Main;

[ApiController]
[Route("api/Main/[controller]")]
public class ProjectManagementController : ControllerBase
{
    private readonly TokenService _tokenService;
    private readonly IProjectManagementRepository _projectManagementRepository;
    private readonly IFeeApplyApprovalRepository _feeApplyApprovalRepository;
    private readonly IMapper _mapper;

    public ProjectManagementController(TokenService tokenService, IProjectManagementRepository projectManagementRepository, IFeeApplyApprovalRepository feeApplyApprovalRepository, IMapper mapper)
    {
        _tokenService = tokenService;
        _projectManagementRepository = projectManagementRepository;
        _feeApplyApprovalRepository = feeApplyApprovalRepository;
        _mapper = mapper;
    }

    /// <summary>
    /// 取得 專案名稱
    /// </summary>
    /// <param name="DateS">時間範圍(起)</param> 
    /// <param name="DateE">時間範圍(迄)</param> 
    /// <param name="UseCount">使用次數(以下)</param> 
    /// <param name="KeyWords">關鍵字</param> 
    /// <returns>查詢結果</returns>
    [HttpGet]
    public IActionResult Get([FromQuery] ProjectManagementQueryViewModel query)
    {
        Expression<Func<ProjectManagement, bool>> condition = item => true;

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
            var groupByProject = _feeApplyApprovalRepository.GetByCondition(item => true)
                .GroupBy(pro => pro.ProjectManagementId)
                .Select(group => new
                {
                    Project = group,
                    Count = group.Count()
                });

            groupByProject = groupByProject.Where(t => t.Count <= query.UseCount).ToList();

            if (groupByProject != null)
            {
                foreach (var loc in groupByProject)
                {
                    condition = condition.And(item => loc.Project.ToString() == item.ProjectName);
                }
            }
        }

        var projectManagement = _projectManagementRepository.GetByCondition(condition);

        return Ok(projectManagement ?? Enumerable.Empty<ProjectManagement>());
    }

    /// <summary>
    /// 新增 專案名稱
    /// </summary>
    /// <param name="request">專案名稱模型</param>
    /// <returns>新增結果</returns>
    [HttpPost]
    [AuthFilterAttribute(powerId: 63)]
    public IActionResult Post([FromBody] ProjectManagementViewModel request)
    {
        try
        {
            if (request.Id == 0)
            {
                UserDTO userDTO = _tokenService.GetUser(User);

                ProjectManagement projectManagement = _mapper.Map<ProjectManagement>(request);
                projectManagement.UserInfoId = userDTO.UserInfoId;

                _projectManagementRepository.Add(projectManagement);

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
    /// 更新 專案名稱
    /// </summary>
    /// <param name="request">專案名稱模型</param>
    /// <returns>更新結果</returns>
    [HttpPut]
    [AuthFilterAttribute(powerId: 64)]
    public IActionResult Put([FromBody] ProjectManagementViewModel request)
    {
        try
        {
            if (request.Id > 0)
            {
                UserDTO userDTO = _tokenService.GetUser(User);

                var projectManagement = _projectManagementRepository.GetById(request.Id);

                if (projectManagement == null)
                {
                    return NotFound("沒有該筆資料");
                }

                projectManagement.UserInfoId = userDTO.UserInfoId;
                projectManagement.ProjectName = request.ProjectName;
                projectManagement.Memo = request.Memo;

                _projectManagementRepository.Update(projectManagement);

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
    /// 刪除 專案名稱
    /// </summary>
    /// <param name="request">專案名稱Id</param> 
    /// <returns>刪除結果</returns>
    [HttpDelete]
    [AuthFilterAttribute(powerId: 65)]
    public IActionResult Delete(DeleteViewModel request)
    {
        if (request.Id.Count > 0)
        {
            foreach (int id in request.Id)
            {
                var projectManagement = _projectManagementRepository.GetById(id);

                if (projectManagement == null)
                {
                    return NotFound("沒有該筆資料");
                }

                _projectManagementRepository.Delete(projectManagement);
            }

            return Ok("刪除成功");
        }

        return BadRequest();
    }
}
