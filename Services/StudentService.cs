using University.API.Data.Repositories;
using University.API.Models;
using University.API.Models.DTOs;

namespace University.API.Services
{
    public class StudentService : IStudentService
    {
        private readonly IStudentRepository _studentRepository;

        public StudentService(IStudentRepository studentRepository)
        {
            _studentRepository = studentRepository;
        }

        public async Task<Student> GetStudentAsync(int id)
        {
            return await _studentRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Student>> GetAllStudentsAsync()
        {
            return await _studentRepository.GetAllAsync();
        }

        public async Task<Student> CreateStudentAsync(CreateStudentDto studentDto)
        {
            // Business logic validation
            if (studentDto.DateOfBirth > DateTime.UtcNow.AddYears(-16))
            {
                throw new ArgumentException("Student must be at least 16 years old");
            }

            var student = new Student
            {
                FirstName = studentDto.FirstName,
                LastName = studentDto.LastName,
                Email = studentDto.Email,
                DateOfBirth = studentDto.DateOfBirth,
                EnrollmentDate = DateTime.UtcNow
            };

            return await _studentRepository.AddAsync(student);
        }

        public async Task<Student> UpdateStudentAsync(int id, UpdateStudentDto studentDto)
        {
            var existingStudent = await _studentRepository.GetByIdAsync(id);
            if (existingStudent == null)
                throw new KeyNotFoundException($"Student with ID {id} not found");

            // Update only provided fields
            if (!string.IsNullOrEmpty(studentDto.FirstName))
                existingStudent.FirstName = studentDto.FirstName;

            if (!string.IsNullOrEmpty(studentDto.LastName))
                existingStudent.LastName = studentDto.LastName;

            if (!string.IsNullOrEmpty(studentDto.Email))
                existingStudent.Email = studentDto.Email;

            return await _studentRepository.UpdateAsync(existingStudent);
        }

        public async Task<bool> DeleteStudentAsync(int id)
        {
            return await _studentRepository.DeleteAsync(id);
        }

        public async Task<IEnumerable<Student>> SearchStudentsByEmailAsync(string email)
        {
            return await _studentRepository.GetByEmailAsync(email);
        }
    }
}