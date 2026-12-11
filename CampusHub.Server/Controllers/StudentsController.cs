using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CampusHub.Server.Data;
using Microsoft.AspNetCore.Authorization;

namespace CampusHub.Server.Controllers;

[Authorize(Roles = "Admin,Registrar,Teacher")]
[ApiController]
[Route("api/[controller]")]
public class StudentsController : ControllerBase
{
    private readonly UniversityContext _db;

    public StudentsController(UniversityContext db)
    {
        _db = db;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var students = await _db.Students
            .Select(s => new
            {
                s.StudentId,
                s.RollNumber,
                Name = s.Person.FirstName + " " + s.Person.LastName,
                Program = s.Program.Name,
                s.Status
            })
            .ToListAsync();

        return Ok(students);
    }
}
