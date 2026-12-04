namespace StudentTeacher.Api.Models;
public sealed class StudentRecord {
 public int RecordId { get; set; }
 public string StudentName { get; set; } = string.Empty;
 public string Course { get; set; } = string.Empty;
 public string Grade { get; set; } = string.Empty;
}
