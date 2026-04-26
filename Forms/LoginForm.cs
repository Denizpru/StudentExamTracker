using StudentExamTracker.Data;
namespace StudentExamTracker.Forms
{
    public partial class LoginForm : Form
    {
        public LoginForm() { InitializeComponent(); }
        private void btnLogin_Click(object sender, EventArgs e)
        {
            using (var db = new AppDbContext()) db.Database.EnsureCreated();
            if (txtUsername.Text.Trim()=="admin" && txtPassword.Text.Trim()=="1234")
            { new MainForm().Show(); this.Hide(); }
            else MessageBox.Show("Kullanici adi veya sifre yanlis!", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }
}
