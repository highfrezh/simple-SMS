using University.API.Models;
using University.API.Models.DTOs;

namespace University.API.Services
{
    public interface ICourseService
    {
        Task<Course> GetCourseAsync(int id);
        Task<IEnumerable<Course>> GetAllCoursesAsync();
        Task<Course> CreateCourseAsync(CreateCourseDto courseDto);
        Task<Course> UpdateCourseAsync(int id, UpdateCourseDto courseDto);
        Task<bool> DeleteCourseAsync(int id);
        Task<IEnumerable<Course>> SearchCoursesByTitleAsync(string title);
    }
}