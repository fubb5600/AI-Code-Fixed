using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using System.Data;
using NPOI.SS.UserModel;
using NPOI.XSSF.UserModel;
using NPOI.HSSF.UserModel;

namespace YourNamespace.Controllers
{
    [ApiController]
    // 同時支援兩種前綴
    [Route("api/[controller]")]
    [Route("api/Main/[controller]")]
    public class AddTimeController : ControllerBase
    {
        private readonly IConfiguration _cfg;
        public AddTimeController(IConfiguration cfg) => _cfg = cfg;

        [HttpGet("ping")]
        public IActionResult Ping() => Ok(new { ok = true });

        // GET: /api/AddTime/query 或 /api/Main/AddTime/query
        [HttpGet("query")]
        public async Task<IActionResult> Query([FromQuery] string? Keyword, [FromQuery] string? DateS, [FromQuery] string? DateE)
        {
            try
            {
                var connStr = _cfg.GetConnectionString("StaffOpsPortal")
                    ?? throw new InvalidOperationException("Missing StaffOpsPortal connection string.");

                var sql = @"
SELECT NAME, [DATE]
FROM [StaffOpsPortal].[dbo].[AddTime] WITH (NOLOCK)
WHERE (@kw IS NULL OR NAME LIKE '%' + @kw + '%')
  AND (@ds IS NULL OR TRY_CONVERT(date, [DATE]) >= @ds)
  AND (@de IS NULL OR TRY_CONVERT(date, [DATE]) < DATEADD(day, 1, @de))
ORDER BY TRY_CONVERT(datetime, [DATE]) DESC;";

                var items = new List<object>();
                await using var cn = new SqlConnection(connStr);
                await cn.OpenAsync();
                await using var cmd = new SqlCommand(sql, cn);

                DateTime tmp;
                cmd.Parameters.AddWithValue("@kw", string.IsNullOrWhiteSpace(Keyword) ? (object)DBNull.Value : Keyword!.Trim());
                cmd.Parameters.AddWithValue("@ds", DateTime.TryParse(DateS, out tmp) ? tmp.Date : (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@de", DateTime.TryParse(DateE, out tmp) ? tmp.Date : (object)DBNull.Value);

                await using var rd = await cmd.ExecuteReaderAsync(CommandBehavior.CloseConnection);
                while (await rd.ReadAsync())
                {
                    var name = rd["NAME"]?.ToString() ?? "";
                    var rawDate = rd["DATE"]?.ToString() ?? ""; // 保留原樣（含時分秒）
                    items.Add(new { name, date = rawDate });
                }

                return Ok(new { items, total = items.Count });
            }
            catch (Exception ex)
            {
                return Problem(title: "Database query failed", detail: ex.Message, statusCode: 500);
            }
        }

        // POST: /api/AddTime/import 或 /api/Main/AddTime/import
        [HttpPost("import")]
        [Consumes("multipart/form-data")]
        [RequestSizeLimit(50 * 1024 * 1024)]
        public async Task<IActionResult> Import([FromForm] IFormFile? file)
        {
            try
            {
                if (!Request.HasFormContentType)
                    return BadRequest(new { message = "Content-Type 必須 multipart/form-data" });

                if (file == null || file.Length == 0)
                {
                    var form = await Request.ReadFormAsync();
                    file = form.Files.FirstOrDefault();
                }
                if (file == null || file.Length == 0)
                    return BadRequest(new { message = "未收到檔案" });

                var ext = Path.GetExtension(file.FileName)?.ToLowerInvariant();
                if (ext != ".xlsx" && ext != ".xls")
                    return BadRequest(new { message = "請上傳 .xlsx 或 .xls" });

                var connStr = _cfg.GetConnectionString("StaffOpsPortal")
                    ?? throw new InvalidOperationException("Missing StaffOpsPortal connection string.");

                await using var ms = new MemoryStream();
                await file.CopyToAsync(ms);
                ms.Position = 0;

                IWorkbook wb = ext == ".xlsx" ? new XSSFWorkbook(ms) : new HSSFWorkbook(ms);
                var sheet = wb.NumberOfSheets > 0 ? wb.GetSheetAt(0) : null;
                if (sheet == null) return BadRequest(new { message = "找不到工作表" });

                // 找表頭
                int DetectHeaderRow(ISheet sh)
                {
                    int first = sh.FirstRowNum, last = Math.Min(sh.LastRowNum, first + 20);
                    for (int i = first; i <= last; i++)
                    {
                        var row = sh.GetRow(i);
                        if (row == null) continue;
                        for (int c = 0; c < row.LastCellNum; c++)
                        {
                            var t = row.GetCell(c)?.ToString()?.Trim();
                            if (string.IsNullOrEmpty(t)) continue;
                            if (new[] { "NAME", "Name", "姓名", "人名", "User", "使用者", "DATE", "Date", "日期", "時間", "登入時間", "DateTime" }
                               .Any(k => string.Equals(k, t, StringComparison.OrdinalIgnoreCase)))
                                return i;
                        }
                    }
                    return sh.FirstRowNum;
                }

                int headerIdx = DetectHeaderRow(sheet);
                var headerRow = sheet.GetRow(headerIdx);
                if (headerRow == null) return BadRequest(new { message = "找不到表頭列" });

                int FindCol(params string[] names)
                {
                    for (int c = 0; c < headerRow.LastCellNum; c++)
                    {
                        var t = headerRow.GetCell(c)?.ToString()?.Trim();
                        if (string.IsNullOrEmpty(t)) continue;
                        foreach (var n in names)
                            if (string.Equals(t, n, StringComparison.OrdinalIgnoreCase)) return c;
                    }
                    return -1;
                }

                int colName = FindCol("NAME", "Name", "姓名", "人名", "User", "使用者");
                int colDate = FindCol("DATE", "Date", "日期", "時間", "登入時間", "DateTime");
                if (colName < 0 && colDate < 0 && headerRow.LastCellNum >= 2) { colName = 0; colDate = 1; }
                if (colName < 0 || colDate < 0) return BadRequest(new { message = "缺少 Name 或 Date 欄位" });

                string CellToString(ICell? cell)
                {
                    if (cell == null) return "";
                    try
                    {
                        return cell.CellType switch
                        {
                            CellType.Blank => "",
                            CellType.Boolean => cell.BooleanCellValue ? "true" : "false",
                            CellType.Numeric => DateUtil.IsCellDateFormatted(cell)
                                ? cell.DateCellValue.ToString("yyyy-MM-dd HH:mm:ss.fff")
                                : cell.NumericCellValue.ToString(),
                            CellType.String => cell.StringCellValue?.Trim() ?? "",
                            CellType.Formula => cell.CachedFormulaResultType switch
                            {
                                CellType.Numeric => DateUtil.IsCellDateFormatted(cell)
                                    ? cell.DateCellValue.ToString("yyyy-MM-dd HH:mm:ss.fff")
                                    : cell.NumericCellValue.ToString(),
                                CellType.String => cell.StringCellValue?.Trim() ?? "",
                                _ => cell.ToString()?.Trim() ?? ""
                            },
                            _ => cell.ToString()?.Trim() ?? ""
                        };
                    }
                    catch { return cell.ToString()?.Trim() ?? ""; }
                }

                var total = 0; var inserted = 0; var failed = 0;
                var errors = new List<object>();

                await using var cn = new SqlConnection(connStr);
                await cn.OpenAsync();
                await using var tx = await cn.BeginTransactionAsync();

                const string insertSql = @"INSERT INTO [StaffOpsPortal].[dbo].[AddTime] ([NAME],[DATE]) VALUES (@name,@date);";
                await using var cmd = new SqlCommand(insertSql, cn, (SqlTransaction)tx);
                cmd.Parameters.Add("@name", SqlDbType.NVarChar, 200);
                cmd.Parameters.Add("@date", SqlDbType.NVarChar, 100);

                try
                {
                    for (int r = headerIdx + 1; r <= sheet.LastRowNum; r++)
                    {
                        var row = sheet.GetRow(r);
                        if (row == null) continue;

                        total++;
                        var name = CellToString(row.GetCell(colName));
                        var date = CellToString(row.GetCell(colDate));

                        if (string.IsNullOrWhiteSpace(name) && string.IsNullOrWhiteSpace(date)) continue;
                        if (string.IsNullOrWhiteSpace(name)) { failed++; errors.Add(new { row = r + 1, reason = "NAME 空白", name, date }); continue; }
                        if (string.IsNullOrWhiteSpace(date)) { failed++; errors.Add(new { row = r + 1, reason = "DATE 空白", name, date }); continue; }

                        try
                        {
                            cmd.Parameters["@name"].Value = name;
                            cmd.Parameters["@date"].Value = date; // 用字串存，保留原樣
                            await cmd.ExecuteNonQueryAsync();
                            inserted++;
                        }
                        catch (Exception exRow)
                        {
                            failed++; errors.Add(new { row = r + 1, reason = exRow.Message, name, date });
                        }
                    }

                    await tx.CommitAsync();
                    return Ok(new { total, inserted, failed, errors = errors.Take(50) });
                }
                catch (Exception ex)
                {
                    await tx.RollbackAsync();
                    return Problem(title: "匯入失敗", detail: ex.Message, statusCode: 500);
                }
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
