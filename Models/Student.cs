namespace University.API.Models
{
    public class Student
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public DateTime EnrollmentDate { get; set; }
        public DateTime DateOfBirth { get; set; }
        public string FullName { get; private set; } = string.Empty;

        // Navigation property - one student can have many enrollments
        public virtual ICollection<Enrollment> Enrollments { get; set; }
        
        // Constructor
        public Student()
        {
            EnrollmentDate = DateTime.UtcNow;
            Enrollments = new HashSet<Enrollment>(); // Initialize the collection
        }
    }
}