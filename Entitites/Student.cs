using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Api.StudentsManagement.Entitites;

[Table("Students")]
public class Student
{
  [Key]
  public int Id { get; set; }

  public required string  Name { get; set; }

  public required string Surname { get; set; }

  [Range(18,120)]
  public int Age { get; set; }

  public string? PhoneNumber { get; set; }

  public string? Email { get; set; }
}
