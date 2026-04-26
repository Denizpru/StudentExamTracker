namespace StudentExamTracker.Forms
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private Button btnStudents,btnCourses,btnScores,btnReports,btnLogout;
        protected override void Dispose(bool disposing){if(disposing&&(components!=null))components.Dispose();base.Dispose(disposing);}
        private void InitializeComponent()
        {
            this.Text="Ana Menu";this.Size=new Size(400,420);this.StartPosition=FormStartPosition.CenterScreen;
            lblTitle=new Label{Text="Ana Menu",Font=new Font("Segoe UI",15,FontStyle.Bold),Location=new Point(120,18),Size=new Size(160,34),TextAlign=ContentAlignment.MiddleCenter};
            btnStudents=Btn("Ogrenciler",100,70); btnCourses=Btn("Dersler",100,124);
            btnScores=Btn("Sinav Notlari",100,178); btnReports=Btn("Raporlar",100,232);
            btnLogout=Btn("Cikis",100,286); btnLogout.BackColor=Color.IndianRed;
            btnStudents.Click+=btnStudents_Click; btnCourses.Click+=btnCourses_Click;
            btnScores.Click+=btnScores_Click; btnReports.Click+=btnReports_Click; btnLogout.Click+=btnLogout_Click;
            this.Controls.AddRange(new Control[]{lblTitle,btnStudents,btnCourses,btnScores,btnReports,btnLogout});
        }
        private Button Btn(string t,int x,int y)=>new Button{Text=t,Location=new Point(x,y),Size=new Size(200,44),BackColor=Color.SteelBlue,ForeColor=Color.White,FlatStyle=FlatStyle.Flat,Font=new Font("Segoe UI",10)};
    }
}
