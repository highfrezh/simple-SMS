using System.ComponentModel.DataAnnotations;

namespace University.API.Models
{
    public class CreateEnrollmentDto
    {
        [Required]
        public int StudentId { get; set; }
        
        [Required]
        public int CourseId { get; set; }
        
        [StringLength(2)]
        public string? Grade { get; set; }
    }
}