namespace University.API.Models
{
    public class Enrollment
    {
        public int EnrollmentId { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public string Grade { get; set; } // "A", "B", "C", etc.
        
        // Navigation properties
        public virtual Student Student { get; set; }
        public virtual Course Course { get; set; }
        
        public Enrollment()
        {
            EnrollmentDate = DateTime.UtcNow;
        }
    }
}