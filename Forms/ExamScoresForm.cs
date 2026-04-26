using StudentExamTracker.BusinessLogic;
using StudentExamTracker.Models;
namespace StudentExamTracker.Forms
{
    public partial class ExamScoresForm : Form
    {
        private readonly ExamScoreManager _mgr=new();
        private readonly StudentManager _sMgr=new();
        private readonly CourseManager _cMgr=new();
        public ExamScoresForm(){InitializeComponent();LoadCombos();Reload();}
        private void LoadCombos()
        {
            cmbStudent.DataSource=_sMgr.GetAll();cmbStudent.DisplayMember="StudentName";cmbStudent.ValueMember="StudentId";
            cmbCourse.DataSource=_cMgr.GetAll();cmbCourse.DisplayMember="CourseName";cmbCourse.ValueMember="CourseId";
        }
        private void Reload()=>dgv.DataSource=_mgr.GetAll();
        private void btnAdd_Click(object sender,EventArgs e)
        {
            if(cmbStudent.SelectedValue==null||cmbCourse.SelectedValue==null)return;
            if(!double.TryParse(txtScore.Text,out double score))return;
            _mgr.Add(new ExamScore{StudentId=(int)cmbStudent.SelectedValue,CourseId=(int)cmbCourse.SelectedValue,Score=score,ExamDate=DateTime.Now});
            txtScore.Clear();Reload();
        }
        private void btnDelete_Click(object sender,EventArgs e){if(dgv.CurrentRow?.DataBoundItem is ExamScore es){_mgr.Delete(es.ExamScoreId);Reload();}}
    }
}
