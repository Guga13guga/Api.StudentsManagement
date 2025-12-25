using Api.StudentsManagement.Services;
using Microsoft.AspNetCore.Mvc;

namespace Api.StudentsManagement.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CategoriesController : ControllerBase
{
  private readonly CategoriesService _categories;

  public CategoriesController()
  {
    _categories = new CategoriesService();
  }

  [HttpGet("GetAll")]
  public IActionResult GetAll()
  {
    var categories = _categories.GetAll();
    if (categories == null)
    {
      return NotFound("no category found");
    }
    return Ok(categories);
  }

  [HttpGet("GetCategory/{id}")]
  public IActionResult Get(int id)
  {
    var res = _categories.Get(id);
    if (res is null) return NotFound("no data found");
    return Ok(res);
  }
}
