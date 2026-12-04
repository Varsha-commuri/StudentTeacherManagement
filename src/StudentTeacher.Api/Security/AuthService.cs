using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using StudentTeacher.Api.Data;
using StudentTeacher.Api.Models;
namespace StudentTeacher.Api.Security;
public sealed class AuthService(IUserRepository users, IPasswordHasher hasher, IConfiguration config) : IAuthService {
 public async Task<AuthResponse> RegisterAsync(RegisterRequest request,CancellationToken ct=default) { var hash=hasher.Hash(request.Password); await users.CreateAsync(request,hash,ct); return CreateToken(request.Name,request.Email.Trim().ToLowerInvariant(),request.Designation); }
 public async Task<AuthResponse?> LoginAsync(LoginRequest request,CancellationToken ct=default) { var user=await users.GetByEmailAsync(request.Email,ct); if(user is null || !hasher.Verify(request.Password,user.PasswordHash)) return null; return CreateToken(user.Name,user.Email,user.Designation); }
 private AuthResponse CreateToken(string name,string email,string role) { var section=config.GetSection("Jwt"); var key=new SymmetricSecurityKey(Encoding.UTF8.GetBytes(section["Key"]!)); var creds=new SigningCredentials(key,SecurityAlgorithms.HmacSha256);
  var claims=new[]{new Claim(ClaimTypes.Name,name),new Claim(ClaimTypes.Email,email),new Claim(ClaimTypes.Role,role)};
  var token=new JwtSecurityToken(section["Issuer"],section["Audience"],claims,DateTime.UtcNow,DateTime.UtcNow.AddHours(4),creds);
  return new AuthResponse(new JwtSecurityTokenHandler().WriteToken(token),name,role,email);
 }
}
