using AutoMapper;
using Microsoft.AspNetCore.Mvc;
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
public class RequestApprovalController : ControllerBase
{
    private readonly TokenService _tokenService;
    private readonly IRequestApprovalRepository _requestApprovalRepository;
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly IMapper _mapper;

    public RequestApprovalController(TokenService tokenService, IRequestApprovalRepository requestApprovalRepository, IInvoiceRepository invoiceRepository, IMapper mapper)
    {
        _tokenService = tokenService;
        _requestApprovalRepository = requestApprovalRepository;
        _invoiceRepository = invoiceRepository;
        _mapper = mapper;
    }


    /// <summary>
    /// 取得 費用簽核
    /// </summary>
    /// <returns>查詢結果</returns>
    [HttpGet]
    public IActionResult Get()
    {
        var requestApproval = _requestApprovalRepository.GetByCondition(item => true);

        return Ok(requestApproval ?? Enumerable.Empty<RequestApproval>());
    }

    /// <summary>
    /// 新增 費用簽核
    /// </summary>
    /// <param name="request">費用請款模型</param>
    /// <returns>新增結果</returns>
    [HttpPost]
    public IActionResult Post([FromBody] RequestApprovalViewModel request)
    {
        try
        {
            if (request.Id == 0)
            {
                UserDTO userDTO = _tokenService.GetUser(User);

                RequestApproval requestApproval = _mapper.Map<RequestApproval>(request);
                requestApproval.UserInfoId = userDTO.UserInfoId;

                _requestApprovalRepository.Add(requestApproval);


                foreach (var id in request.InvoiceId)
                {
                    var invoice = _invoiceRepository.GetById(id);

                    if (invoice != null)
                    {
                        invoice.RequestApprovalId = requestApproval.Id;
                        _invoiceRepository.Update(invoice);
                    }
                }

                return StatusCode(201);
            }
            else { return BadRequest(); }
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }


    /// <summary>
    /// 更新 費用簽核
    /// </summary>
    /// <param name="request">費用簽核模型</param>
    /// <returns>更新結果</returns>
    [HttpPut]
    public IActionResult Put([FromBody] RequestApprovalViewModel request)
    {
        try
        {
            if (request.Id > 0)
            {
                UserDTO userDTO = _tokenService.GetUser(User);

                var requestApproval = _requestApprovalRepository.GetById(request.Id);

                if (requestApproval == null)
                {
                    return NotFound("沒有該筆資料");
                }

                requestApproval.ExpenseName = requestApproval.ExpenseName;
                //requestApproval.Total = requestApproval.Total;
                requestApproval.UserInfoId = userDTO.UserInfoId;


                _requestApprovalRepository.Update(requestApproval);

                return Ok("更新成功");
            }
            else { return BadRequest(); }
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }
}
