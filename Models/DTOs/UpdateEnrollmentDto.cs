using System.ComponentModel.DataAnnotations;

namespace University.API.Models
{
    public class UpdateEnrollmentDto
    {
        [StringLength(2)]
        public string? Grade { get; set; }
    }
}