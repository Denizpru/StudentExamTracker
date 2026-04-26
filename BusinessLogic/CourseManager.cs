using StudentExamTracker.Data;
using StudentExamTracker.Models;
namespace StudentExamTracker.BusinessLogic
{
    public class CourseManager
    {
        public List<Course> GetAll() { using var db = new AppDbContext(); return db.Courses.ToList(); }
        public void Add(Course c) { using var db = new AppDbContext(); db.Courses.Add(c); db.SaveChanges(); }
        public void Update(Course c) { using var db = new AppDbContext(); db.Courses.Update(c); db.SaveChanges(); }
        public void Delete(int id) { using var db = new AppDbContext(); var c = db.Courses.Find(id); if (c != null) { db.Courses.Remove(c); db.SaveChanges(); } }
    }
}
