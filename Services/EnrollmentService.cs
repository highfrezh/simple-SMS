using University.API.Data.Repositories;
using University.API.Models;

namespace University.API.Services
{
    public class EnrollmentService : IEnrollmentService
    {
        private readonly IEnrollmentRepository _enrollmentRepository;
        private readonly IStudentRepository _studentRepository;
        private readonly ICourseRepository _courseRepository;

        public EnrollmentService(
            IEnrollmentRepository enrollmentRepository,
            IStudentRepository studentRepository, 
            ICourseRepository courseRepository)
        {
            _enrollmentRepository = enrollmentRepository;
            _studentRepository = studentRepository;
            _courseRepository = courseRepository;
        }

        public async Task<EnrollmentDto> GetEnrollmentAsync(int id)
        {
            var enrollment = await _enrollmentRepository.GetByIdAsync(id);
            return enrollment == null ? null : MapToDto(enrollment);
        }

        public async Task<IEnumerable<EnrollmentDto>> GetAllEnrollmentsAsync()
        {
            var enrollments = await _enrollmentRepository.GetAllAsync();
            return enrollments.Select(MapToDto);
        }

        public async Task<EnrollmentDto> CreateEnrollmentAsync(CreateEnrollmentDto enrollmentDto)
        {
            // Validate student exists
            var student = await _studentRepository.GetByIdAsync(enrollmentDto.StudentId);
            if (student == null)
                throw new ArgumentException($"Student with ID {enrollmentDto.StudentId} not found");

            // Validate course exists
            var course = await _courseRepository.GetByIdAsync(enrollmentDto.CourseId);
            if (course == null)
                throw new ArgumentException($"Course with ID {enrollmentDto.CourseId} not found");

            // Check if student is already enrolled
            var alreadyEnrolled = await _enrollmentRepository.StudentIsEnrolledAsync(
                enrollmentDto.StudentId, enrollmentDto.CourseId);
            
            if (alreadyEnrolled)
                throw new ArgumentException("Student is already enrolled in this course");

            var enrollment = new Enrollment
            {
                StudentId = enrollmentDto.StudentId,
                CourseId = enrollmentDto.CourseId,
                Grade = enrollmentDto.Grade,
                EnrollmentDate = DateTime.UtcNow
            };

            var createdEnrollment = await _enrollmentRepository.AddAsync(enrollment);
            return MapToDto(createdEnrollment);
        }

        public async Task<EnrollmentDto> UpdateEnrollmentAsync(int id, UpdateEnrollmentDto enrollmentDto)
        {
            var existingEnrollment = await _enrollmentRepository.GetByIdAsync(id);
            if (existingEnrollment == null)
                throw new KeyNotFoundException($"Enrollment with ID {id} not found");

            // Only update grade (other properties shouldn't change)
            if (!string.IsNullOrEmpty(enrollmentDto.Grade))
                existingEnrollment.Grade = enrollmentDto.Grade;

            var updatedEnrollment = await _enrollmentRepository.UpdateAsync(existingEnrollment);
            return MapToDto(updatedEnrollment);
        }

        public async Task<bool> DeleteEnrollmentAsync(int id)
        {
            return await _enrollmentRepository.DeleteAsync(id);
        }

        public async Task<IEnumerable<EnrollmentDto>> GetEnrollmentsByStudentAsync(int studentId)
        {
            var enrollments = await _enrollmentRepository.GetByStudentIdAsync(studentId);
            return enrollments.Select(MapToDto);
        }

        public async Task<IEnumerable<EnrollmentDto>> GetEnrollmentsByCourseAsync(int courseId)
        {
            var enrollments = await _enrollmentRepository.GetByCourseIdAsync(courseId);
            return enrollments.Select(MapToDto);
        }

        // Helper method to convert Enrollment to EnrollmentDto
        private EnrollmentDto MapToDto(Enrollment enrollment)
        {
            return new EnrollmentDto
            {
                EnrollmentId = enrollment.EnrollmentId,
                StudentId = enrollment.StudentId,
                CourseId = enrollment.CourseId,
                EnrollmentDate = enrollment.EnrollmentDate,
                Grade = enrollment.Grade,
                StudentName = $"{enrollment.Student.FirstName} {enrollment.Student.LastName}",
                CourseTitle = enrollment.Course.Title,
                CourseCredits = enrollment.Course.Credits
            };
        }
    }
}