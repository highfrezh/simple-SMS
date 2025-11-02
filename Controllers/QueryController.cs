using Microsoft.AspNetCore.Mvc;
using University.API.Services;

namespace University.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class QueryController : ControllerBase
    {
        private readonly IQueryService _queryService;

        public QueryController(IQueryService queryService)
        {
            _queryService = queryService;
        }

        // GET: api/query/students-with-enrollments
        [HttpGet("students-with-enrollments")]
        public async Task<IActionResult> GetStudentsWithEnrollments()
        {
            var students = await _queryService.GetStudentsWithEnrollmentsAsync();
            return Ok(students);
        }

        // GET: api/query/student-details/5
        [HttpGet("student-details/{id}")]
        public async Task<IActionResult> GetStudentWithDetails(int id)
        {
            var student = await _queryService.GetStudentWithDetailsAsync(id);
            if (student == null)
                return NotFound(new { Message = $"Student with ID {id} not found" });
            
            return Ok(student);
        }

        // GET: api/query/student-summary
        [HttpGet("student-summary")]
        public async Task<IActionResult> GetStudentCourseSummary()
        {
            var summary = await _queryService.GetStudentCourseSummaryAsync();
            return Ok(summary);
        }

        // GET: api/query/courses-with-enrollments
        [HttpGet("courses-with-enrollments")]
        public async Task<IActionResult> GetCoursesWithEnrollments()
        {
            var courses = await _queryService.GetCoursesWithEnrollmentsAsync();
            return Ok(courses);
        }

        // GET: api/query/search-students?name=john&email=edu
        [HttpGet("search-students")]
        public async Task<IActionResult> SearchStudents(
            [FromQuery] string name, 
            [FromQuery] string email,
            [FromQuery] DateTime? startDate,
            [FromQuery] DateTime? endDate)
        {
            var students = await _queryService.GetStudentsByCriteriaAsync(name, email, startDate, endDate);
            return Ok(students);
        }

        // GET: api/query/students-paged?pageNumber=1&pageSize=10
        [HttpGet("students-paged")]
        public async Task<IActionResult> GetStudentsPaged(
            [FromQuery] int pageNumber = 1, 
            [FromQuery] int pageSize = 10)
        {
            if (pageNumber < 1 || pageSize < 1)
                return BadRequest(new { Error = "Page number and page size must be greater than 0" });

            var (students, totalCount) = await _queryService.GetStudentsPagedAsync(pageNumber, pageSize);
            
            return Ok(new 
            { 
                Students = students,
                Pagination = new 
                {
                    PageNumber = pageNumber,
                    PageSize = pageSize,
                    TotalCount = totalCount,
                    TotalPages = (int)Math.Ceiling(totalCount / (double)pageSize)
                }
            });
        }

        // GET: api/query/popular-courses?minEnrollments=5
        [HttpGet("popular-courses")]
        public async Task<IActionResult> GetPopularCourses([FromQuery] int minEnrollments = 5)
        {
            var courses = await _queryService.GetPopularCoursesAsync(minEnrollments);
            return Ok(courses);
        }

        // GET: api/query/course-stats
        [HttpGet("course-stats")]
        public async Task<IActionResult> GetCourseEnrollmentStats()
        {
            var stats = await _queryService.GetCourseEnrollmentStatsAsync();
            return Ok(stats);
        }

        // GET: api/query/enrollments-with-details
        [HttpGet("enrollments-with-details")]
        public async Task<IActionResult> GetEnrollmentsWithDetails()
        {
            var enrollments = await _queryService.GetEnrollmentsWithDetailsAsync();
            return Ok(enrollments);
        }
    }
}