namespace University.API.Models
{
    public class Course
    {
        public int CourseId { get; set; }
        public string Title { get; set; }
        public int Credits { get; set; }
        public string Description { get; set; }
        public string Department { get; set; }
        public DateTime CreatedDate { get; set; }

        // Navigation property - one course can have many enrollments
        public virtual ICollection<Enrollment> Enrollments { get; set; }

        public Course()
        {
            Enrollments = new HashSet<Enrollment>(); // Initialize the collection
            CreatedDate = DateTime.UtcNow;
        }
    }

}