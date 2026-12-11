using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using CampusHub.Server.Services;

namespace CampusHub.Server.Controllers;

public record LoginRequest(string Username, string Password);

[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly SqlRunner _sql;

    public AuthController(SqlRunner sql)
    {
        _sql = sql;
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<IActionResult> Login(LoginRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.Username) || string.IsNullOrEmpty(request.Password))
            return BadRequest(new { message = "Username and password are required." });

        var username = request.Username.Trim();

        var users = await _sql.QueryAsync(
            @"SELECT u.UserID AS id, u.PasswordHash AS hash, u.IsActive AS active,
                     p.FirstName + ' ' + ISNULL(p.LastName, '') AS fullName
              FROM Security.AppUser u
              JOIN People.Person p ON p.PersonID = u.PersonID
              WHERE u.Username = @u",
            SqlRunner.P("@u", username));

        var user = users.FirstOrDefault();

        // Database mein password HASHBYTES('SHA2_256') se bana tha, wahi hash yahan nikalte hain
        var hash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(request.Password)));

        var valid = user != null
            && Convert.ToBoolean(user["active"])
            && string.Equals(user["hash"] as string, hash, StringComparison.OrdinalIgnoreCase);

        // Ghalat username aur ghalat password, dono ka ek hi message
        if (!valid)
            return Unauthorized(new { message = "Invalid username or password." });

        var userId = Convert.ToInt32(user!["id"]);
        var fullName = user["fullName"]?.ToString() ?? username;

        var roleRows = await _sql.QueryAsync(
            @"SELECT r.RoleName AS name
              FROM Security.UserRole ur
              JOIN Security.Role r ON r.RoleID = ur.RoleID
              WHERE ur.UserID = @id",
            SqlRunner.P("@id", userId));

        var roles = roleRows.Select(r => r["name"]?.ToString() ?? "").ToList();

        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, userId.ToString()),
            new(ClaimTypes.Name, username),
            new("fullName", fullName)
        };
        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(
            CookieAuthenticationDefaults.AuthenticationScheme,
            new ClaimsPrincipal(identity));

        return Ok(new { username, fullName, roles });
    }

    [HttpPost("logout")]
    [AllowAnonymous]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return Ok(new { message = "Logged out." });
    }

    [HttpGet("me")]
    [Authorize]
    public IActionResult Me()
    {
        return Ok(new
        {
            username = User.Identity?.Name,
            fullName = User.FindFirst("fullName")?.Value,
            roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).ToList()
        });
    }
}