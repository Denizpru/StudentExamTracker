using StudentExamTracker.Data;
using StudentExamTracker.Models;
namespace StudentExamTracker.BusinessLogic
{
    public class StudentManager
    {
        public List<Student> GetAll() { using var db = new AppDbContext(); return db.Students.ToList(); }
        public void Add(Student s) { using var db = new AppDbContext(); db.Students.Add(s); db.SaveChanges(); }
        public void Update(Student s) { using var db = new AppDbContext(); db.Students.Update(s); db.SaveChanges(); }
        public void Delete(int id) { using var db = new AppDbContext(); var s = db.Students.Find(id); if (s != null) { db.Students.Remove(s); db.SaveChanges(); } }
    }
}
