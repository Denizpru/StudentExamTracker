using StudentExamTracker.BusinessLogic;
using StudentExamTracker.Models;
namespace StudentExamTracker.Forms
{
    public partial class StudentsForm : Form
    {
        private readonly StudentManager _mgr=new();
        public StudentsForm(){InitializeComponent();Reload();}
        private void Reload()=>dgv.DataSource=_mgr.GetAll();
        private void btnAdd_Click(object sender,EventArgs e){if(string.IsNullOrWhiteSpace(txtName.Text))return;_mgr.Add(new Student{StudentName=txtName.Text,StudentNumber=txtNumber.Text});txtName.Clear();txtNumber.Clear();Reload();}
        private void btnDelete_Click(object sender,EventArgs e){if(dgv.CurrentRow?.DataBoundItem is Student s){_mgr.Delete(s.StudentId);Reload();}}
    }
}
