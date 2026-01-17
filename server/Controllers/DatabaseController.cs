using Microsoft.AspNetCore.Mvc;
using server.Models;
using server.Services;

namespace server.Controllers;

[ApiController]
[Route("api/db")]
public class DatabaseController : ControllerBase
{
    private readonly IDatabaseService _db;

    public DatabaseController(IDatabaseService db)
    {
        _db = db;
    }

    [HttpPost("test-connection")]
    public async Task<IActionResult> TestConnection([FromBody] DbConnectionInfo connection)
    {
        try {
            var result = await _db.TestConnection(connection);
            return Ok(new { success = result });
        } catch (Exception ex) {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("tables")]
    public async Task<IActionResult> GetTables([FromBody] DbConnectionInfo connection)
    {
        try {
            var tables = await _db.GetTables(connection);
            return Ok(tables);
        } catch (Exception ex) {
            return BadRequest(new { error = ex.Message });
        }
    }

    [HttpPost("columns")]
    public async Task<IActionResult> GetColumns([FromBody] GetColumnsRequest request)
    {
        try {
            var columns = await _db.GetColumns(request.Connection, request.TableName);
            return Ok(columns);
        } catch (Exception ex) {
            return BadRequest(new { error = ex.Message });
        }
    }
}

public class GetColumnsRequest
{
    public DbConnectionInfo Connection { get; set; }
    public string TableName { get; set; }
}
