using StudentTeacher.Api.Models;
namespace StudentTeacher.Api.Data;
public interface IStudentRepository {
 Task<IReadOnlyList<StudentRecord>> GetAllAsync(CancellationToken ct = default);
 Task<StudentRecord?> GetByIdAsync(int id, CancellationToken ct = default);
 Task<int> CreateAsync(StudentRecord record, CancellationToken ct = default);
 Task<bool> UpdateAsync(StudentRecord record, CancellationToken ct = default);
 Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
