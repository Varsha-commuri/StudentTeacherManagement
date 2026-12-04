using StudentTeacher.Api.Models;
namespace StudentTeacher.Api.Security;
public interface IAuthService { Task<AuthResponse?> LoginAsync(LoginRequest request, CancellationToken ct = default); Task<AuthResponse> RegisterAsync(RegisterRequest request, CancellationToken ct = default); }
