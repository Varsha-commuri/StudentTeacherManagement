using System.ComponentModel.DataAnnotations;
namespace StudentTeacher.Api.Models;
public sealed class RegisterRequest {
 [Required, StringLength(100, MinimumLength=2)] public string Name { get; set; } = string.Empty;
 [Required] public DateOnly DateOfBirth { get; set; }
 [Required, RegularExpression("^(Student|Teacher)$")] public string Designation { get; set; } = "Student";
 [Required, EmailAddress, StringLength(256)] public string Email { get; set; } = string.Empty;
 [Required, MinLength(8), StringLength(100)] public string Password { get; set; } = string.Empty;
}
public sealed class LoginRequest { [Required, EmailAddress] public string Email { get; set; } = string.Empty; [Required] public string Password { get; set; } = string.Empty; }
public sealed record AuthResponse(string Token, string Name, string Role, string Email);
public sealed record UserAccount(int UserId, string Name, DateOnly DateOfBirth, string Designation, string Email, string PasswordHash);
