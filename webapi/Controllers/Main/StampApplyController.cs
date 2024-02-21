using AutoMapper;
using LinqKit;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using webapi.DTOs;
using webapi.Enums;
using webapi.Interface.Repository;
using webapi.Models;
using webapi.Repository;
using webapi.Services;
using webapi.ViewModels;

namespace webapi.Controllers.Main;

[ApiController]
[Route("api/Main/[controller]")]
public class StampApplyController : ControllerBase
{
    private readonly TokenService _tokenService;
    private readonly IStampApplyRepository _stampApplyRepository;
    private readonly IStampTypeRepository _stampTypeRepository;
    private readonly IDocumentTypeRepository _documentTypeRepository;
    private readonly IStampApplyFileRepository _stampApplyFileRepository;
    private readonly IWebHostEnvironment _webHostEnvironment;
    private readonly IMapper _mapper;

    public StampApplyController(TokenService tokenService, IStampApplyRepository stampApplyRepository, IStampTypeRepository stampTypeRepository, IDocumentTypeRepository documentTypeRepository, IStampApplyFileRepository stampApplyFileRepository, IWebHostEnvironment webHostEnvironment, IMapper mapper)
    {
        _tokenService = tokenService;
        _stampApplyRepository = stampApplyRepository;
        _stampTypeRepository = stampTypeRepository;
        _documentTypeRepository = documentTypeRepository;
        _stampApplyFileRepository = stampApplyFileRepository;
        _webHostEnvironment = webHostEnvironment;
       _mapper = mapper;
    }


    /// <summary>
    /// 取得 用印申請
    /// </summary>
    /// <param name="UserInfoId">使用者主Key</param> 
    /// <param name="DateS">登綠時間(起)</param> 
    /// <param name="DateE">登綠時間(迄)</param> 
    /// <param name="StampTypeId">用印類別</param> 
    /// <param name="KeyWords">關鍵字</param> 
    /// <returns>查詢結果</returns>
    [HttpGet]
    public IActionResult Get([FromQuery] StampApplyQueryViewModel query)
    {
        Expression<Func<StampApply, bool>> condition = item => true;

        if (query.UserInfoId > 0)
        {
            condition = condition.And(item => item.UserInfoId == query.UserInfoId);
        }
        if (query.DateS.HasValue)
        {
            condition = condition.And(item => item.CreateDate >= query.DateS.Value);
        }
        if (query.DateE.HasValue)
        {
            condition = condition.And(item => item.CreateDate < query.DateE.Value.AddDays(1));
        }
        if (query.StampTypeId > 0)
        {
            condition = condition.And(item => (int)item.StampType!.Id == query.StampTypeId);
        }
        if (!string.IsNullOrEmpty(query.KeyWords))
        {
            condition = item => EF.Functions.Like(item.Description, $"%{query.KeyWords}%");
        }

        var stampApply = _stampApplyRepository.GetByCondition(condition);

        return Ok(stampApply ?? Enumerable.Empty<StampApply>());
    }

    /// <summary>
    /// 取得 用印類別
    /// </summary>
    /// <returns>查詢結果</returns>
    [HttpGet("GetStampType")]
    public IActionResult GetStampType()
    {
        var stampType = _stampTypeRepository.GetByCondition(item => true);

        return Ok(stampType ?? Enumerable.Empty<StampType>());
    }

    /// <summary>
    /// 取得 用印文書類別
    /// </summary>
    /// <returns>查詢結果</returns>
    [HttpGet("GetDocumentType")]
    public IActionResult GetDocumentType()
    {
        var documentType = _documentTypeRepository.GetByCondition(item => true);

        return Ok(documentType ?? Enumerable.Empty<DocumentType>());
    }

    /// <summary>
    /// 新增 用印申請
    /// </summary>
    /// <param name="request">用印申請模型</param>
    /// <returns>新增結果</returns>
    [HttpPost]
    public IActionResult Post([FromBody] StampApplyViewModel request)
    {
        try
        {
            if (request.Id == 0)
            {
                UserDTO userDTO = _tokenService.GetUser(User);

                StampApply stampApply = _mapper.Map<StampApply>(request);
                stampApply.UserInfoId = userDTO.UserInfoId;

                _stampApplyRepository.Add(stampApply);

                return StatusCode(201, stampApply.Id);
            }
            else { return BadRequest(); }
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// 更新 用印申請
    /// </summary>
    /// <param name="request">用印申請模型</param>
    /// <returns>更新結果</returns>
    [HttpPut]
    public IActionResult Put([FromBody] StampApplyViewModel request)
    {
        try
        {
            if (request.Id > 0)
            {
                UserDTO userDTO = _tokenService.GetUser(User);

                var stampApply = _stampApplyRepository.GetById(request.Id);

                if (stampApply == null)
                {
                    return NotFound("沒有該筆資料");
                }

                stampApply.UserInfoId = userDTO.UserInfoId;
                stampApply.IssueNumber = request.IssueNumber;
                stampApply.Description = request.Description;
                stampApply.CooperationUnitId = request.CooperationUnitId;
                stampApply.DocumentCategoryOther = request.DocumentCategoryOther;
                stampApply.StampDate = request.StampDate;
                stampApply.DocumentTypeId = request.DocumentTypeId;
                stampApply.StampTypeId = (StampEnum)request.StampTypeId;

                _stampApplyRepository.Update(stampApply);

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
    /// 更新 簽核狀態
    /// </summary>
    /// <param name="request">簽核狀態模型</param>
    /// <returns>更新結果</returns>
    [HttpPut("GetApproval")]
    public IActionResult Put([FromBody] ApprovalStatusViewModel request)
    {
        try
        {
            if (request.Id > 0)
            {
                UserDTO userDTO = _tokenService.GetUser(User);

                var stampApply = _stampApplyRepository.GetById(request.Id);

                if (stampApply == null)
                {
                    return NotFound("沒有該筆資料");
                }

                stampApply.ApprovalPersonId = userDTO.UserInfoId;
                stampApply.ApprovalContent = request.ApprovalContent;
                stampApply.ApprovalStatus = request.ApprovalStatus;
                stampApply.ApprovalDate = DateTime.Now;


                _stampApplyRepository.Update(stampApply);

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
    /// 刪除 用印申請
    /// </summary>
    /// <param name="request">用印申請Id</param> 
    /// <returns>刪除結果</returns>
    [HttpDelete]
    public IActionResult Delete(DeleteViewModel request)
    {
        if (request.Id.Count > 0)
        {
            foreach (int id in request.Id)
            {
                var stampApply = _stampApplyRepository.GetById(id);

                if (stampApply == null)
                {
                    return NotFound("沒有該筆資料");
                }

                var stampApplyFile = _stampApplyFileRepository.GetByCondition(item => item.StampApplyId == id);
                if (stampApplyFile != null)
                {
                    foreach (var file in stampApplyFile)
                    {
                        string fileFolder = Path.Combine(_webHostEnvironment.WebRootPath, "StampApplyFiles", file.StampApplyId.ToString());

                        if (Directory.Exists(fileFolder))
                        {
                            Directory.Delete(fileFolder, true);
                        }

                        _stampApplyFileRepository.Delete(file);
                    }
                }

                _stampApplyRepository.Delete(stampApply);
            }

            return Ok("刪除成功");
        }

        return BadRequest();
    }
}
