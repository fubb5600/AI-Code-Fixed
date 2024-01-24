using AutoMapper;
using LinqKit;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;
using webapi.DTOs;
using webapi.Enums;
using webapi.Interface.Repository;
using webapi.Models;
using webapi.Services;
using webapi.ViewModels;

namespace webapi.Controllers.Main;

[ApiController]
[Route("api/Main/[controller]")]
public class InvoiceController : ControllerBase
{
    private readonly TokenService _tokenService;
    private readonly IInvoiceRepository _invoiceRepository;
    private readonly IMapper _mapper;

    public InvoiceController(TokenService tokenService, IInvoiceRepository invoiceRepository, IMapper mapper)
    {
        _tokenService = tokenService;
        _invoiceRepository = invoiceRepository;
        _mapper = mapper;
    }


    /// <summary>
    /// 取得 費用請款
    /// </summary>
    /// <param name="UserInfoId">使用者主Key</param> 
    /// <param name="DateS">登綠時間(起)</param> 
    /// <param name="DateE">登綠時間(迄)</param> 
    /// <param name="KeyWords">關鍵字</param> 
    /// <returns>查詢結果</returns>
    [HttpGet]
    public IActionResult Get([FromQuery] InvoiceQueryViewModel query)
    {
        Expression<Func<Invoice, bool>> condition = item => true;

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
        if (!string.IsNullOrEmpty(query.KeyWords))
        {
            condition = item => EF.Functions.Like(item.Memo, $"%{query.KeyWords}%");
        }

        var invoice = _invoiceRepository.GetByCondition(condition);

        return Ok(invoice ?? Enumerable.Empty<Invoice>());
    }

    /// <summary>
    /// 新增 費用請款
    /// </summary>
    /// <param name="request">費用請款模型</param>
    /// <returns>新增結果</returns>
    [HttpPost]
    public IActionResult Post([FromBody] InvoiceViewModel request)
    {
        try
        {
            if (request.Id == 0)
            {
                UserDTO userDTO = _tokenService.GetUser(User);

                Invoice invoice = _mapper.Map<Invoice>(request);
                invoice.UserInfoId = userDTO.UserInfoId;

                _invoiceRepository.Add(invoice);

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
    /// 更新 費用請款
    /// </summary>
    /// <param name="request">費用請款模型</param>
    /// <returns>更新結果</returns>
    [HttpPut]
    public IActionResult Put([FromBody] InvoiceViewModel request)
    {
        try
        {
            if (request.Id > 0)
            {
                UserDTO userDTO = _tokenService.GetUser(User);

                var invoice = _invoiceRepository.GetById(request.Id);

                if (invoice == null)
                {
                    return NotFound("沒有該筆資料");
                }

                invoice.ExpenseItem = request.ExpenseItem;
                invoice.InvoiceNumber = request.InvoiceNumber;
                invoice.InvoiceDate = request.InvoiceDate;
                invoice.Memo = request.Memo;
                invoice.Price = request.Price;
                invoice.Count = request.Count;
                invoice.Unit = request.Unit;
                invoice.UserInfoId = userDTO.UserInfoId;
                invoice.RequestTypeId = (RequestTypeEnum)request.RequestTypeId;

                _invoiceRepository.Update(invoice);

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
                var invoice = _invoiceRepository.GetById(id);

                if (invoice == null)
                {
                    return NotFound("沒有該筆資料");
                }

                _invoiceRepository.Delete(invoice);
            }

            return Ok("刪除成功");
        }

        return BadRequest();
    }
}
