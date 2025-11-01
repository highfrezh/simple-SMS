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

        public Course()
        {
            CreatedDate = DateTime.UtcNow;
        }
    }

}