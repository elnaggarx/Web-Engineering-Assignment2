using WebApplication3.Models;
namespace WebApplication3.Interfaces
{
    public interface ICourseService
    {
        List<Course> GetAllCourses();
        Course GetCourseById(int id);
        void AddCourse(Course course);
    }
}