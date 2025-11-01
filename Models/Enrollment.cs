using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace University.API.Models
{
    public class Enrollment
    {
        public int EnrollmentId { get; set; }
        
        // Foreign Keys
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        
        // Enrollment-specific data
        public DateTime EnrollmentDate { get; set; }
        
        [StringLength(2)]
        public string? Grade { get; set; } // Nullable - student might not have grade yet
        
        // Navigation Properties - these create the relationships
        public virtual Student Student { get; set; }
        public virtual Course Course { get; set; }
        
        public Enrollment()
        {
            EnrollmentDate = DateTime.UtcNow;
        }
    }
}