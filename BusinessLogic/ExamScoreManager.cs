using StudentExamTracker.Data;
using StudentExamTracker.Models;
using Microsoft.EntityFrameworkCore;
namespace StudentExamTracker.BusinessLogic
{
    public class ExamScoreManager
    {
        public List<ExamScore> GetAll() { using var db = new AppDbContext(); return db.ExamScores.Include(e=>e.Student).Include(e=>e.Course).ToList(); }
        public void Add(ExamScore e) { using var db = new AppDbContext(); db.ExamScores.Add(e); db.SaveChanges(); }
        public void Delete(int id) { using var db = new AppDbContext(); var e = db.ExamScores.Find(id); if (e != null) { db.ExamScores.Remove(e); db.SaveChanges(); } }
        public double GetAverage(int courseId) { using var db = new AppDbContext(); var s = db.ExamScores.Where(e=>e.CourseId==courseId).ToList(); return s.Count==0?0:s.Average(e=>e.Score); }
    }
}
