using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System;
using System.Linq;
using webapi.Datas;
using webapi.Interface.Repository;

namespace webapi.Controllers.Main
{
    // 不在建構子注入任何東西，避免 DI 失敗導致 action 無法執行
    [ApiController]
    [Route("api/Diag/[controller]")]
    public class AddTimeBareController : ControllerBase
    {
        [HttpGet("ping")]
        [AllowAnonymous]
        public IActionResult Ping() => Ok(new { ok = true, at = DateTime.UtcNow });

        [HttpGet("services")]
        [AllowAnonymous]
        public IActionResult Services([FromServices] IServiceProvider sp)
        {
            var hasRepo = sp.GetService(typeof(IAddTimeRepository)) != null;
            var hasCtx  = sp.GetService(typeof(StaffOpsPortalContext)) != null;
            return Ok(new { hasRepo, hasCtx });
        }

        [HttpGet("canconnect")]
        [AllowAnonymous]
        public IActionResult CanConnect([FromServices] StaffOpsPortalContext ctx)
        {
            try
            {
                bool ok = ctx.Database.CanConnect();
                return Ok(new { canConnect = ok });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "CanConnect failed", error = ex.Message });
            }
        }

        [HttpGet("whichdb")]
        [AllowAnonymous]
        public IActionResult WhichDb([FromServices] StaffOpsPortalContext ctx)
        {
            try
            {
                var cnn = ctx.Database.GetDbConnection();
                var info = new { server = cnn.DataSource, database = cnn.Database, cnnType = cnn.GetType().Name };
                return Ok(info);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "WhichDb failed", error = ex.Message });
            }
        }

        [HttpGet("top1")]
        [AllowAnonymous]
        public IActionResult Top1([FromServices] StaffOpsPortalContext ctx)
        {
            try
            {
                var data = ctx.AddTime
                    .OrderByDescending(x => x.Date)
                    .Select(x => new { x.Name, x.Date })
                    .Take(1)
                    .ToList();
                return Ok(data);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Top1 failed", error = ex.Message });
            }
        }

        [HttpGet("count")]
        [AllowAnonymous]
        public IActionResult Count([FromServices] StaffOpsPortalContext ctx)
        {
            try
            {
                var cnt = ctx.AddTime.Count();
                return Ok(new { count = cnt });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { message = "Count failed", error = ex.Message });
            }
        }
    }
}
