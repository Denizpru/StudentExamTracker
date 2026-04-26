namespace StudentExamTracker.Models
{
    public class Student
    {
        public int StudentId { get; set; }
        public string StudentName { get; set; } = "";
        public string StudentNumber { get; set; } = "";
        public List<ExamScore> ExamScores { get; set; } = new();
    }
}
