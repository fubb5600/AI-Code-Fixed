using AutoMapper;
using LinqKit;
using Microsoft.AspNetCore.Mvc;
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
public class CompanyBenefitsController : ControllerBase
{
    private readonly TokenService _tokenService;
    private readonly ICompanyBenefitsRepository _companyBenefitsRepository;
    private readonly IFeeApplyRepository _feeApplyRepository;
    private readonly IMapper _mapper;

    public CompanyBenefitsController(TokenService tokenService,ICompanyBenefitsRepository companyBenefitsRepository, IFeeApplyRepository feeApplyRepository, IMapper mapper)
    {
        _tokenService = tokenService;
        _companyBenefitsRepository = companyBenefitsRepository;
        _feeApplyRepository = feeApplyRepository;
        _mapper = mapper;
    }

    /// <summary>
    /// 取得 公司福利金
    /// </summary>
    /// <param name="IEDate">收支日期</param> 
    /// <returns>查詢結果</returns>
    [HttpGet]
    public IActionResult Get([FromQuery] CompanyBenefitsQueryViewModel query)
    {
        Expression<Func<CompanyBenefits, bool>> condition = item => true;

        if (query.IEDate.HasValue)
        {
            var targetDate = query.IEDate.Value.Date;
            var nextDay = targetDate.AddDays(1);

            condition = condition.And(item => item.IEDate >= targetDate);
            condition = condition.And(item => item.IEDate < nextDay);
        }
        
        if (query.DateS.HasValue)
        {
            condition = condition.And(item => item.IEDate >= query.DateS.Value.Date);
        }
        
        if (query.DateE.HasValue)
        {
            condition = condition.And(item => item.IEDate <= query.DateE.Value.Date);
        }

        var companyBenefits = _companyBenefitsRepository.GetByCondition(condition);

        return Ok(companyBenefits ?? Enumerable.Empty<CompanyBenefits>());
    }

    /// <summary>
    /// 取得 公司福利金
    /// </summary>
    /// <param name="DateS">登綠時間(起)</param> 
    /// <param name="DateE">登綠時間(迄)</param> 
    /// <returns>查詢結果</returns>
    [HttpGet("GetStatistics")]
    public IActionResult GetStatistics([FromQuery] CompanyBenefitsQueryViewModel query)
    {
        Expression<Func<CompanyBenefits, bool>> condition = item => true;

        if (query.DateS.HasValue)
        {
            condition = condition.And(item => item.CreateDate >= query.DateS.Value);
        }
        if (query.DateE.HasValue)
        {
            condition = condition.And(item => item.CreateDate < query.DateE.Value.AddDays(1));
        }

        var companyBenefits = _companyBenefitsRepository.GetByCondition(condition);

        var companyBenefitsStatisticsViewModel = new List<CompanyBenefitsStatisticsViewModel>();

        companyBenefitsStatisticsViewModel = companyBenefits
            .GroupBy(item => new { Year = item.IEDate.Year, Month = item.IEDate.Month })
            .Select(group => new CompanyBenefitsStatisticsViewModel
            {
                MonthYear = $"{group.Key.Year}-{group.Key.Month.ToString("00")}",
                Income = group.Where(item => item.Type == "Income").Sum(item => item.Price),
                Expense = group.Where(item => item.Type == "Expense").Sum(item => item.Price),
                CompanyBenefits = group.ToList()
            }).ToList();

        foreach (var item in companyBenefitsStatisticsViewModel)
        {
            item.Balance = item.Income - item.Expense;
        }

        return Ok(companyBenefitsStatisticsViewModel);
    }

    /// <summary>
    /// 新增 公司福利金
    /// </summary>
    /// <param name="request">公司福利金模型</param>
    /// <returns>新增結果</returns>
    [HttpPost]
    [AuthFilterAttribute(powerId: 35)]
    public IActionResult Post([FromBody] CompanyBenefitsViewModel request)
    {
        try
        {
            if (request.Id == 0)
            {
                UserDTO userDTO = _tokenService.GetUser(User);

                CompanyBenefits companyBenefits = _mapper.Map<CompanyBenefits>(request);
                companyBenefits.UserInfoId = userDTO.UserInfoId;

                _companyBenefitsRepository.Add(companyBenefits);

                if (companyBenefits.Type == "Expense")
                {
                    var feeApply = new FeeApply
                    {
                        ProductName = companyBenefits.ProductName,
                        Type = "福利金",
                        Unit = "式",
                        Count = 1,
                        Price = companyBenefits.Price,
                        ReceiptNumber = companyBenefits.ReceiptNumber,
                        InvoiceNumber = string.Empty,
                        InvoiceDate = companyBenefits.IEDate,
                        Memo = companyBenefits.Memo,
                        UserInfoId = userDTO.UserInfoId,
                        PaymentTypeId = webapi.Enums.PaymentTypeEnum.管銷成本,
                        FeeApplyApprovalId = null
                    };

                    _feeApplyRepository.Add(feeApply);
                }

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
    /// 更新 公司福利金
    /// </summary>
    /// <param name="request">公司福利金模型</param>
    /// <returns>更新結果</returns>
    [HttpPut]
    [AuthFilterAttribute(powerId: 36)]
    public IActionResult Put([FromBody] CompanyBenefitsViewModel request)
    {
        try
        {
            if (request.Id > 0)
            {
                var companyBenefits = _companyBenefitsRepository.GetById(request.Id);

                if (companyBenefits == null)
                {
                    return NotFound("沒有該筆資料");
                }

                companyBenefits.Type = request.Type;
                companyBenefits.ReceiptNumber = request.ReceiptNumber;
                companyBenefits.ProductName = request.ProductName;
                companyBenefits.ProductType = request.ProductType;
                companyBenefits.Price = request.Price;
                companyBenefits.Memo = request.Memo;

                _companyBenefitsRepository.Update(companyBenefits);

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
    /// 刪除 公司福利金
    /// </summary>
    /// <param name="request">公司福利金Id</param> 
    /// <returns>刪除結果</returns>
    [HttpDelete]
    [AuthFilterAttribute(powerId: 37)]
    public IActionResult Delete(DeleteViewModel request)
    {
        if (request.Id.Count > 0)
        {
            foreach (int id in request.Id)
            {
                var companyBenefits = _companyBenefitsRepository.GetById(id);

                if (companyBenefits == null)
                {
                    return NotFound("沒有該筆資料");
                }

                _companyBenefitsRepository.Delete(companyBenefits);
            }

            return Ok("刪除成功");
        }

        return BadRequest();
    }
}
