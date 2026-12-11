using Microsoft.AspNetCore.Mvc;
using CampusHub.Server.Services;
using Microsoft.AspNetCore.Authorization;

namespace CampusHub.Server.Controllers;


[Authorize]
[ApiController]
[Route("api/lookups")]
public class LookupsController : ControllerBase
{
    private readonly SqlRunner _sql;

    public LookupsController(SqlRunner sql)
    {
        _sql = sql;
    }

    [HttpGet("programs")]
    [Authorize(Roles = "Admin,Registrar")]
    public async Task<IActionResult> Programs() =>
        Ok(await _sql.QueryAsync(
            "SELECT ProgramID AS id, Name AS label FROM Academic.Program ORDER BY Name"));

    [HttpGet("students")]
    [Authorize(Roles = "Admin,Registrar")]
    public async Task<IActionResult> Students() =>
        Ok(await _sql.QueryAsync(
            @"SELECT s.StudentID AS id,
                     s.RollNumber + ' - ' + p.FirstName + ' ' + ISNULL(p.LastName, '') AS label
              FROM People.Student s
              JOIN People.Person p ON p.PersonID = s.PersonID
              WHERE s.Status = 'Active'
              ORDER BY s.RollNumber"));

    [HttpGet("offerings")]
    [Authorize(Roles = "Admin,Registrar")]
    public async Task<IActionResult> Offerings() =>
        Ok(await _sql.QueryAsync(
            @"SELECT o.OfferingID AS id,
                     c.Code + ' - ' + c.Title + ' (' + sem.Name + ')' AS label
              FROM Enrollment.CourseOffering o
              JOIN Academic.Course c       ON c.CourseID = o.CourseID
              JOIN Enrollment.Semester sem ON sem.SemesterID = o.SemesterID
              WHERE sem.IsActive = 1
              ORDER BY c.Code"));

    [HttpGet("open-invoices")]
    [Authorize(Roles = "Admin,Accountant")]
    public async Task<IActionResult> OpenInvoices() =>
        Ok(await _sql.QueryAsync(
            @"SELECT i.InvoiceID AS id,
                     s.RollNumber + ' - balance ' + CAST(i.Amount - ISNULL(p.Paid, 0) AS VARCHAR(20)) AS label
              FROM Finance.Invoice i
              JOIN People.Student s ON s.StudentID = i.StudentID
              LEFT JOIN (SELECT InvoiceID, SUM(AmountPaid) AS Paid
                         FROM Finance.Payment GROUP BY InvoiceID) p ON p.InvoiceID = i.InvoiceID
              WHERE i.Status <> 'Paid'
              ORDER BY s.RollNumber"));
}