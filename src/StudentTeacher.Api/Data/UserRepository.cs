using Microsoft.Data.SqlClient;
using System.Data;
using StudentTeacher.Api.Models;
namespace StudentTeacher.Api.Data;
public sealed class UserRepository(IConfiguration configuration) : IUserRepository {
 private readonly string _cs = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("DefaultConnection is missing.");
 public async Task<int> CreateAsync(RegisterRequest request, string passwordHash, CancellationToken ct = default) {
  await using var con = new SqlConnection(_cs);
  await using var cmd = new SqlCommand("INSERT INTO dbo.Users(Name,DateOfBirth,Designation,Email,PasswordHash) OUTPUT INSERTED.UserId VALUES(@name,@dob,@role,@email,@hash)", con);
  cmd.Parameters.Add("@name", SqlDbType.NVarChar,100).Value=request.Name.Trim(); cmd.Parameters.Add("@dob",SqlDbType.Date).Value=request.DateOfBirth.ToDateTime(TimeOnly.MinValue);
  cmd.Parameters.Add("@role",SqlDbType.NVarChar,20).Value=request.Designation; cmd.Parameters.Add("@email",SqlDbType.NVarChar,256).Value=request.Email.Trim().ToLowerInvariant();
  cmd.Parameters.Add("@hash",SqlDbType.NVarChar,500).Value=passwordHash; await con.OpenAsync(ct); return Convert.ToInt32(await cmd.ExecuteScalarAsync(ct));
 }
 public async Task<UserAccount?> GetByEmailAsync(string email, CancellationToken ct = default) {
  await using var con=new SqlConnection(_cs); await using var cmd=new SqlCommand("SELECT UserId,Name,DateOfBirth,Designation,Email,PasswordHash FROM dbo.Users WHERE Email=@email",con);
  cmd.Parameters.Add("@email",SqlDbType.NVarChar,256).Value=email.Trim().ToLowerInvariant(); await con.OpenAsync(ct); await using var r=await cmd.ExecuteReaderAsync(ct);
  if(!await r.ReadAsync(ct)) return null;
  return new UserAccount(r.GetInt32(0),r.GetString(1),DateOnly.FromDateTime(r.GetDateTime(2)),r.GetString(3),r.GetString(4),r.GetString(5));
 }
}
