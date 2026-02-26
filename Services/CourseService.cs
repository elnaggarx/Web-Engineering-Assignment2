using WebApplication3.Interfaces;
using WebApplication3.Models;
namespace WebApplication3.Services{
    public class CourseService : ICourseService
    {
        private readonly List<Course> _courses;

        public CourseService()
        {
            _courses = new List<Course>
            {
                new Course { Id = 1, Name = "Math", Room=101 },
                new Course { Id = 2, Name = "Physics", Room=102 },
                new Course { Id = 3, Name = "Chemistry", Room=103 }
            };
        }

        public List<Course> GetAllCourses()
        {
            return _courses;
        }

        public Course GetCourseById(int id)
        {
            return _courses.FirstOrDefault(c => c.Id == id);
        }

        public void AddCourse(Course course)
        {
            _courses.Add(course);
        }
    }
}