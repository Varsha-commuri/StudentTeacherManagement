using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using StudentTeacher.Api.Data;
using StudentTeacher.Api.Models;
namespace StudentTeacher.Api.Controllers;
[ApiController, Route("api/[controller]"), Authorize]
public sealed class StudentsController(IStudentRepository repository) : ControllerBase {
 [HttpGet] public async Task<IActionResult> GetAll(CancellationToken ct) { try { return Ok(await repository.GetAllAsync(ct)); } catch(Exception) { return StatusCode(500,new { message="Unable to retrieve student records." }); } }
 [HttpGet("{id:int}")] public async Task<IActionResult> GetById(int id,CancellationToken ct) { if(id<=0) return BadRequest(new { message="Id must be positive." }); try { var item=await repository.GetByIdAsync(id,ct); return item is null ? NotFound() : Ok(item); } catch(Exception) { return StatusCode(500,new { message="Unable to retrieve the record." }); } }
 [HttpPost, Authorize(Roles="Teacher")] public async Task<IActionResult> Create(StudentRecord record,CancellationToken ct) { var error=Validate(record,false); if(error is not null) return BadRequest(new { message=error }); try { var id=await repository.CreateAsync(record,ct); record.RecordId=id; return CreatedAtAction(nameof(GetById),new { id },record); } catch(Exception) { return StatusCode(500,new { message="Unable to create the record." }); } }
 [HttpPut("{id:int}"), Authorize(Roles="Teacher")] public async Task<IActionResult> Update(int id,StudentRecord record,CancellationToken ct) { if(id<=0 || record.RecordId!=0 && record.RecordId!=id) return BadRequest(new { message="Invalid record id." }); record.RecordId=id; var error=Validate(record,false); if(error is not null) return BadRequest(new { message=error }); try { return await repository.UpdateAsync(record,ct) ? NoContent() : NotFound(); } catch(Exception) { return StatusCode(500,new { message="Unable to update the record." }); } }
 [HttpDelete("{id:int}"), Authorize(Roles="Teacher")] public async Task<IActionResult> Delete(int id,CancellationToken ct) { if(id<=0) return BadRequest(new { message="Id must be positive." }); try { return await repository.DeleteAsync(id,ct) ? NoContent() : NotFound(); } catch(Exception) { return StatusCode(500,new { message="Unable to delete the record." }); } }
 private static string? Validate(StudentRecord? r,bool allowEmpty) { if(r is null) return "Request body is required."; if(string.IsNullOrWhiteSpace(r.StudentName) || r.StudentName.Length>120) return "Student name is required (maximum 120 characters)."; if(string.IsNullOrWhiteSpace(r.Course) || r.Course.Length>120) return "Course is required (maximum 120 characters)."; if(string.IsNullOrWhiteSpace(r.Grade) || r.Grade.Length>20) return "Grade is required (maximum 20 characters)."; return null; }
}
