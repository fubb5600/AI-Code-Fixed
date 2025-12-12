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
            var start = query.DateS.Value.Date;
            condition = condition.And(item => item.InvoiceDate.HasValue
                ? item.InvoiceDate.Value.Date >= start
                : item.CreateDate.Date >= start);
        }
        if (query.DateE.HasValue)
        {
            var endExclusive = query.DateE.Value.Date.AddDays(1);
            condition = condition.And(item => item.InvoiceDate.HasValue
                ? item.InvoiceDate.Value.Date < endExclusive
                : item.CreateDate.Date < endExclusive);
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
        var feeApply = _feeApplyRepository.GetByCondition(item => item.FeeApplyApprovalId == null && item.Type != "福利金");

        return Ok(feeApply ?? Enumerable.Empty<FeeApply>());
    }
    /// <summary>
    /// 取得 費用請款(未送審)
    /// </summary>
    /// <returns>查詢結果</returns>
    [HttpGet("GetUnApproval1")]
    public IActionResult GetUnApproval1()
    {
        var feeApply = _feeApplyRepository.GetByCondition(item => item.FeeApplyApprovalId == null);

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
        //在編輯費用紀錄，編輯、刪除明細資料後 都會重新跑這段，並重新把金額寫回到 FeeApplyApproval.Total
        var feeApply = _feeApplyRepository.GetByCondition(item => item.FeeApplyApprovalId == Id);

        var feeApplyApproval = _feeApplyApprovalRepository.GetById(Id);
        if (feeApplyApproval != null)
        {
            //重新寫回金額
            feeApplyApproval.Total = feeApply.Sum(sum => sum.Count * sum.Price);
            _feeApplyApprovalRepository.Update(feeApplyApproval);
        }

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
    public IActionResult Post([FromBody] FeeApplyViewModel request)
    {
        try
        {
            if (request.Id == 0)
            {
                UserDTO userDTO = _tokenService.GetUser(User);

                FeeApply feeApply = _mapper.Map<FeeApply>(request);
                feeApply.UserInfoId = userDTO.UserInfoId;
                feeApply.PaymentTypeId = (PaymentTypeEnum)request.PaymentTypeId;
                int? approvalId = request.FeeApplyApprovalId > 0 ? request.FeeApplyApprovalId : null;
                if (approvalId.HasValue)
                {
                    var approval = _feeApplyApprovalRepository.GetById(approvalId.Value);
                    if (approval == null)
                    {
                        approvalId = null;
                    }
                }
                feeApply.FeeApplyApprovalId = approvalId;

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

                // 未送審：僅允許本人編輯
                if (feeApply.FeeApplyApprovalId == null)
                {
                    if (feeApply.UserInfoId != userDTO.UserInfoId)
                    {
                        var errorResponse = new ApiResponse<object>
                        {
                            StatusCode = 401,
                            Data = "NoPermissions",
                            Message = "未授權"
                        };
                        return StatusCode(401, errorResponse);
                    }
                }
                else
                {
                    // 已送審：僅管理者可編輯（GroupId != 3）
                    if (userDTO.GroupId == 3)
                    {
                        var errorResponse = new ApiResponse<object>
                        {
                            StatusCode = 401,
                            Data = "NoPermissions",
                            Message = "未授權"
                        };
                        return StatusCode(401, errorResponse);
                    }
                }

                feeApply.ProductName = request.ProductName;
                feeApply.Type = request.Type;
                feeApply.ReceiptNumber = request.ReceiptNumber;
                feeApply.InvoiceNumber = request.InvoiceNumber;
                feeApply.InvoiceDate = request.InvoiceDate;
                feeApply.Price = request.Price;
                feeApply.Count = request.Count;
                feeApply.Unit = request.Unit;
                feeApply.Memo = request.Memo;
                //feeApply.UserInfoId = userDTO.UserInfoId; //不更新申請人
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

                var userDTO = _tokenService.GetUser(User);
                // 未送審：僅允許本人刪除；已送審：僅管理者可刪除
                if (feeApply.FeeApplyApprovalId == null)
                {
                    if (feeApply.UserInfoId != userDTO.UserInfoId)
                    {
                        var errorResponse = new ApiResponse<object>
                        {
                            StatusCode = 401,
                            Data = "NoPermissions",
                            Message = "未授權"
                        };
                        return StatusCode(401, errorResponse);
                    }
                }
                else
                {
                    if (userDTO.GroupId == 3)
                    {
                        var errorResponse = new ApiResponse<object>
                        {
                            StatusCode = 401,
                            Data = "NoPermissions",
                            Message = "未授權"
                        };
                        return StatusCode(401, errorResponse);
                    }
                }

                _feeApplyRepository.Delete(feeApply);
            }

            return Ok("刪除成功");
        }

        return BadRequest();
    }
}
