using Api.StudentsManagement.Services;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Api.StudentsManagement.Controllers;

[Route("api/[controller]")]
[ApiController]
public class ProductsController : ControllerBase
{
  private readonly ProductService _productService;

  public ProductsController()
  {
      _productService = new ProductService();
  }

  [HttpGet("GetAll")]
  public IActionResult GetAll()
  {
    var res = _productService.GetAll();
    if (res.Any()) return Ok(res);
    return NotFound("Ver vipove veraferi");
  }

  [HttpGet("GetFiltered")]
  public IActionResult GetFiltered(bool vegeterian,bool nuts,string spiciness,int categoryId)
  {
    var res = _productService.GetAll();
    if(vegeterian && res.Any())
    {
      res = res.Where(i => i.Vegeterian == true).ToList();
    }

    if (nuts && res.Any())
    {
      res = res.Where(i => i.Nuts == true).ToList();
    }

    if(!string.IsNullOrEmpty(spiciness))
    {
      res = res.Where(i=>i.Spiciness==spiciness.ToString()).ToList();
    }

    if (categoryId > 0)
    {
      res = res.Where(i => i.CategoryId == categoryId).ToList();
    }

    if (res.Any()) return Ok(res);
    return NotFound("Ver vipove veraferi");
  }
}
