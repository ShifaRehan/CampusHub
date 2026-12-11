using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CampusHub.Server.Data;
using Microsoft.AspNetCore.Authorization;

namespace CampusHub.Server.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class TimetableController : ControllerBase
{
    private readonly UniversityContext _db;

    public TimetableController(UniversityContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var rows = await _db.VwClassTimetables.ToListAsync();

        var dayOrder = new[] { "Monday", "Tuesday", "Wednesday", "Thursday", "Friday", "Saturday", "Sunday" };

        var sorted = rows
            .OrderBy(r => Array.IndexOf(dayOrder, r.DayOfWeek))
            .ThenBy(r => r.StartTime)
            .ToList();

        return Ok(sorted);
    }
}