using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using CampusHub.Server.Services;
using Microsoft.AspNetCore.Authorization;

namespace CampusHub.Server.Controllers;

public record RegisterStudentRequest(
    string FirstName, string? LastName, string Cnic, DateTime Dob,
    string Gender, string Email, string? Phone, int ProgramId);

public record EnrollRequest(int StudentId, int OfferingId);

public record PaymentRequest(int InvoiceId, decimal Amount, string Method);

[Authorize]
[ApiController]
[Route("api/operations")]
public class OperationsController : ControllerBase
{
    private readonly SqlRunner _sql;

    public OperationsController(SqlRunner sql)
    {
        _sql = sql;
    }

    [HttpPost("register-student")]
    [Authorize(Roles = "Admin,Registrar")]
    public Task<IActionResult> RegisterStudent(RegisterStudentRequest r) =>
        Run("Student registered.", () => _sql.ExecProcAsync("People.sp_RegisterStudent",
            SqlRunner.P("@FirstName", r.FirstName),
            SqlRunner.P("@LastName", r.LastName),
            SqlRunner.P("@CNIC", r.Cnic),
            SqlRunner.P("@DOB", r.Dob),
            SqlRunner.P("@Gender", r.Gender),
            SqlRunner.P("@Email", r.Email),
            SqlRunner.P("@Phone", r.Phone),
            SqlRunner.P("@ProgramID", r.ProgramId)));

    [HttpPost("enroll")]
    [Authorize(Roles = "Admin,Registrar")]
    public Task<IActionResult> Enroll(EnrollRequest r) =>
        Run("Enrollment successful.", () => _sql.ExecProcAsync("Enrollment.sp_EnrollInCourse",
            SqlRunner.P("@StudentID", r.StudentId),
            SqlRunner.P("@OfferingID", r.OfferingId)));

    [HttpPost("record-payment")]
    [Authorize(Roles = "Admin,Accountant")]
    public Task<IActionResult> RecordPayment(PaymentRequest r) =>
        Run("Payment recorded.", () => _sql.ExecProcAsync("Finance.sp_RecordPayment",
            SqlRunner.P("@InvoiceID", r.InvoiceId),
            SqlRunner.P("@Amount", r.Amount),
            SqlRunner.P("@Method", r.Method)));

    private async Task<IActionResult> Run(
        string successMessage, Func<Task<List<Dictionary<string, object?>>>> action)
    {
        try
        {
            var rows = await action();
            return Ok(new { message = successMessage, result = rows.FirstOrDefault() });
        }
        catch (SqlException ex)
        {
            return BadRequest(new { message = FriendlyMessage(ex) });
        }
    }

    private static string FriendlyMessage(SqlException ex) => ex.Number switch
    {
        >= 50000 => ex.Message,
        2627 or 2601 => "Duplicate value: CNIC, email or roll number already exists.",
        547 => "A value was rejected by a database rule (check CNIC is 13 digits, gender is M/F/O, email format).",
        _ => "Database error. Please check the input and try again."
    };
}