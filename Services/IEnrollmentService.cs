using University.API.Models;

namespace University.API.Services
{
    public interface IEnrollmentService
    {
        Task<EnrollmentDto> GetEnrollmentAsync(int id);
        Task<IEnumerable<EnrollmentDto>> GetAllEnrollmentsAsync();
        Task<EnrollmentDto> CreateEnrollmentAsync(CreateEnrollmentDto enrollmentDto);
        Task<EnrollmentDto> UpdateEnrollmentAsync(int id, UpdateEnrollmentDto enrollmentDto);
        Task<bool> DeleteEnrollmentAsync(int id);
        Task<IEnumerable<EnrollmentDto>> GetEnrollmentsByStudentAsync(int studentId);
        Task<IEnumerable<EnrollmentDto>> GetEnrollmentsByCourseAsync(int courseId);
    }
}