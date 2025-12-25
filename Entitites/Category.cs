using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Api.StudentsManagement.Entitites;

[Table("Categories")]
public class Category
{
  [Key]
  public int Id { get; set; }

  public required string Name { get; set; }

  public List<Product>? Products { get; set; }
}
