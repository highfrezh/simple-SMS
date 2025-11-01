using University.API.Models;
using University.API.Models.DTOs;

namespace University.API.Services
{
    public interface IStudentService
    {
        Task<Student> GetStudentAsync(int id);
        Task<IEnumerable<Student>> GetAllStudentsAsync();
        Task<Student> CreateStudentAsync(CreateStudentDto studentDto);
        Task<Student> UpdateStudentAsync(int id, UpdateStudentDto studentDto);
        Task<bool> DeleteStudentAsync(int id);
        Task<IEnumerable<Student>> SearchStudentsByEmailAsync(string email);
    }
}