using Microsoft.EntityFrameworkCore;
using StudentExamTracker.Models;
namespace StudentExamTracker.Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Student> Students { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<ExamScore> ExamScores { get; set; }
        protected override void OnConfiguring(DbContextOptionsBuilder options)
        {
            string dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "studentexam.db");
            options.UseSqlite($"Data Source={dbPath}");
        }
    }
}
