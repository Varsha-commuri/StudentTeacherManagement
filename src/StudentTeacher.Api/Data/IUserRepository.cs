using StudentTeacher.Api.Models;
namespace StudentTeacher.Api.Data;
public interface IUserRepository { Task<int> CreateAsync(RegisterRequest request, string passwordHash, CancellationToken ct = default); Task<UserAccount?> GetByEmailAsync(string email, CancellationToken ct = default); }
