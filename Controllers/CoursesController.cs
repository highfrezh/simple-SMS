using Microsoft.AspNetCore.Mvc;
using University.API.Models;
using University.API.Models.DTOs;
using University.API.Services;

namespace University.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CoursesController : ControllerBase
    {
        // Inject ICourseService i.e hold the instance of CourseService
        private readonly ICourseService _courseService;

        // Constructor injection
        public CoursesController(ICourseService courseService)
        {
            _courseService = courseService;
        }

        // GET: api/courses
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Course>>> GetCourses()
        {
            var courses = await _courseService.GetAllCoursesAsync();
            return Ok(courses);
        }

        // GET: api/courses/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Course>> GetCourse(int id)
        {
            var course = await _courseService.GetCourseAsync(id);
            
            if (course == null)
            {
                return NotFound(new { Message = $"Course with ID {id} not found" });
            }

            return Ok(course);
        }

        // POST: api/courses
        [HttpPost]
        public async Task<ActionResult<Course>> CreateCourse(CreateCourseDto courseDto)
        {
            try
            {
                var course = await _courseService.CreateCourseAsync(courseDto);
                return CreatedAtAction(nameof(GetCourse), new { id = course.CourseId }, course);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }

        // PUT: api/courses/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateCourse(int id, UpdateCourseDto courseDto)
        {
            try
            {
                var updatedCourse = await _courseService.UpdateCourseAsync(id, courseDto);
                return Ok(updatedCourse);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Error = ex.Message });
            }
        }

        // DELETE: api/courses/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteCourse(int id)
        {
            var result = await _courseService.DeleteCourseAsync(id);
            
            if (!result)
            {
                return NotFound(new { Message = $"Course with ID {id} not found" });
            }

            return NoContent();
        }

        // GET: api/courses/search?title=math
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<Course>>> SearchCourses([FromQuery] string title)
        {
            var courses = await _courseService.SearchCoursesByTitleAsync(title);
            return Ok(courses);
        }
    }
}