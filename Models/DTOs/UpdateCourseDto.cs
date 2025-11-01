using System.ComponentModel.DataAnnotations;

namespace University.API.Models.DTOs
{
    public class UpdateCourseDto
    {
        [StringLength(100)]
        public string? Title { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [Range(1, 5)]
        public int? Credits { get; set; }

        [StringLength(50)]
        public string? Department { get; set; }
    }
}