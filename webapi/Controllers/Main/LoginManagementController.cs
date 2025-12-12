using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;
using webapi.Datas;
using webapi.DTOs;
using webapi.Models;

namespace webapi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class LoginManagementController : ControllerBase
    {
        private readonly StaffOpsPortalContext _ctx;
        private readonly ILogger<LoginManagementController> _logger;

        public LoginManagementController(StaffOpsPortalContext ctx, ILogger<LoginManagementController> logger)
        {
            _ctx = ctx;
            _logger = logger;
        }

        [HttpGet]
        public IActionResult GetAll(
            [FromQuery] string? DateS,
            [FromQuery] string? DateE,
            [FromQuery] string? Keyword,
            [FromQuery] int Page = 1,
            [FromQuery] int PageSize = 10)
        {
            try
            {
                var query = _ctx.AddTime.AsQueryable();

                if (!string.IsNullOrWhiteSpace(Keyword))
                {
                    query = query.Where(x => x.Name.Contains(Keyword));
                }

                if (DateTime.TryParse(DateS, out var ds))
                {
                    query = query.Where(x => x.Date >= ds);
                }

                if (DateTime.TryParse(DateE, out var de))
                {
                    query = query.Where(x => x.Date <= de);
                }

                var total = query.Count();

                var list = query
                    .OrderByDescending(x => x.Date)
                    .Skip((Page - 1) * PageSize)
                    .Take(PageSize)
                    .Select(x => new AddTimeDto
                    {
                        Id = x.Id,
                        Name = (x.Name ?? string.Empty).Trim(),
                        Date = x.Date.ToString("yyyy-MM-dd"),
                    })
                    .ToList();

                return Ok(new { items = list, total });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "讀取登入紀錄發生錯誤");
                return StatusCode(500, new { items = Array.Empty<AddTimeDto>(), total = 0, message = "伺服器錯誤" });
            }
        }

        [HttpDelete]
        public IActionResult Delete([FromBody] long[] Id)
        {
            try
            {
                if (Id == null || Id.Length == 0)
                    return BadRequest("沒有指定要刪除的 Id");

                var targets = _ctx.AddTime.Where(x => Id.Contains(x.Id)).ToList();

                if (targets.Count == 0)
                    return NotFound("找不到要刪除的紀錄");

                _ctx.AddTime.RemoveRange(targets);
                _ctx.SaveChanges();

                return Ok(new { success = true, deleted = targets.Count });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "刪除登入紀錄發生錯誤");
                return StatusCode(500, new { success = false, message = "伺服器錯誤" });
            }
        }
    }
}