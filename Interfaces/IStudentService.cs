using WebApplication3.Models;
namespace WebApplication3.Interfaces
{
    public interface IStudentService
    {
        List<Student> GetAllStudents();
        Student GetStudentById(int id);
        void AddStudent(Student student);

    }
}