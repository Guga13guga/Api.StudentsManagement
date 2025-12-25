using Api.StudentsManagement.Entitites;
using Api.StudentsManagement.Services;
using Microsoft.AspNetCore.Mvc;

namespace Api.StudentsManagement.Controllers;

[Route("api/[controller]")]
[ApiController]
public class StudentsController : ControllerBase
{
  private readonly StudentService _studentService;

  public StudentsController()
  {
    _studentService = new StudentService();
  }

  [HttpGet("AllStudents")]
  public IActionResult GetAllStudents()
  {
    var res = _studentService.GetAllStudents();
    if (res.Any()) return Ok(res);
    return NotFound("Studentebi ar gvyavs sistemashi");
  }

  [HttpGet("GetBy")]
  public IActionResult GetStudent(int id)
  {
    var student = _studentService.GetStudentById(id);
    if (student == null) return NotFound("Msgavsi studenti ar moidzebna");
    return Ok(student);
  }

  [HttpPost("NewStudent")]
  public IActionResult InsertNew(Student req)
  {
    _studentService.InsertNewStudent(req);
    return Ok();
  }

  [HttpDelete("DeleteStudent")]
  public IActionResult Delete(int id)
  {
    _studentService.DeleteStudent(id);
    return Ok();
  }

  [HttpPut("UpdateStudent")]
  public IActionResult Update(int id, Student student)
  {
    _studentService.UpdateStudent(id, student);
    return Ok();
  }

}
