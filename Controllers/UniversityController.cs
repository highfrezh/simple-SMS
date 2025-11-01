using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using University.API.Data;
using University.API.Models;

namespace University.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class UniversityController : ControllerBase
    {
        private readonly UniversityDbContext _context;

        public UniversityController(UniversityDbContext context)
        {
            _context = context;
        }

        [HttpGet("test-database")]
        public async Task<IActionResult> TestDatabase()
        {
            try
            {
                // Test if database can be connected and queried
                var studentCount = await _context.Students.CountAsync();
                var courseCount = await _context.Courses.CountAsync();
                
                return Ok(new 
                { 
                    Message = "✅ Database is working!",
                    StudentsTable = $"{studentCount} students",
                    CoursesTable = $"{courseCount} courses",
                    DatabaseName = _context.Database.GetDbConnection().Database
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { Error = ex.Message });
            }
        }
    }
}