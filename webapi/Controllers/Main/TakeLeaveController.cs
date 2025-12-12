using AutoMapper;
using LinqKit;
using Microsoft.AspNetCore.Mvc;
using System.Linq.Expressions;
using webapi.DTOs;
using webapi.Interface.Repository;
using webapi.Models;
using webapi.Services;
using webapi.ViewModels;
using webapi.Utilities;
using Microsoft.EntityFrameworkCore;
using webapi.Filters;
using Microsoft.AspNetCore.Hosting;
using webapi.Repository;
using System.Globalization;
using static System.Runtime.InteropServices.JavaScript.JSType;
using Azure;
using System.Text;
using System.Diagnostics;

namespace webapi.Controllers.Main;

[ApiController]
[Route("api/Main/[controller]")]
public class TakeLeaveController : ControllerBase
{
    private readonly TokenService _tokenService;
    private readonly CaculateUtility _caculateUtility;
    private readonly EMailUtility _eMailUtility;
    private readonly FileManagementService _fileManagementService;
    private readonly DownloadManagementService _downloadManagementService;
    private readonly IWebHostEnvironment _webHostEnvironment;
    private readonly ITakeLeaveRepository _takeLeaveReponsitory;
    private readonly IMapper _mapper;

    public TakeLeaveController(TokenService tokenService, CaculateUtility caculateUtility, EMailUtility eMailUtility, FileManagementService fileManagementService, DownloadManagementService downloadManagementService, ITakeLeaveRepository takeLeaveReponsitory, IMapper mapper, IWebHostEnvironment webHostEnvironment)
    {
        _tokenService = tokenService;
        _caculateUtility = caculateUtility;
        _eMailUtility = eMailUtility;
        _takeLeaveReponsitory = takeLeaveReponsitory;
        _fileManagementService = fileManagementService;
        _downloadManagementService = downloadManagementService;
        _webHostEnvironment= webHostEnvironment;
       _mapper = mapper;
    }

    /// <summary>
    /// 取得 請假資訊
    /// </summary>
    /// <param name="DateS">登綠時間(起)</param> 
    /// <param name="DateE">登綠時間(迄)</param> 
    /// <param name="UserInfoId">使用者主Key</param> 
    /// <param name="TimePeriod">快速選單</param> 
    /// <param name="TakeLeaveTypeId">假別</param>
    /// <returns>查詢結果</returns>
    [HttpGet]
    public IActionResult Get([FromQuery] TakeLeaveQueryViewModel query)
    {
        Expression<Func<TakeLeave, bool>> condition = item => true;

        if (query.UserInfoId > 0)
        {
            condition = condition.And(item => item.UserInfoId == query.UserInfoId);
        }
        if (query.DateS.HasValue)
        {
            condition = condition.And(item => item.TakeLeaveDateS >= query.DateS.Value);
        }
        if (query.DateE.HasValue)
        {
            condition = condition.And(item => item.TakeLeaveDateE < query.DateE.Value.AddDays(1));
        }
        if (!string.IsNullOrEmpty(query.TimePeriod))
        {
            DateTime today = DateTime.Today;
            DateTime thisWeekStart = today.AddDays(-(int)today.DayOfWeek);
            DateTime thisWeekEnd = thisWeekStart.AddDays(7).AddSeconds(-1);
            DateTime firstDayOfMonth = new DateTime(today.Year, today.Month, 1);
            DateTime lastDayOfMonth = firstDayOfMonth.AddMonths(1).AddSeconds(-1);
            DateTime firstDayOfLastMonth = new DateTime(today.Year, today.Month, 1).AddMonths(-1);
            DateTime lastDayOfLastMonth = firstDayOfLastMonth.AddMonths(1).AddSeconds(-1);
            DateTime lastWeekStart = thisWeekStart.AddDays(-7);
            DateTime lastWeekEnd = thisWeekStart.AddSeconds(-1);

            switch (query.TimePeriod)
            {
                case "今日":
                    condition = condition.And(item => item.TakeLeaveDateS.Date == today.Date);
                    break;
                case "最近一週":
                    condition = condition.And(item => item.TakeLeaveDateS >= thisWeekStart && item.TakeLeaveDateS <= thisWeekEnd);
                    break;
                case "本月":
                    condition = condition.And(item => item.TakeLeaveDateS >= firstDayOfMonth && item.TakeLeaveDateS <= lastDayOfMonth);
                    break;
                case "上個月":
                    condition = condition.And(item => item.TakeLeaveDateS >= firstDayOfLastMonth && item.TakeLeaveDateS <= lastDayOfLastMonth);
                    break;
                case "上週":
                    condition = condition.And(item => item.TakeLeaveDateS >= lastWeekStart && item.TakeLeaveDateS <= lastWeekEnd);
                    break;
            }
        }
        if (query.TakeLeaveTypeId > 0)
        {
            condition = condition.And(item => (int)item.TakeLeaveTypeId == query.TakeLeaveTypeId);
        }
        if (!string.IsNullOrEmpty(query.KeyWords))
        {
            condition = item => EF.Functions.Like(item.UserInfo!.EnglishName, $"%{query.KeyWords}%");
        }

        var takeLeaves = _takeLeaveReponsitory.GetByCondition(condition).ToList();

        //假別統計
        StringBuilder sb = new StringBuilder();

        if (takeLeaves.Count > 0)
        {
            sb.Append("查詢統計：資料筆數共" + takeLeaves.Count + "筆");
            foreach (var takeLeave in takeLeaves.GroupBy(by => by.TakeLeaveType.TypeName))
            {
                sb.Append("【" + takeLeave.Key + "共計" + takeLeave.Count() + "筆，" + takeLeave.Sum(sum => sum.TotalHours) + "小時】");
            }
            sb.Append("總計" + takeLeaves.Sum(sum => sum.TotalHours) + "小時");
        }

        var response = new
        {
            Data = takeLeaves,
            Remark = sb.ToString()
        };
        return Ok(response);
    }


    [HttpGet("GetTakeLeaveTotalHours")]
    public IActionResult GetTakeLeaveTotalHours([FromQuery] TakeLeaveViewModel request)
    {
        double TotalHours = 0;
        try
        {
            TotalHours = _caculateUtility.CaculateTakeLeaveHours(request.TakeLeaveDateS.ToString("yyyy-MM-dd"), request.TSimeS, request.TSimeE,
                 request.TakeLeaveDateE.ToString("yyyy-MM-dd"), request.TEimeS, request.TEimeE,
                 request.LunchS, request.LunchE, request.WorkS, request.WorkE);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
        return Ok(TotalHours);
    }

    /// <summary>
    /// 新增 請假資訊
    /// </summary>
    /// <param name="request">請假資訊模型</param>
    /// <returns>新增結果</returns>
    [HttpPost]
    [AuthFilterAttribute(powerId: 9)]
    public IActionResult Post([FromBody] TakeLeaveViewModel request)
    {
        try
        {
            if (request.Id == 0)
            {
                UserDTO userDTO = _tokenService.GetUser(User);

                //double totalHours = _caculateUtility.CaculateTakeLeaveHours(request.TakeLeaveDateS.ToString("yyyy-MM-dd"), request.TSimeS, request.TSimeE,
                //    request.TakeLeaveDateE.ToString("yyyy-MM-dd"), request.TEimeS, request.TEimeE);

                double totalHours = 0;                
                var result = GetTakeLeaveTotalHours(request);
                if (result is OkObjectResult)
                {
                    totalHours = (double)(result as OkObjectResult)!.Value!;
                }

                TakeLeave takeLeave = _mapper.Map<TakeLeave>(request);
                takeLeave.UserInfoId = userDTO.UserInfoId;
                takeLeave.TotalHours = (float)totalHours;
                takeLeave.ApprovalStatus = null;

                //新增請假單
                _takeLeaveReponsitory.Add(takeLeave);

                //重新取得請假紀錄
                takeLeave = _takeLeaveReponsitory.GetByCondition(i => i.Id == takeLeave.Id).FirstOrDefault();

                //郵件通知管理者
                Task.Run(() => _eMailUtility.SendEmail(takeLeave));

                return StatusCode(201, takeLeave.Id);
            }
            else { return BadRequest(); }
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// 取得 附件
    /// </summary>
    /// <param name="FilePath">附件路徑</param> 
    /// <returns>查詢結果</returns>
    [HttpGet("GetFile")]
    public IActionResult GetFile(string FilePath)
    {
        string graduationFile = _downloadManagementService.DownloadFile(FilePath);

        string[] fileInfo = graduationFile.Split('@');
        if (fileInfo.Length > 0)
        {
            return PhysicalFile(fileInfo[0], fileInfo[1]);
        }

        return BadRequest();
    }

    /// <summary>
    /// 新增 附件
    /// </summary>
    /// <param name="request">附件模型</param>
    /// <returns>新增結果</returns>
    [HttpPost("UploadFile")]
    public IActionResult UploadFile([FromForm] FileViewModel request)
    {
        try
        {
            if (request.Id > 0 && request.FormFilesDTO != null)
            {
                var takeLeave = _takeLeaveReponsitory.GetById(request.Id);

                if (takeLeave == null)
                {
                    return NotFound("沒有該筆資料");
                }

                if (!string.IsNullOrEmpty(takeLeave.Path))
                {
                    string fileFolder = Path.Combine(_webHostEnvironment.WebRootPath, takeLeave.Path);
                    if (System.IO.File.Exists(fileFolder))
                    {
                        System.IO.File.Delete(fileFolder);
                    }
                }

                string fileName = "TakeLeaveFiles";
                string filePath = Path.Combine(fileName, request.Id.ToString());

                List<UploadFilesDTO> uploadFilesDTOs = _fileManagementService.UploadFile(filePath, request.FormFilesDTO);
                if (uploadFilesDTOs.Count > 0)
                {
                    foreach (var file in uploadFilesDTOs)
                    {
                        takeLeave.FileName = file.FileName;
                        takeLeave.UploadDate = file.UploadDate;
                        takeLeave.Path = file.FilePath;

                        _takeLeaveReponsitory.Update(takeLeave);
                    }
                }
            }

            return StatusCode(201, "新增成功");
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// 更新 請假資訊
    /// </summary>
    /// <param name="request">請假資訊模型</param>
    /// <returns>更新結果</returns>
    [HttpPut]
    [AuthFilterAttribute(powerId: 10)]
    public IActionResult Put([FromBody] TakeLeaveViewModel request)
    {
        try
        {
            if (request.Id > 0)
            {
                var takeLeave = _takeLeaveReponsitory.GetById(request.Id);

                if (takeLeave == null)
                {
                    return NotFound("沒有該筆資料");
                }

                //double totalHours = _caculateUtility.CaculateTakeLeaveHours(request.TakeLeaveDateS.ToString("yyyy-MM-dd"), request.TSimeS, request.TSimeE,
                //    request.TakeLeaveDateE.ToString("yyyy-MM-dd"), request.TEimeS, request.TEimeE);

                double totalHours = 0;
                var result = GetTakeLeaveTotalHours(request);
                if (result is OkObjectResult)
                {
                    totalHours = (double)(result as OkObjectResult)!.Value!;
                }

                var tDateS = DateTime.ParseExact(
                    string.Format("{0:yyyy-MM-dd} {1:D2}:{2:D2}", request.TakeLeaveDateS, request.TSimeS, request.TSimeE), "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
                var tDateE = DateTime.ParseExact(
                    string.Format("{0:yyyy-MM-dd} {1:D2}:{2:D2}", request.TakeLeaveDateE, request.TEimeS, request.TEimeE), "yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);

                takeLeave.TakeLeaveDateS = tDateS;
                takeLeave.TakeLeaveDateE = tDateE;
                takeLeave.TotalHours = (float)totalHours;
                takeLeave.TakeLeaveTypeId = (Enums.TakeLeaveTypeEnum)request.TakeLeaveTypeId;
                takeLeave.Memo = request.Memo;

                _takeLeaveReponsitory.Update(takeLeave);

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
    /// 更新 請假審核
    /// </summary>
    /// <param name="request">請假審核模型</param>
    /// <returns>查詢結果</returns>
    [HttpPut("Approval")]
    [AuthFilterAttribute(powerId: 13)]
    public IActionResult PutApproval([FromBody] TakeLeaveApprovalViewModel request)
    {
        try
        {
            if (request.Id > 0)
            {
                UserDTO userDTO = _tokenService.GetUser(User);

                var takeLeave = _takeLeaveReponsitory.GetById(request.Id);

                if (takeLeave == null)
                {
                    return NotFound("沒有該筆資料");
                }

                takeLeave.ApprovalStatus = request.ApprovalStatus;
                takeLeave.ApprovalContent = request.ApprovalContent;
                takeLeave.ApprovalPersonId = userDTO.UserInfoId;
                takeLeave.ApprovalDate = DateTime.Now;

                _takeLeaveReponsitory.Update(takeLeave);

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
    /// 刪除 請假資訊
    /// </summary>
    /// <param name="request">請假Id</param> 
    /// <returns>刪除結果</returns>
    [HttpDelete]
    [AuthFilterAttribute(powerId: 11)]
    public IActionResult Delete(DeleteViewModel request)
    {
        if (request.Id.Count > 0)
        {
            foreach (int id in request.Id)
            {
                var takeLeave = _takeLeaveReponsitory.GetById(id);

                if (takeLeave == null)
                {
                    return NotFound("沒有該筆資料");
                }

                _takeLeaveReponsitory.Delete(takeLeave);
            }

            return Ok("刪除成功");
        }

        return BadRequest();
    }
}
