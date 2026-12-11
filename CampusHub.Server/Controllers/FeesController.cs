using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CampusHub.Server.Data;
using Microsoft.AspNetCore.Authorization;

namespace CampusHub.Server.Controllers;

[Authorize(Roles = "Admin,Accountant")]
[ApiController]
[Route("api/fees")]
public class FeesController : ControllerBase
{
    private readonly UniversityContext _db;

    public FeesController(UniversityContext db)
    {
        _db = db;
    }

    [HttpGet("defaulters")]
    public async Task<IActionResult> GetDefaulters()
    {
        var rows = await _db.VwFeeDefaulters
            .OrderByDescending(f => f.Balance)
            .ToListAsync();

        return Ok(rows);
    }
}