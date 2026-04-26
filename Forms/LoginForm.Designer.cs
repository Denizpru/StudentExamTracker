namespace StudentExamTracker.Forms
{
    partial class LoginForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle, lblUser, lblPass;
        private TextBox txtUsername, txtPassword;
        private Button btnLogin;
        protected override void Dispose(bool disposing) { if (disposing&&(components!=null)) components.Dispose(); base.Dispose(disposing); }
        private void InitializeComponent()
        {
            this.Text="Giris"; this.Size=new Size(380,280); this.StartPosition=FormStartPosition.CenterScreen;
            this.FormBorderStyle=FormBorderStyle.FixedDialog; this.MaximizeBox=false;
            lblTitle=new Label{Text="Ogrenci Sinav Takip",Font=new Font("Segoe UI",14,FontStyle.Bold),Location=new Point(70,20),Size=new Size(250,32),TextAlign=ContentAlignment.MiddleCenter};
            lblUser=new Label{Text="Kullanici Adi:",Location=new Point(40,75),Size=new Size(110,24)};
            txtUsername=new TextBox{Location=new Point(160,72),Size=new Size(160,24),Text="admin"};
            lblPass=new Label{Text="Sifre:",Location=new Point(40,115),Size=new Size(110,24)};
            txtPassword=new TextBox{Location=new Point(160,112),Size=new Size(160,24),PasswordChar='*',Text="1234"};
            btnLogin=new Button{Text="Giris Yap",Location=new Point(120,160),Size=new Size(130,38),BackColor=Color.SteelBlue,ForeColor=Color.White,FlatStyle=FlatStyle.Flat,Font=new Font("Segoe UI",10)};
            btnLogin.Click+=btnLogin_Click;
            this.Controls.AddRange(new Control[]{lblTitle,lblUser,txtUsername,lblPass,txtPassword,btnLogin});
        }
    }
}
