namespace StudentExamTracker.Models
{
    public class ExamScore
    {
        public int ExamScoreId { get; set; }
        public int StudentId { get; set; }
        public Student? Student { get; set; }
        public int CourseId { get; set; }
        public Course? Course { get; set; }
        public double Score { get; set; }
        public DateTime ExamDate { get; set; }
    }
}
