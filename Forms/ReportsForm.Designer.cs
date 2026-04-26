namespace StudentExamTracker.Forms
{
    partial class ReportsForm
    {
        private System.ComponentModel.IContainer components=null;
        private DataGridView dgv;
        private Label lblTitle,lblTotal,lblAverage;
        protected override void Dispose(bool disposing){if(disposing&&(components!=null))components.Dispose();base.Dispose(disposing);}
        private void InitializeComponent()
        {
            this.Text="Raporlar";this.Size=new Size(500,460);this.StartPosition=FormStartPosition.CenterScreen;
            lblTitle=new Label{Text="Ders Bazli Ortalamalar",Font=new Font("Segoe UI",12,FontStyle.Bold),Location=new Point(120,10),Size=new Size(260,30)};
            dgv=new DataGridView{Location=new Point(10,50),Size=new Size(460,300),ReadOnly=true,AllowUserToAddRows=false,AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill};
            dgv.Columns.Add("Ders","Ders Adi");dgv.Columns.Add("Ortalama","Ortalama Not");
            lblTotal=new Label{Location=new Point(10,365),Size=new Size(460,24),Font=new Font("Segoe UI",10)};
            lblAverage=new Label{Location=new Point(10,395),Size=new Size(460,24),Font=new Font("Segoe UI",10,FontStyle.Bold)};
            this.Controls.AddRange(new Control[]{lblTitle,dgv,lblTotal,lblAverage});
        }
    }
}
