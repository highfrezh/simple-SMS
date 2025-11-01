namespace University.API.Models
{
    public class EnrollmentDto
    {
        public int EnrollmentId { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public string? Grade { get; set; }
        
        // Include related data
        public string StudentName { get; set; }
        public string CourseTitle { get; set; }
        public int CourseCredits { get; set; }
    }
}