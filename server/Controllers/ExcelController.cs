using Microsoft.AspNetCore.Mvc;
using server.Models;
using server.Services;
using System.Data;

namespace server.Controllers;

[ApiController]
[Route("api/excel")]
public class ExcelController : ControllerBase
{
    private readonly IExcelService _excel;
    private readonly IDatabaseService _db;

    public ExcelController(IExcelService excel, IDatabaseService db)
    {
        _excel = excel;
        _db = db;
    }

    [HttpPost("upload")]
    public async Task<IActionResult> Upload(IFormFile file)
    {
        try {
            var path = await _excel.UploadFile(file);
            var sheets = _excel.GetSheets(path);
            return Ok(new { filePath = path, sheets = sheets });
        } catch (Exception ex) {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("preview")]
    public IActionResult Preview([FromBody] PreviewRequest request)
    {
        try {
            var dt = _excel.GetPreview(request.FilePath, request.SheetName);
            var headers = dt.Columns.Cast<DataColumn>().Select(c => c.ColumnName).ToList();
            var rows = new List<Dictionary<string, object>>();
            
            foreach (DataRow r in dt.Rows)
            {
                var dict = new Dictionary<string, object>();
                foreach (DataColumn c in dt.Columns)
                {
                    dict[c.ColumnName] = r[c];
                }
                rows.Add(dict);
            }
            return Ok(new { headers, rows });
        } catch (Exception ex) {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("import")]
    public async Task<IActionResult> Import([FromBody] ImportRequest request)
    {
        try {
            var data = _excel.ReadData(request.FilePath, request.SheetName);
            var result = await _db.ImportData(request, data);

            if (request.Options.DeleteFileAfter && System.IO.File.Exists(request.FilePath))
            {
                System.IO.File.Delete(request.FilePath);
            }

            return Ok(result);
        } catch (Exception ex) {
            return BadRequest(new { error = ex.Message });
        }
    }
}

public class PreviewRequest
{
    public string FilePath { get; set; }
    public string SheetName { get; set; }
}
