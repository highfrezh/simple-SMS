using University.API.Data.Repositories;
using University.API.Models;
using University.API.Models.DTOs;

namespace University.API.Services
{
    public class CourseService : ICourseService
    {
        private readonly ICourseRepository _courseRepository;

        public CourseService(ICourseRepository courseRepository)
        {
            _courseRepository = courseRepository;
        }

        public async Task<Course?> GetCourseAsync(int id)
        {
            return await _courseRepository.GetByIdAsync(id);
        }

        public async Task<IEnumerable<Course>> GetAllCoursesAsync()
        {
            return await _courseRepository.GetAllAsync();
        }

        public async Task<Course> CreateCourseAsync(CreateCourseDto courseDto)
        {
            var course = new Course
            {
                Title = courseDto.Title,
                Description = courseDto.Description ?? string.Empty,
                Credits = courseDto.Credits,
                Department = string.IsNullOrWhiteSpace(courseDto.Department)
                    ? "General"
                    : courseDto.Department
            };

            return await _courseRepository.AddAsync(course);
        }

        public async Task<Course> UpdateCourseAsync(int id, UpdateCourseDto courseDto)
        {
            var existingCourse = await _courseRepository.GetByIdAsync(id);
            if (existingCourse == null)
            {
                throw new KeyNotFoundException($"Course with ID {id} not found");
            }

            if (!string.IsNullOrWhiteSpace(courseDto.Title))
            {
                existingCourse.Title = courseDto.Title;
            }

            if (courseDto.Description != null)
            {
                existingCourse.Description = courseDto.Description;
            }

            if (courseDto.Credits.HasValue)
            {
                existingCourse.Credits = courseDto.Credits.Value;
            }

            if (courseDto.Department != null)
            {
                existingCourse.Department = courseDto.Department;
            }

            return await _courseRepository.UpdateAsync(existingCourse);
        }

        public async Task<bool> DeleteCourseAsync(int id)
        {
            return await _courseRepository.DeleteAsync(id);
        }

        public async Task<IEnumerable<Course>> SearchCoursesByTitleAsync(string title)
        {
            return await _courseRepository.GetByTitleAsync(title);
        }
    }
}
