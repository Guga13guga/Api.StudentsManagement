using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Api.StudentsManagement.Entitites;

[Table("Products")]
public class Product
{
  [Key]
  public int Id { get; set; }

  public required string Name { get; set; }

  public decimal Price { get; set; }

  public bool Nuts { get; set; }

  public string? Image { get; set; }

  public bool? Vegeterian { get; set; }

  public string? Spiciness { get; set; }

  [ForeignKey("Category")]
  public int CategoryId { get; set; }

  public Category? Category { get; set; }

  public List<Basket>? Baskets { get; set; }
}
