using University.API.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace University.API.Data.Repositories
{
    public interface ICourseRepository
    {
        Task<Course> GetByIdAsync(int id);
        Task<IEnumerable<Course>> GetAllAsync();
        Task<Course> AddAsync(Course course);
        Task<Course> UpdateAsync(Course course);
        Task<bool> DeleteAsync(int id);
        Task<bool> ExistsAsync(int id);
        Task<IEnumerable<Course>> GetByTitleAsync(string title);
    }
}