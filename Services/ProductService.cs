using Api.StudentsManagement.Database;
using Api.StudentsManagement.Entitites;

namespace Api.StudentsManagement.Services;

public class ProductService
{
  private readonly StudentsDbContext _context;

  public ProductService()
  {
    _context = new StudentsDbContext();
  }

  public List<Product> GetAll()
  {
    return _context.Products.ToList();
  }

}
