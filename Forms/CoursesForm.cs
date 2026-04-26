using StudentExamTracker.BusinessLogic;
using StudentExamTracker.Models;
namespace StudentExamTracker.Forms
{
    public partial class CoursesForm : Form
    {
        private readonly CourseManager _mgr=new();
        public CoursesForm(){InitializeComponent();Reload();}
        private void Reload()=>dgv.DataSource=_mgr.GetAll();
        private void btnAdd_Click(object sender,EventArgs e){if(string.IsNullOrWhiteSpace(txtName.Text))return;_mgr.Add(new Course{CourseName=txtName.Text});txtName.Clear();Reload();}
        private void btnDelete_Click(object sender,EventArgs e){if(dgv.CurrentRow?.DataBoundItem is Course c){_mgr.Delete(c.CourseId);Reload();}}
    }
}
