using Microsoft.EntityFrameworkCore;
using University.API.Models;

namespace University.API.Data
{
    public class UniversityDbContext : DbContext
    {
        public UniversityDbContext(DbContextOptions<UniversityDbContext> options)
            : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<Enrollment> Enrollments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            ConfigureStudentEntity(modelBuilder);
            ConfigureCourseEntity(modelBuilder);
            ConfigureEnrollmentEntity(modelBuilder);
            
        }

        private void ConfigureStudentEntity(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Student>(entity =>
            {
                entity.HasKey(s => s.Id);
                entity.ToTable("Students");
                
                entity.Property(s => s.FirstName)
                    .IsRequired()
                    .HasMaxLength(50);
                    
                entity.Property(s => s.LastName)
                    .IsRequired()
                    .HasMaxLength(50);
                    
                entity.Property(s => s.Email)
                    .IsRequired()
                    .HasMaxLength(100);
                    
                entity.Property(s => s.EnrollmentDate)
                    .IsRequired()
                    .HasColumnType("datetime2");
                    
                entity.Property(s => s.DateOfBirth)
                    .IsRequired()
                    .HasColumnType("date");
                    
                // Computed column (if supported by database)
                entity.Property(s => s.FullName)
                    .HasComputedColumnSql("FirstName + ' ' + LastName", stored: false);
                    
                // Indexes
                entity.HasIndex(s => s.Email).IsUnique();
                entity.HasIndex(s => new { s.LastName, s.FirstName })
                    .HasDatabaseName("IX_Students_Name");
            });
        }

        private void ConfigureCourseEntity(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Course>(entity =>
            {
                entity.HasKey(c => c.CourseId);
                entity.ToTable("Courses");
                
                entity.Property(c => c.Title)
                    .IsRequired()
                    .HasMaxLength(100);
                    
                entity.Property(c => c.Description)
                    .HasMaxLength(500);
                    
                entity.Property(c => c.Credits)
                    .IsRequired();
                    
                entity.Property(c => c.Department)
                    .IsRequired()
                    .HasMaxLength(50)
                    .HasDefaultValue("General");
                    
                entity.Property(c => c.CreatedDate)
                    .HasDefaultValueSql("GETUTCDATE()");
                    
                entity.HasIndex(c => c.Title).IsUnique();
            });
        }

        private void ConfigureEnrollmentEntity(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Enrollment>(entity =>
            {
                entity.HasKey(e => e.EnrollmentId);
                entity.ToTable("Enrollments");
                
                // Configure relationships
                entity.HasOne(e => e.Student)
                    .WithMany(s => s.Enrollments)
                    .HasForeignKey(e => e.StudentId)
                    .OnDelete(DeleteBehavior.Cascade); // If student deleted, delete enrollments

                entity.HasOne(e => e.Course)
                    .WithMany(c => c.Enrollments)
                    .HasForeignKey(e => e.CourseId)
                    .OnDelete(DeleteBehavior.Cascade); // If course deleted, delete enrollments

                // Property configurations
                entity.Property(e => e.EnrollmentDate)
                    .HasDefaultValueSql("GETUTCDATE()");
                    
                entity.Property(e => e.Grade)
                    .HasMaxLength(2);

                // Unique constraint - a student can't be enrolled in same course twice
                entity.HasIndex(e => new { e.StudentId, e.CourseId })
                    .IsUnique()
                    .HasDatabaseName("IX_Enrollments_Student_Course_Unique");
            });
        }
    }
}