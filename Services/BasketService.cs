using Api.StudentsManagement.Database;
using Api.StudentsManagement.Entitites;

namespace Api.StudentsManagement.Services;

public class BasketService
{
  private readonly StudentsDbContext _context;

  public BasketService()
  {
    _context = new StudentsDbContext();
  }

  public List<Basket> GetAll()
  {
    return _context.Baskets.ToList();
  }

  public void AddNew(Basket basket)
  {
    _context.Baskets.Add(basket);
    _context.SaveChanges();
  }

  public void Update(int id,Basket basket)
  {
    var exist = _context.Baskets. FirstOrDefault(x => x.Id == id);
    if (exist != null)
    {
      exist.Price = basket.Price;
      exist.Quantity = basket.Quantity;
      exist.ProductId = basket.ProductId;
      _context.SaveChanges();
    }
  }

  public void Delete(int id)
  {
    var exist = _context.Baskets.FirstOrDefault(i => i.Id == id);
    if (exist != null)
    {
      _context.Baskets.Remove(exist);
      _context.SaveChanges();
    }
  }
}
