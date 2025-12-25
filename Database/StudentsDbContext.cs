using Api.StudentsManagement.Entitites;
using Microsoft.EntityFrameworkCore;

namespace Api.StudentsManagement.Database;

public class StudentsDbContext : DbContext
{
  public DbSet<Student> Students { get; set; }

  public DbSet<Product> Products { get; set; }

  public DbSet<Category> Categories { get; set; }

  public DbSet<Basket> Baskets { get; set; }

  protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
  {
    optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=StudentManagement;Trusted_Connection=true;TrustServerCertificate=true;");
  }
}
