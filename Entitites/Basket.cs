using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Api.StudentsManagement.Entitites;

public class Basket
{
  [Key]
  public int Id { get; set; }

  public int Quantity { get; set; }

  public decimal Price { get; set; }

  [ForeignKey("Product")]
  public int ProductId { get; set; }

  public Product? Product { get; set; }
}
