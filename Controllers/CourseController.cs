using Microsoft.AspNetCore.Mvc;
using WebApplication3.Interfaces;
using WebApplication3.Models;

namespace WebApplication3.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CourseController : ControllerBase
{
    private readonly ICourseService _courseService;

    public CourseController(ICourseService courseService)
    {
        _courseService = courseService;
    }

    [HttpGet]
    public IActionResult GetAllCourses()
    {
        return Ok(_courseService.GetAllCourses());
    }

    [HttpGet("{id}")]
    public IActionResult GetCourseById(int id)
    {
        var course = _courseService.GetCourseById(id);
        if (course == null)
        {
            return NotFound();
        }
        return Ok(course);
    }

    [HttpPost]
    public IActionResult AddCourse(Course course)
    {
        _courseService.AddCourse(course);
        return CreatedAtAction(nameof(GetCourseById), new { id = course.Id }, course);
    }
}