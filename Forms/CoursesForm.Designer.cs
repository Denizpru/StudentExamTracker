namespace StudentExamTracker.Forms
{
    partial class CoursesForm
    {
        private System.ComponentModel.IContainer components=null;
        private DataGridView dgv;
        private TextBox txtName;
        private Button btnAdd,btnDelete;
        private Label lblName;
        protected override void Dispose(bool disposing){if(disposing&&(components!=null))components.Dispose();base.Dispose(disposing);}
        private void InitializeComponent()
        {
            this.Text="Ders Yonetimi";this.Size=new Size(600,460);this.StartPosition=FormStartPosition.CenterScreen;
            lblName=new Label{Text="Ders Adi:",Location=new Point(10,15),Size=new Size(80,24)};
            txtName=new TextBox{Location=new Point(95,12),Size=new Size(220,24)};
            btnAdd=new Button{Text="Ekle",Location=new Point(330,10),Size=new Size(80,28),BackColor=Color.MediumSeaGreen,ForeColor=Color.White,FlatStyle=FlatStyle.Flat};
            btnDelete=new Button{Text="Sil",Location=new Point(420,10),Size=new Size(80,28),BackColor=Color.IndianRed,ForeColor=Color.White,FlatStyle=FlatStyle.Flat};
            dgv=new DataGridView{Location=new Point(10,50),Size=new Size(560,360),AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill,SelectionMode=DataGridViewSelectionMode.FullRowSelect,ReadOnly=true,AllowUserToAddRows=false};
            btnAdd.Click+=btnAdd_Click;btnDelete.Click+=btnDelete_Click;
            this.Controls.AddRange(new Control[]{lblName,txtName,btnAdd,btnDelete,dgv});
        }
    }
}
