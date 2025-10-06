using System.Drawing;
using System.Windows.Forms;

namespace DangMinhNhat_1150080029_BTTUAN6_Thuchanh1
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private Label lblTitle;
        private PictureBox picLogo;
       
        private ListView lvOrder;
        private ComboBox cbBan;
        private Button btnOrder;
        private Button btnXoa;
        private Label lblDanhSachMonAn;
        private Label lblChonBan;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.lblTitle = new System.Windows.Forms.Label();
            this.picLogo = new System.Windows.Forms.PictureBox();
            this.lvOrder = new System.Windows.Forms.ListView();
            this.cbBan = new System.Windows.Forms.ComboBox();
            this.btnOrder = new System.Windows.Forms.Button();
            this.btnXoa = new System.Windows.Forms.Button();
            this.lblDanhSachMonAn = new System.Windows.Forms.Label();
            this.lblChonBan = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).BeginInit();
            this.SuspendLayout();
 
            this.lblTitle.BackColor = System.Drawing.Color.Green;
            this.lblTitle.Font = new System.Drawing.Font("Arial", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(100, 10);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(480, 80);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Quán ăn nhanh Hưng Thịnh";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.picLogo.Location = new System.Drawing.Point(12, 12);
            this.picLogo.Name = "picLogo";
            this.picLogo.Size = new System.Drawing.Size(80, 80);
            this.picLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.picLogo.TabIndex = 1;
            this.picLogo.TabStop = false;

            this.lblDanhSachMonAn.AutoSize = true;
            this.lblDanhSachMonAn.Location = new System.Drawing.Point(12, 100);
            this.lblDanhSachMonAn.Name = "lblDanhSachMonAn";
            this.lblDanhSachMonAn.Size = new System.Drawing.Size(107, 16);
            this.lblDanhSachMonAn.TabIndex = 2;
            this.lblDanhSachMonAn.Text = "Danh sách món ăn:";
 
            this.btnXoa.Location = new System.Drawing.Point(20, 340);
            this.btnXoa.Name = "btnXoa";
            this.btnXoa.Size = new System.Drawing.Size(75, 30);
            this.btnXoa.TabIndex = 3;
            this.btnXoa.Text = "Xóa";
            this.btnXoa.UseVisualStyleBackColor = true;
            this.btnXoa.Click += new System.EventHandler(this.btnXoa_Click);
            this.lblChonBan.AutoSize = true;
            this.lblChonBan.Location = new System.Drawing.Point(150, 347);
            this.lblChonBan.Name = "lblChonBan";
            this.lblChonBan.Size = new System.Drawing.Size(65, 16);
            this.lblChonBan.TabIndex = 4;
            this.lblChonBan.Text = "Chọn bàn:";

            this.cbBan.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cbBan.FormattingEnabled = true;
            this.cbBan.Items.AddRange(new object[] { "Bàn 1", "Bàn 2", "Bàn 3", "Bàn 4", "Bàn 5" });
            this.cbBan.Location = new System.Drawing.Point(220, 344);
            this.cbBan.Name = "cbBan";
            this.cbBan.Size = new System.Drawing.Size(150, 24);
            this.cbBan.TabIndex = 5;
 
            this.btnOrder.Location = new System.Drawing.Point(380, 340);
            this.btnOrder.Name = "btnOrder";
            this.btnOrder.Size = new System.Drawing.Size(75, 30);
            this.btnOrder.TabIndex = 6;
            this.btnOrder.Text = "Order";
            this.btnOrder.UseVisualStyleBackColor = true;
            this.btnOrder.Click += new System.EventHandler(this.btnOrder_Click);

            this.lvOrder.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            new System.Windows.Forms.ColumnHeader { Text = "Tên món ăn", Width = 350 },
            new System.Windows.Forms.ColumnHeader { Text = "Số lượng", Width = 100 } });
            this.lvOrder.FullRowSelect = true;
            this.lvOrder.HideSelection = false;
            this.lvOrder.Location = new System.Drawing.Point(20, 380);
            this.lvOrder.Name = "lvOrder";
            this.lvOrder.Size = new System.Drawing.Size(560, 180);
            this.lvOrder.TabIndex = 7;
            this.lvOrder.UseCompatibleStateImageBehavior = false;
            this.lvOrder.View = System.Windows.Forms.View.Details;

            this.ClientSize = new System.Drawing.Size(600, 580);

            this.Controls.Add(this.lvOrder);
            this.Controls.Add(this.btnOrder);
            this.Controls.Add(this.cbBan);
            this.Controls.Add(this.lblChonBan);
            this.Controls.Add(this.btnXoa);
            this.Controls.Add(this.lblDanhSachMonAn);
            this.Controls.Add(this.picLogo);
            this.Controls.Add(this.lblTitle);
            this.Name = "Form1";
            this.Text = "Quán ăn nhanh Hưng Thịnh";
            ((System.ComponentModel.ISupportInitialize)(this.picLogo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}