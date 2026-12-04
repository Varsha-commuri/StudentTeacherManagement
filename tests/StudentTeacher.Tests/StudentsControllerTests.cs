using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Moq;
using StudentTeacher.Api.Controllers;
using StudentTeacher.Api.Data;
using StudentTeacher.Api.Models;
using Xunit;
namespace StudentTeacher.Tests;
public sealed class StudentsControllerTests {
 private readonly Mock<IStudentRepository> _repo=new(); private readonly StudentsController _controller;
 public StudentsControllerTests(){_controller=new StudentsController(_repo.Object);}
 private static StudentRecord Sample(int id=1)=>new(){RecordId=id,StudentName="Ananya Rao",Course="Computer Science",Grade="A"};
 [Fact] public async Task GetAll_ReturnsOkWithRecords(){var rows=new List<StudentRecord>{Sample()};_repo.Setup(x=>x.GetAllAsync(It.IsAny<CancellationToken>())).ReturnsAsync(rows);var result=await _controller.GetAll(CancellationToken.None);var ok=Assert.IsType<OkObjectResult>(result);Assert.Same(rows,ok.Value);}
 [Fact] public async Task GetById_InvalidId_ReturnsBadRequest(){var result=await _controller.GetById(0, CancellationToken.None);Assert.IsType<BadRequestObjectResult>(result);_repo.Verify(x=>x.GetByIdAsync(It.IsAny<int>(),It.IsAny<CancellationToken>()),Times.Never);}
 [Fact] public async Task GetById_MissingRecord_ReturnsNotFound(){_repo.Setup(x=>x.GetByIdAsync(99,It.IsAny<CancellationToken>())).ReturnsAsync((StudentRecord?)null);var result=await _controller.GetById(99, CancellationToken.None);Assert.IsType<NotFoundResult>(result);}
 [Fact] public async Task Create_ValidRecord_ReturnsCreatedAtAction(){var item=Sample(0);_repo.Setup(x=>x.CreateAsync(item,It.IsAny<CancellationToken>())).ReturnsAsync(42);var result=await _controller.Create(item, CancellationToken.None);var created=Assert.IsType<CreatedAtActionResult>(result);Assert.Equal(42,((StudentRecord)created.Value!).RecordId);}
 [Fact] public async Task Create_BlankName_ReturnsBadRequest(){var item=Sample();item.StudentName=" ";var result=await _controller.Create(item, CancellationToken.None);Assert.IsType<BadRequestObjectResult>(result);_repo.Verify(x=>x.CreateAsync(It.IsAny<StudentRecord>(),It.IsAny<CancellationToken>()),Times.Never);}
 [Fact] public async Task Update_ExistingRecord_ReturnsNoContent(){var item=Sample();_repo.Setup(x=>x.UpdateAsync(item,It.IsAny<CancellationToken>())).ReturnsAsync(true);var result=await _controller.Update(1,item, CancellationToken.None);Assert.IsType<NoContentResult>(result);}
 [Fact] public async Task Update_MissingRecord_ReturnsNotFound(){var item=Sample(9);_repo.Setup(x=>x.UpdateAsync(item,It.IsAny<CancellationToken>())).ReturnsAsync(false);var result=await _controller.Update(9,item, CancellationToken.None);Assert.IsType<NotFoundResult>(result);}
 [Fact] public async Task Delete_RepositoryException_ReturnsServerError(){_repo.Setup(x=>x.DeleteAsync(1,It.IsAny<CancellationToken>())).ThrowsAsync(new InvalidOperationException("database unavailable"));var result=await _controller.Delete(1, CancellationToken.None);var status=Assert.IsType<ObjectResult>(result);Assert.Equal(500,status.StatusCode);}
 [Fact] public async Task GetAll_SqlException_ReturnsServerError(){var sqlException=CreateSqlException();_repo.Setup(x=>x.GetAllAsync(It.IsAny<CancellationToken>())).ThrowsAsync(sqlException);var result=await _controller.GetAll(CancellationToken.None);var status=Assert.IsType<ObjectResult>(result);Assert.Equal(500,status.StatusCode);}
 [Fact] public void WriteEndpoints_RequireTeacherRole(){
  var type=typeof(StudentsController);
  var create=type.GetMethod(nameof(StudentsController.Create))!.GetCustomAttributes(typeof(AuthorizeAttribute),true).Cast<AuthorizeAttribute>().Single();
  var update=type.GetMethod(nameof(StudentsController.Update))!.GetCustomAttributes(typeof(AuthorizeAttribute),true).Cast<AuthorizeAttribute>().Single();
  var delete=type.GetMethod(nameof(StudentsController.Delete))!.GetCustomAttributes(typeof(AuthorizeAttribute),true).Cast<AuthorizeAttribute>().Single();
  Assert.Equal("Teacher",create.Roles); Assert.Equal("Teacher",update.Roles); Assert.Equal("Teacher",delete.Roles);
 }
 [Fact] public void Controller_RequiresAuthenticationForReadEndpoints(){
  var attribute=typeof(StudentsController).GetCustomAttributes(typeof(AuthorizeAttribute),true).Cast<AuthorizeAttribute>().Single();
  Assert.Null(attribute.Roles);
 }
 private static Microsoft.Data.SqlClient.SqlException CreateSqlException() =>
  (Microsoft.Data.SqlClient.SqlException)System.Runtime.CompilerServices.RuntimeHelpers.GetUninitializedObject(typeof(Microsoft.Data.SqlClient.SqlException));
}
