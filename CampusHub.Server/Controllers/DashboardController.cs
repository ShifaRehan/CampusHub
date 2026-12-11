using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CampusHub.Server.Data;
using Microsoft.AspNetCore.Authorization;

namespace CampusHub.Server.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class DashboardController : ControllerBase
{
    private readonly UniversityContext _db;

    public DashboardController(UniversityContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetSummary()
    {
        return Ok(new
        {
            students = await _db.Students.CountAsync(),
            courses = await _db.Courses.CountAsync(),
            employees = await _db.Employees.CountAsync(),
            defaulters = await _db.VwFeeDefaulters.CountAsync()
        });
    }
}