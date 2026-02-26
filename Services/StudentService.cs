using WebApplication3.Interfaces;
using WebApplication3.Models;
namespace WebApplication3.Services
{
    public class StudentService : IStudentService
    {
        private readonly List<Student> _students;

        public StudentService()
        {
            _students = new List<Student>
            {
                new Student { Id = 1, Name = "Mohamed", Email="Mohamed@gmail.com", Phone="01000000000" },
                new Student { Id = 2, Name = "Ahmed", Email="Ahmed@gmail.com", Phone="01100000000" },
                new Student  { Id = 3, Name = "Ali", Email="Ali@gmail.com", Phone="01200000000" }
            };
        }

        public List<Student> GetAllStudents()
        {
            return _students;
        }

        public Student GetStudentById(int id)
        {
            return _students.FirstOrDefault(s => s.Id == id);
        }

        public void AddStudent(Student student)
        {
            student.Id = _students.Max(s => s.Id) + 1;
            _students.Add(student);
        }
    }
}