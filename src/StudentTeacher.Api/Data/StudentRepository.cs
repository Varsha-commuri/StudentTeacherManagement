using Microsoft.Data.SqlClient;
using System.Data;
using StudentTeacher.Api.Models;
namespace StudentTeacher.Api.Data;
public sealed class StudentRepository(IConfiguration configuration) : IStudentRepository {
 private readonly string _connectionString = configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("DefaultConnection is missing.");
 public async Task<IReadOnlyList<StudentRecord>> GetAllAsync(CancellationToken ct = default) {
  var items = new List<StudentRecord>();
  await using var connection = new SqlConnection(_connectionString);
  await using var command = new SqlCommand("SELECT RecordId, StudentName, Course, Grade FROM dbo.StudentRecords ORDER BY RecordId", connection);
  await connection.OpenAsync(ct); await using var reader = await command.ExecuteReaderAsync(ct);
  while (await reader.ReadAsync(ct)) items.Add(Map(reader));
  return items;
 }
 public async Task<StudentRecord?> GetByIdAsync(int id, CancellationToken ct = default) {
  await using var connection = new SqlConnection(_connectionString);
  await using var command = new SqlCommand("SELECT RecordId, StudentName, Course, Grade FROM dbo.StudentRecords WHERE RecordId=@id", connection);
  command.Parameters.Add("@id", SqlDbType.Int).Value = id;
  await connection.OpenAsync(ct); await using var reader = await command.ExecuteReaderAsync(ct);
  return await reader.ReadAsync(ct) ? Map(reader) : null;
 }
 public async Task<int> CreateAsync(StudentRecord record, CancellationToken ct = default) {
  await using var connection = new SqlConnection(_connectionString);
  await using var command = new SqlCommand("INSERT INTO dbo.StudentRecords(StudentName,Course,Grade) OUTPUT INSERTED.RecordId VALUES(@name,@course,@grade)", connection);
  AddRecordParameters(command, record); await connection.OpenAsync(ct);
  return Convert.ToInt32(await command.ExecuteScalarAsync(ct));
 }
 public async Task<bool> UpdateAsync(StudentRecord record, CancellationToken ct = default) {
  await using var connection = new SqlConnection(_connectionString);
  await using var command = new SqlCommand("UPDATE dbo.StudentRecords SET StudentName=@name, Course=@course, Grade=@grade, UpdatedAt=SYSUTCDATETIME() WHERE RecordId=@id", connection);
  AddRecordParameters(command, record); command.Parameters.Add("@id", SqlDbType.Int).Value = record.RecordId;
  await connection.OpenAsync(ct); return await command.ExecuteNonQueryAsync(ct) == 1;
 }
 public async Task<bool> DeleteAsync(int id, CancellationToken ct = default) {
  await using var connection = new SqlConnection(_connectionString);
  await using var command = new SqlCommand("DELETE FROM dbo.StudentRecords WHERE RecordId=@id", connection);
  command.Parameters.Add("@id", SqlDbType.Int).Value = id;
  await connection.OpenAsync(ct); return await command.ExecuteNonQueryAsync(ct) == 1;
 }
 private static void AddRecordParameters(SqlCommand command, StudentRecord record) {
  command.Parameters.Add("@name", SqlDbType.NVarChar, 120).Value = record.StudentName;
  command.Parameters.Add("@course", SqlDbType.NVarChar, 120).Value = record.Course;
  command.Parameters.Add("@grade", SqlDbType.NVarChar, 20).Value = record.Grade;
 }
 private static StudentRecord Map(SqlDataReader reader) => new() { RecordId=reader.GetInt32(0), StudentName=reader.GetString(1), Course=reader.GetString(2), Grade=reader.GetString(3) };
}
