using AutoMapper;
using LinqKit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using webapi.DTOs;
using webapi.Interface.Repository;
using webapi.Models;
using webapi.Services;
using webapi.ViewModels;
using static Microsoft.Extensions.Logging.EventSource.LoggingEventSource;

namespace webapi.Controllers.Main;

[ApiController]
[Route("api/Main/[controller]")]
public class FeeApplyApprovalController : ControllerBase
{
    private readonly TokenService _tokenService;
    private readonly IFeeApplyApprovalRepository _feeApplyApprovalRepository;
    private readonly IFeeApplyRepository _feeApplyRepository;
    private readonly IMapper _mapper;

    public FeeApplyApprovalController(TokenService tokenService, IFeeApplyApprovalRepository feeApplyApprovalRepository, IFeeApplyRepository feeApplyRepository, IMapper mapper)
    {
        _tokenService = tokenService;
        _feeApplyApprovalRepository = feeApplyApprovalRepository;
        _feeApplyRepository = feeApplyRepository;
        _mapper = mapper;
    }


    /// <summary>
    /// 取得 費用送審
    /// </summary>
    /// <param name="User">申請人</param>
    /// <param name="PaymentStatus">撥款狀態</param> 
    /// <param name="ApprovalStatus">審核狀態</param> 
    /// <param name="DateS">登綠時間(起)</param> 
    /// <param name="DateE">登綠時間(迄)</param> 
    /// <returns>查詢結果</returns>
    [HttpGet]
    public IActionResult Get([FromQuery] FeeApplyApprovalQueryViewModel query)
    {
        Expression<Func<FeeApplyApproval, bool>> condition = item => true;

        if (query.ApprovalStatus.HasValue)
        {
            condition = condition.And(item => item.ApprovalStatus == query.ApprovalStatus);
        }
        if (query.PaymentStatus.HasValue)
        {
            condition = condition.And(item => item.PaymentStatus == query.PaymentStatus);
        }
        if (query.DateS.HasValue)
        {
            condition = condition.And(item => item.CreateDate >= query.DateS.Value);
        }
        if (query.DateE.HasValue)
        {
            condition = condition.And(item => item.CreateDate < query.DateE.Value.AddDays(1));
        }
        if (query.User > 0)
        {
            condition = condition.And(item => item.FeeApply!.Any(item => item.UserInfoId == query.User));
        }

        var feeApplyApproval = _feeApplyApprovalRepository.GetByCondition(condition);

        return Ok(feeApplyApproval ?? Enumerable.Empty<FeeApplyApproval>());
    }

    /// <summary>
    /// 新增 費用送審
    /// </summary>
    /// <param name="request">費用送審模型</param>
    /// <returns>新增結果</returns>
    [HttpPost]
    public IActionResult Post([FromBody] FeeApplyApprovalViewModel request)
    {
        try
        {
            if (request.Id == 0)
            {
                FeeApplyApproval feeApplyApproval = _mapper.Map<FeeApplyApproval>(request);
                feeApplyApproval.ApprovalStatus = null;
                feeApplyApproval.PaymentStatus = null;

                _feeApplyApprovalRepository.Add(feeApplyApproval);

                foreach (var id in request.InvoiceId)
                {
                    var feeApply = _feeApplyRepository.GetById(id);

                    if (feeApply != null)
                    {
                        feeApply.FeeApplyApprovalId = feeApplyApproval.Id;
                        _feeApplyRepository.Update(feeApply);
                    }
                }

                return StatusCode(201,"新增成功");
            }
            else { return BadRequest(); }
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// 新增 費用送審
    /// </summary>
    /// <param name="request">費用送審模型</param>
    /// <returns>新增結果</returns>
    [HttpPost("PostFeeApplyFirst")]
    public IActionResult PostFeeApplyFirst([FromBody] FeeApplyApprovalViewModel request)
    {
        try
        {
            if (request.Id == 0)
            {
                FeeApplyApproval feeApplyApproval = _mapper.Map<FeeApplyApproval>(request);

                _feeApplyApprovalRepository.Add(feeApplyApproval);

                foreach (var id in request.InvoiceId)
                {
                    var feeApply = _feeApplyRepository.GetById(id);

                    if (feeApply != null)
                    {
                        feeApply.FeeApplyApprovalId = feeApplyApproval.Id;
                        _feeApplyRepository.Update(feeApply);
                    }
                }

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
    /// 更新 費用送審(管理員)
    /// </summary>
    /// <param name="request">費用送審模型</param>
    /// <returns>更新結果</returns>
    [HttpPut]
    public IActionResult Put([FromBody] FeeApplyApprovalViewModel request)
    {
        try
        {
            if (request.Id > 0)
            {
                UserDTO userDTO = _tokenService.GetUser(User);

                var feeApplyApproval = _feeApplyApprovalRepository.GetById(request.Id);

                if (feeApplyApproval == null)
                {
                    return NotFound("沒有該筆資料");
                }

                feeApplyApproval.ApprovalPersonId = userDTO.UserInfoId;
                if (request.ApprovalStatus != null)
                {
                    feeApplyApproval.ApprovalContent = request.ApprovalContent;
                    feeApplyApproval.ApprovalStatus = request.ApprovalStatus;
                    feeApplyApproval.ApprovalDate = DateTime.Now;
                }
                if (request.PaymentStatus != null)
                {
                    feeApplyApproval.PaymentStatus = request.PaymentStatus;
                    feeApplyApproval.PaymentDate = DateTime.Now;
                }

                _feeApplyApprovalRepository.Update(feeApplyApproval);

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
    /// 刪除 費用送審(管理員)
    /// </summary>
    /// <param name="request">費用送審Id</param> 
    /// <returns>刪除結果</returns>
    [HttpDelete]
    public IActionResult Delete(DeleteViewModel request)
    {
        if (request.Id.Count > 0)
        {
            foreach (int id in request.Id)
            {
                var feeApplyApproval = _feeApplyApprovalRepository.GetById(id);

                if (feeApplyApproval == null)
                {
                    return NotFound("沒有該筆資料");
                }

                var feeApply = _feeApplyRepository.GetByCondition(item => item.FeeApplyApprovalId == id);

                if (feeApply != null)
                {
                    foreach (var aly in feeApply)
                    {
                        _feeApplyRepository.Delete(aly);
                    }
                }

                _feeApplyApprovalRepository.Delete(feeApplyApproval);
            }

            return Ok("刪除成功");
        }

        return BadRequest();
    }
}
