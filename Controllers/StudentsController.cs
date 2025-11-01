using Microsoft.AspNetCore.Mvc;
using University.API.Models;
using University.API.Models.DTOs;
using University.API.Services;

namespace University.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class StudentsController : ControllerBase
    {
        // Inject IStudentService i.e hold the instance of StudentService
        private readonly IStudentService _studentService;

        // Constructor injection
        public StudentsController(IStudentService studentService)
        {
            _studentService = studentService;
        }

        // GET: api/students
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Student>>> GetStudents()
        {
            var students = await _studentService.GetAllStudentsAsync();
            return Ok(students);
        }

        // GET: api/students/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Student>> GetStudent(int id)
        {
            var student = await _studentService.GetStudentAsync(id);
            
            if (student == null)
            {
                return NotFound(new { Message = $"Student with ID {id} not found" });
            }

            return Ok(student);
        }

        // POST: api/students
        [HttpPost]
        public async Task<ActionResult<Student>> CreateStudent(CreateStudentDto studentDto)
        {
            try
            {
                var student = await _studentService.CreateStudentAsync(studentDto);
                return CreatedAtAction(nameof(GetStudent), new { id = student.Id }, student);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }

        // PUT: api/students/5
        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateStudent(int id, UpdateStudentDto studentDto)
        {
            try
            {
                var updatedStudent = await _studentService.UpdateStudentAsync(id, studentDto);
                return Ok(updatedStudent);
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { Error = ex.Message });
            }
        }

        // DELETE: api/students/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteStudent(int id)
        {
            var result = await _studentService.DeleteStudentAsync(id);
            
            if (!result)
            {
                return NotFound(new { Message = $"Student with ID {id} not found" });
            }

            return NoContent();
        }

        // GET: api/students/search?email=john
        [HttpGet("search")]
        public async Task<ActionResult<IEnumerable<Student>>> SearchStudents([FromQuery] string email)
        {
            var students = await _studentService.SearchStudentsByEmailAsync(email);
            return Ok(students);
        }
    }
}