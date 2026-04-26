namespace StudentExamTracker.Forms
{
    public partial class MainForm : Form
    {
        public MainForm() { InitializeComponent(); }
        private void btnStudents_Click(object sender, EventArgs e) => new StudentsForm().ShowDialog();
        private void btnCourses_Click(object sender, EventArgs e)  => new CoursesForm().ShowDialog();
        private void btnScores_Click(object sender, EventArgs e)   => new ExamScoresForm().ShowDialog();
        private void btnReports_Click(object sender, EventArgs e)  => new ReportsForm().ShowDialog();
        private void btnLogout_Click(object sender, EventArgs e)   { this.Hide(); new LoginForm().Show(); }
    }
}
