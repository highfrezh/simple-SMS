using System.ComponentModel.DataAnnotations;

namespace University.API.Models.DTOs
{
    public class CreateCourseDto
    {
        [Required]
        [StringLength(100)]
        public string Title { get; set; }

        [StringLength(500)]
        public string? Description { get; set; }

        [Required]
        [Range(1, 5)]
        public int Credits { get; set; }

        [StringLength(50)]
        public string? Department { get; set; }
    }
}