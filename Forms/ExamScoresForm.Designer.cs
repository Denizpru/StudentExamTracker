namespace StudentExamTracker.Forms
{
    partial class ExamScoresForm
    {
        private System.ComponentModel.IContainer components=null;
        private DataGridView dgv;
        private ComboBox cmbStudent,cmbCourse;
        private TextBox txtScore;
        private Button btnAdd,btnDelete;
        private Label lblStudent,lblCourse,lblScore;
        protected override void Dispose(bool disposing){if(disposing&&(components!=null))components.Dispose();base.Dispose(disposing);}
        private void InitializeComponent()
        {
            this.Text="Sinav Notlari";this.Size=new Size(760,500);this.StartPosition=FormStartPosition.CenterScreen;
            lblStudent=new Label{Text="Ogrenci:",Location=new Point(10,14),Size=new Size(65,24)};
            cmbStudent=new ComboBox{Location=new Point(80,11),Size=new Size(160,24),DropDownStyle=ComboBoxStyle.DropDownList};
            lblCourse=new Label{Text="Ders:",Location=new Point(255,14),Size=new Size(40,24)};
            cmbCourse=new ComboBox{Location=new Point(300,11),Size=new Size(150,24),DropDownStyle=ComboBoxStyle.DropDownList};
            lblScore=new Label{Text="Not:",Location=new Point(465,14),Size=new Size(35,24)};
            txtScore=new TextBox{Location=new Point(505,11),Size=new Size(60,24)};
            btnAdd=new Button{Text="Ekle",Location=new Point(580,9),Size=new Size(70,28),BackColor=Color.MediumSeaGreen,ForeColor=Color.White,FlatStyle=FlatStyle.Flat};
            btnDelete=new Button{Text="Sil",Location=new Point(660,9),Size=new Size(70,28),BackColor=Color.IndianRed,ForeColor=Color.White,FlatStyle=FlatStyle.Flat};
            dgv=new DataGridView{Location=new Point(10,50),Size=new Size(720,400),AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill,SelectionMode=DataGridViewSelectionMode.FullRowSelect,ReadOnly=true,AllowUserToAddRows=false};
            btnAdd.Click+=btnAdd_Click;btnDelete.Click+=btnDelete_Click;
            this.Controls.AddRange(new Control[]{lblStudent,cmbStudent,lblCourse,cmbCourse,lblScore,txtScore,btnAdd,btnDelete,dgv});
        }
    }
}
