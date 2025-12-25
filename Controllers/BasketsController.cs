using Api.StudentsManagement.Entitites;
using Api.StudentsManagement.Services;
using Microsoft.AspNetCore.Mvc;

namespace Api.StudentsManagement.Controllers;

[Route("api/[controller]")]
[ApiController]
public class BasketsController : ControllerBase
{
  private readonly BasketService _basketService;

  public BasketsController()
  {
      _basketService = new BasketService();
  }

  [HttpPost("AddToBasket")]
  public IActionResult AddNew(Basket basket)
  {
    _basketService.AddNew(basket);
    return Ok();
  }

  [HttpDelete("DeleteProduct/{id}")]
  public IActionResult DeleteBasket(int id)
  {
    _basketService.Delete(id);
    return Ok();
  }

  [HttpGet("GetAll")]
  public IActionResult GetAll()
  {
    return Ok(_basketService.GetAll());
  }

  [HttpPut("UpdateBasket")]
  public IActionResult Update(Basket basket)
  {
    _basketService.Update(basket.Id, basket);
    return Ok();
  }

}
