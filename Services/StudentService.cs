using Api.StudentsManagement.Database;
using Api.StudentsManagement.Entitites;

namespace Api.StudentsManagement.Services;

public class StudentService
{
  private readonly StudentsDbContext _context;

  public StudentService()
  {
    _context = new StudentsDbContext();
  }

  public void InsertNewStudent(Student student)
  {
    if (_context.Students.Any(i => i.Id == student.Id))
    {
      throw new ArgumentException("Such student already exist");
    }

    _context.Students.Add(student);
    _context.SaveChanges();
  }

  public List<Student> GetAllStudents()
  {
    return _context.Students.ToList();
  }

  public Student GetStudentById(int id)
  {
    return _context.Students.SingleOrDefault(i => i.Id == id);
  }

  public void DeleteStudent(int id)
  {
    var student = GetStudentById(id);
    if (student != null)
    {
      _context.Students.Remove(student);
      _context.SaveChanges();
    }
  }

  public void UpdateStudent(int id, Student studentUpdated)
  {
    var student = _context.Students.FirstOrDefault(i => i.Id == id);
    if (student is null) throw new ArgumentNullException(nameof(student));

    student.Surname = studentUpdated.Surname;
    student.PhoneNumber = studentUpdated.PhoneNumber;
    student.Age = studentUpdated.Age;
    student.Email = studentUpdated.Email;
    student.Name = studentUpdated.Name;
    _context.SaveChanges();
  }
}
