using Microsoft.EntityFrameworkCore;
using StudentAPI.Models;

namespace StudentAPI.Data
{
    public class StudentDbContext : DbContext
    {
        public StudentDbContext(DbContextOptions<StudentDbContext> options) : base(options)
        {
        }

        public DbSet<Student> Students { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configure Student table
            modelBuilder.Entity<Student>()
                .HasKey(s => s.Id);

            modelBuilder.Entity<Student>()
                .Property(s => s.Name)
                .IsRequired()
                .HasMaxLength(50);

            modelBuilder.Entity<Student>()
                .Property(s => s.DOB)
                .IsRequired();

            modelBuilder.Entity<Student>()
                .Property(s => s.TotalMarks)
                .IsRequired();

            modelBuilder.Entity<Student>()
                .Property(s => s.CGPA)
                .IsRequired();

            modelBuilder.Entity<Student>()
                .Property(s => s.Mobile)
                .IsRequired()
                .HasMaxLength(10);

            modelBuilder.Entity<Student>()
                .Property(s => s.Address)
                .HasMaxLength(250);

            modelBuilder.Entity<Student>()
                .Property(s => s.Email)
                .IsRequired()
                .HasMaxLength(50);

            modelBuilder.Entity<Student>()
                .Property(s => s.Course)
                .IsRequired()
                .HasMaxLength(10);

            modelBuilder.Entity<Student>()
                .Property(s => s.GraduationYear)
                .IsRequired()
                .HasMaxLength(4);
        }
    }
}
