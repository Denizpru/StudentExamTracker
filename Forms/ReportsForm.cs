using StudentExamTracker.BusinessLogic;
namespace StudentExamTracker.Forms
{
    public partial class ReportsForm : Form
    {
        private readonly ExamScoreManager _mgr=new();
        private readonly CourseManager _cMgr=new();
        public ReportsForm(){InitializeComponent();Reload();}
        private void Reload()
        {
            dgv.Rows.Clear();
            foreach(var c in _cMgr.GetAll()) dgv.Rows.Add(c.CourseName,_mgr.GetAverage(c.CourseId).ToString("F2"));
            var all=_mgr.GetAll();
            lblTotal.Text=$"Toplam Kayit: {all.Count}";
            lblAverage.Text=all.Count>0?$"Genel Ortalama: {all.Average(e=>e.Score):F2}":"Genel Ortalama: -";
        }
    }
}
