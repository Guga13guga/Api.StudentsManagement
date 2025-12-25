using Api.StudentsManagement.Database;
using Api.StudentsManagement.Entitites;

namespace Api.StudentsManagement.Services;

public class CategoriesService
{
  private readonly StudentsDbContext _context;

  public CategoriesService()
  {
    _context = new StudentsDbContext();
  }

  public List<Category> GetAll()
  {
    return _context.Categories.ToList();
  }

  public Category Get(int id)
  {
    return _context.Categories.FirstOrDefault(i => i.Id == id);
  }
}
