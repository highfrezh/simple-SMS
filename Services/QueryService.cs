using Microsoft.EntityFrameworkCore;
using University.API.Data;
using University.API.Models;

namespace University.API.Services
{
    public class QueryService : IQueryService
    {
        private readonly UniversityDbContext _context;

        public QueryService(UniversityDbContext context)
        {
            _context = context;
        }

        // 5.3.1 - Eager Loading with Multiple Levels
        public async Task<IEnumerable<Student>> GetStudentsWithEnrollmentsAsync()
        {
            return await _context.Students
                .Include(s => s.Enrollments)                    // First level
                    .ThenInclude(e => e.Course)                 // Second level
                .OrderBy(s => s.LastName)
                .ThenBy(s => s.FirstName)
                .ToListAsync();
        }

        // 5.3.2 - Get Single Entity with Full Details
        public async Task<Student> GetStudentWithDetailsAsync(int id)
        {
            return await _context.Students
                .Include(s => s.Enrollments)
                    .ThenInclude(e => e.Course)
                .FirstOrDefaultAsync(s => s.Id == id);
        }

        // 5.3.3 - Projection (Select Specific Fields)
        public async Task<IEnumerable<object>> GetStudentCourseSummaryAsync()
        {
            var studentData = await _context.Students
                .Select(s => new
                {
                    s.Id,
                    s.FirstName,
                    s.LastName,
                    s.Email,
                    Enrollments = s.Enrollments
                        .Select(e => new { e.Course.Credits, e.Grade })
                        .ToList()
                })
                .ToListAsync();

            var summaries = studentData
                .Select(s =>
                {
                    var gradePoints = s.Enrollments
                        .Select(e => ConvertGradeToPoints(e.Grade))
                        .Where(g => g.HasValue)
                        .Select(g => g.Value)
                        .ToList();

                    var averageGrade = gradePoints.Count > 0
                        ? gradePoints.Average()
                        : (double?)null;

                    return new
                    {
                        StudentId = s.Id,
                        FullName = $"{s.FirstName} {s.LastName}",
                        s.Email,
                        EnrollmentCount = s.Enrollments.Count,
                        TotalCredits = s.Enrollments.Sum(e => e.Credits),
                        AverageGrade = averageGrade
                    };
                })
                .OrderByDescending(s => s.TotalCredits)
                .ToList();

            return summaries.Cast<object>();
        }

        // 5.3.4 - Courses with Enrollment Count
        public async Task<IEnumerable<Course>> GetCoursesWithEnrollmentsAsync()
        {
            return await _context.Courses
                .Include(c => c.Enrollments)
                .ToListAsync();
        }

        // 5.3.5 - Filtering with Multiple Criteria
        public async Task<IEnumerable<Student>> GetStudentsByCriteriaAsync(
            string name, string email, DateTime? startDate, DateTime? endDate)
        {
            var query = _context.Students.AsQueryable();

            // Build query dynamically based on provided criteria
            if (!string.IsNullOrEmpty(name))
            {
                query = query.Where(s => 
                    s.FirstName.Contains(name) || 
                    s.LastName.Contains(name));
            }

            if (!string.IsNullOrEmpty(email))
            {
                query = query.Where(s => s.Email.Contains(email));
            }

            if (startDate.HasValue)
            {
                query = query.Where(s => s.EnrollmentDate >= startDate.Value);
            }

            if (endDate.HasValue)
            {
                query = query.Where(s => s.EnrollmentDate <= endDate.Value);
            }

            return await query
                .Include(s => s.Enrollments)
                .OrderBy(s => s.LastName)
                .ToListAsync();
        }

        // 5.3.6 - Pagination
        public async Task<(IEnumerable<Student> Students, int TotalCount)> GetStudentsPagedAsync(
            int pageNumber, int pageSize)
        {
            var totalCount = await _context.Students.CountAsync();
            
            var students = await _context.Students
                .OrderBy(s => s.LastName)
                .ThenBy(s => s.FirstName)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .Include(s => s.Enrollments)
                .ToListAsync();

            return (students, totalCount);
        }

        // 5.3.7 - Popular Courses (with minimum enrollments)
        public async Task<IEnumerable<Course>> GetPopularCoursesAsync(int minEnrollments)
        {
            return await _context.Courses
                .Where(c => c.Enrollments.Count >= minEnrollments)
                .OrderByDescending(c => c.Enrollments.Count)
                .Include(c => c.Enrollments)
                .ToListAsync();
        }

        // 5.3.8 - Enrollment Statistics
        public async Task<IEnumerable<object>> GetCourseEnrollmentStatsAsync()
        {
            var courseData = await _context.Courses
                .Select(c => new
                {
                    c.CourseId,
                    c.Title,
                    c.Department,
                    Enrollments = c.Enrollments
                        .Select(e => new { e.Grade, e.EnrollmentDate })
                        .ToList()
                })
                .ToListAsync();

            var stats = courseData
                .Select(c =>
                {
                    var gradePoints = c.Enrollments
                        .Select(e => ConvertGradeToPoints(e.Grade))
                        .Where(g => g.HasValue)
                        .Select(g => g.Value)
                        .ToList();

                    var averageGrade = gradePoints.Count > 0
                        ? gradePoints.Average()
                        : (double?)null;

                    return new
                    {
                        c.CourseId,
                        c.Title,
                        c.Department,
                        TotalEnrollments = c.Enrollments.Count,
                        AverageGrade = averageGrade,
                        EnrollmentDates = c.Enrollments
                            .Select(e => e.EnrollmentDate)
                            .OrderBy(d => d)
                            .ToList()
                    };
                })
                .OrderByDescending(c => c.TotalEnrollments)
                .ToList();

            return stats.Cast<object>();
        }

        // 5.3.9 - All Enrollments with Full Details
        public async Task<IEnumerable<Enrollment>> GetEnrollmentsWithDetailsAsync()
        {
            return await _context.Enrollments
                .Include(e => e.Student)
                .Include(e => e.Course)
                .OrderByDescending(e => e.EnrollmentDate)
                .ToListAsync();
        }

        // Helper method to convert letter grades to points
        private double? ConvertGradeToPoints(string? grade)
        {
            return grade?.ToUpper() switch
            {
                "A" => 4.0,
                "A-" => 3.7,
                "B+" => 3.3,
                "B" => 3.0,
                "B-" => 2.7,
                "C+" => 2.3,
                "C" => 2.0,
                "D" => 1.0,
                "F" => 0.0,
                _ => null
            };
        }
    }
}