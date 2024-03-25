using AutoMapper;
using LinqKit;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;
using webapi.DTOs;
using webapi.Enums;
using webapi.Filters;
using webapi.Interface.Repository;
using webapi.Models;
using webapi.Services;
using webapi.ViewModels;

namespace webapi.Controllers.Main;

[ApiController]
[Route("api/Main/[controller]")]
public class FeeApplyController : ControllerBase
{
    private readonly TokenService _tokenService;
    private readonly IFeeApplyRepository _feeApplyRepository;
    private readonly IFeeApplyApprovalRepository _feeApplyApprovalRepository;
    private readonly IPaymentTypeRepository _paymentTypeRepository;
    private readonly IMapper _mapper;

    public FeeApplyController(TokenService tokenService, IFeeApplyRepository feeApplyRepository, IFeeApplyApprovalRepository feeApplyApprovalRepository, IPaymentTypeRepository paymentTypeRepository, IMapper mapper)
    {
        _tokenService = tokenService;
        _feeApplyRepository = feeApplyRepository;
        _feeApplyApprovalRepository = feeApplyApprovalRepository;
        _paymentTypeRepository = paymentTypeRepository;
        _mapper = mapper;
    }


    /// <summary>
    /// 取得 費用請款(已送審)
    /// </summary>
    /// <param name="PaymentTypeId">請款類別</param> 
    /// <param name="DateS">登綠時間(起)</param> 
    /// <param name="DateE">登綠時間(迄)</param> 
    /// <returns>查詢結果</returns>
    [HttpGet]
    public IActionResult Get([FromQuery] FeeApplyQueryViewModel query)
    {
        Expression<Func<FeeApply, bool>> condition = item => true;

        if (query.PaymentTypeId > 0)
        {
            condition = condition.And(item => (int)item.PaymentTypeId == query.PaymentTypeId);
        }
        if (query.DateS.HasValue)
        {
            condition = condition.And(item => item.CreateDate >= query.DateS.Value);
        }
        if (query.DateE.HasValue)
        {
            condition = condition.And(item => item.CreateDate < query.DateE.Value.AddDays(1));
        }

        condition = condition.And(item => item.FeeApplyApprovalId > 0);

        var feeApply = _feeApplyRepository.GetByCondition(condition);

        return Ok(feeApply ?? Enumerable.Empty<FeeApply>());
    }

    /// <summary>
    /// 取得 費用請款(未送審)
    /// </summary>
    /// <returns>查詢結果</returns>
    [HttpGet("GetUnApproval")]
    public IActionResult GetUnApproval()
    {
        UserDTO userDTO = _tokenService.GetUser(User);

        var feeApply = _feeApplyRepository.GetByCondition(item => item.UserInfoId == userDTO.UserInfoId && item.FeeApplyApprovalId == null);

        return Ok(feeApply ?? Enumerable.Empty<FeeApply>());
    }

    /// <summary>
    /// 取得 費用請款(已送審)
    /// </summary>
    /// <param name="Id">FeeApplyApprovalId</param> 
    /// <returns>查詢結果</returns>
    [HttpGet("GetApproval")]
    public IActionResult GetApproval(int Id)
    {
        var feeApply = _feeApplyRepository.GetByCondition(item => item.FeeApplyApprovalId == Id);

        return Ok(feeApply ?? Enumerable.Empty<FeeApply>());
    }

    /// <summary>
    /// 取得 請款類別
    /// </summary>
    /// <returns>查詢結果</returns>
    [HttpGet("GetPaymentType")]
    public IActionResult GetPaymentType()
    {
        var paymentType = _paymentTypeRepository.GetByCondition(item => true);

        return Ok(paymentType ?? Enumerable.Empty<PaymentType>());
    }

    /// <summary>
    /// 新增 費用請款
    /// </summary>
    /// <param name="request">費用請款模型</param>
    /// <returns>新增結果</returns>
    [HttpPost]
    [AuthFilterAttribute(powerId: 28)]
    public IActionResult Post([FromBody] FeeApplyViewModel request)
    {
        try
        {
            if (request.Id == 0)
            {
                UserDTO userDTO = _tokenService.GetUser(User);

                FeeApply feeApply = _mapper.Map<FeeApply>(request);
                feeApply.UserInfoId = userDTO.UserInfoId;
                feeApply.FeeApplyApprovalId = request.FeeApplyApprovalId > 0 ? request.FeeApplyApprovalId : null;

                _feeApplyRepository.Add(feeApply);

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
    /// 更新 費用請款
    /// </summary>
    /// <param name="request">費用請款模型</param>
    /// <returns>更新結果</returns>
    [HttpPut]
    [AuthFilterAttribute(powerId: 29)]
    public IActionResult Put([FromBody] FeeApplyViewModel request)
    {
        try
        {
            if (request.Id > 0)
            {
                UserDTO userDTO = _tokenService.GetUser(User);

                var feeApply = _feeApplyRepository.GetById(request.Id);

                if (feeApply == null)
                {
                    return NotFound("沒有該筆資料");
                }

                feeApply.ProductName = request.ProductName;
                feeApply.ReceiptNumber = request.ProductName;
                feeApply.InvoiceNumber = request.InvoiceNumber;
                feeApply.InvoiceDate = request.InvoiceDate;
                feeApply.Price = request.Price;
                feeApply.Count = request.Count;
                feeApply.Unit = request.Unit;
                feeApply.Memo = request.Memo;
                feeApply.UserInfoId = userDTO.UserInfoId;
                feeApply.PaymentTypeId = (PaymentTypeEnum)request.PaymentTypeId!;

                _feeApplyRepository.Update(feeApply);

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
    /// 刪除 費用請款
    /// </summary>
    /// <param name="request">費用請款Id</param> 
    /// <returns>刪除結果</returns>
    [HttpDelete]
    [AuthFilterAttribute(powerId: 30)]
    public IActionResult Delete(DeleteViewModel request)
    {
        if (request.Id.Count > 0)
        {
            foreach (int id in request.Id)
            {
                var feeApply = _feeApplyRepository.GetById(id);

                if (feeApply == null)
                {
                    return NotFound("沒有該筆資料");
                }

                _feeApplyRepository.Delete(feeApply);
            }

            return Ok("刪除成功");
        }

        return BadRequest();
    }
}
