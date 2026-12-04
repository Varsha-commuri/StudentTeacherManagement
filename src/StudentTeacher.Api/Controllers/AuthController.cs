using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using StudentTeacher.Api.Models;
using StudentTeacher.Api.Security;
namespace StudentTeacher.Api.Controllers;
[ApiController, Route("api/[controller]")]
public sealed class AuthController(IAuthService auth) : ControllerBase {
 [HttpPost("register")] public async Task<IActionResult> Register(RegisterRequest request,CancellationToken ct) { if(!ModelState.IsValid) return ValidationProblem(ModelState); if(request.DateOfBirth>=DateOnly.FromDateTime(DateTime.UtcNow)) return BadRequest(new { message="Date of birth must be in the past." }); try { return Ok(await auth.RegisterAsync(request,ct)); } catch(SqlException ex) when(ex.Number==2627 || ex.Number==2601) { return Conflict(new { message="An account with this email already exists." }); } catch(Exception) { return StatusCode(500,new { message="Registration failed." }); } }
 [HttpPost("login")] public async Task<IActionResult> Login(LoginRequest request,CancellationToken ct) { if(!ModelState.IsValid) return ValidationProblem(ModelState); try { var result=await auth.LoginAsync(request,ct); return result is null ? Unauthorized(new { message="Invalid email or password." }) : Ok(result); } catch(Exception) { return StatusCode(500,new { message="Login failed." }); } }
}
