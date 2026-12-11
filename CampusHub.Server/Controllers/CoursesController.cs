using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CampusHub.Server.Data;
using Microsoft.AspNetCore.Authorization;

namespace CampusHub.Server.Controllers;

[Authorize]
[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly UniversityContext _db;

    public CoursesController(UniversityContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var courses = await _db.Courses
            .OrderBy(c => c.Code)
            .Select(c => new
            {
                c.CourseId,
                c.Code,
                c.Title,
                c.CreditHours,
                Department = c.Department.Name
            })
            .ToListAsync();

        return Ok(courses);
    }
}