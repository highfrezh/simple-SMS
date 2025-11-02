using University.API.Models;

namespace University.API.Services
{
    public interface IQueryService
    {
        // Student queries
        Task<IEnumerable<Student>> GetStudentsWithEnrollmentsAsync();
        Task<Student> GetStudentWithDetailsAsync(int id);
        Task<IEnumerable<object>> GetStudentCourseSummaryAsync();
        
        // Course queries  
        Task<IEnumerable<Course>> GetCoursesWithEnrollmentsAsync();
        Task<IEnumerable<Course>> GetPopularCoursesAsync(int minEnrollments);
        
        // Enrollment queries
        Task<IEnumerable<Enrollment>> GetEnrollmentsWithDetailsAsync();
        Task<IEnumerable<object>> GetCourseEnrollmentStatsAsync();
        
        // Advanced filtering
        Task<IEnumerable<Student>> GetStudentsByCriteriaAsync(string name, string email, DateTime? startDate, DateTime? endDate);
        
        // Pagination
        Task<(IEnumerable<Student> Students, int TotalCount)> GetStudentsPagedAsync(int pageNumber, int pageSize);
    }
}