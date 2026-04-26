namespace StudentExamTracker.Forms
{
    partial class StudentsForm
    {
        private System.ComponentModel.IContainer components=null;
        private DataGridView dgv;
        private TextBox txtName,txtNumber;
        private Button btnAdd,btnDelete;
        private Label lblName,lblNumber;
        protected override void Dispose(bool disposing){if(disposing&&(components!=null))components.Dispose();base.Dispose(disposing);}
        private void InitializeComponent()
        {
            this.Text="Ogrenci Yonetimi";this.Size=new Size(700,500);this.StartPosition=FormStartPosition.CenterScreen;
            lblName=new Label{Text="Ad Soyad:",Location=new Point(10,15),Size=new Size(80,24)};
            txtName=new TextBox{Location=new Point(95,12),Size=new Size(160,24)};
            lblNumber=new Label{Text="Numara:",Location=new Point(270,15),Size=new Size(65,24)};
            txtNumber=new TextBox{Location=new Point(340,12),Size=new Size(120,24)};
            btnAdd=new Button{Text="Ekle",Location=new Point(475,10),Size=new Size(80,28),BackColor=Color.MediumSeaGreen,ForeColor=Color.White,FlatStyle=FlatStyle.Flat};
            btnDelete=new Button{Text="Sil",Location=new Point(565,10),Size=new Size(80,28),BackColor=Color.IndianRed,ForeColor=Color.White,FlatStyle=FlatStyle.Flat};
            dgv=new DataGridView{Location=new Point(10,50),Size=new Size(660,400),AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill,SelectionMode=DataGridViewSelectionMode.FullRowSelect,ReadOnly=true,AllowUserToAddRows=false};
            btnAdd.Click+=btnAdd_Click;btnDelete.Click+=btnDelete_Click;
            this.Controls.AddRange(new Control[]{lblName,txtName,lblNumber,txtNumber,btnAdd,btnDelete,dgv});
        }
    }
}
