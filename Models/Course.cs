namespace StudentExamTracker.Models
{
    public class Course
    {
        public int CourseId { get; set; }
        public string CourseName { get; set; } = "";
        public List<ExamScore> ExamScores { get; set; } = new();
    }
}
