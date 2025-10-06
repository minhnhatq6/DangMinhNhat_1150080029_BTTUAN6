namespace DangMinhNhat_1150080029_BTTUAN6_Lab4th2
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.btnMoKetNoi = new System.Windows.Forms.Button();
            this.btnDongKetNoi = new System.Windows.Forms.Button();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.btnDemSV = new System.Windows.Forms.Button();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtNgaySinh = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.txtHoTenSV = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.btnXemThongTin = new System.Windows.Forms.Button();
            this.txtNhapMaSV = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.lvSinhVien = new System.Windows.Forms.ListView();
            this.colMaSV = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colHoTen = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colNgaySinh = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colMaLop = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnXemDanhSach = new System.Windows.Forms.Button();
            this.groupBox4 = new System.Windows.Forms.GroupBox();
            this.lvLopTheoKhoa = new System.Windows.Forms.ListView();
            this.colTenLop = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.colMaLop2 = ((System.Windows.Forms.ColumnHeader)(new System.Windows.Forms.ColumnHeader()));
            this.btnXemDSLopTheoKhoa = new System.Windows.Forms.Button();
            this.txtNhapTenKhoa = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBox1.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox4.SuspendLayout();
            this.SuspendLayout();
            // 
            // btnMoKetNoi
            // 
            this.btnMoKetNoi.Location = new System.Drawing.Point(21, 21);
            this.btnMoKetNoi.Name = "btnMoKetNoi";
            this.btnMoKetNoi.Size = new System.Drawing.Size(125, 30);
            this.btnMoKetNoi.TabIndex = 0;
            this.btnMoKetNoi.Text = "Mở Kết Nối";
            this.btnMoKetNoi.UseVisualStyleBackColor = true;
            this.btnMoKetNoi.Click += new System.EventHandler(this.btnMoKetNoi_Click);
            // 
            // btnDongKetNoi
            // 
            this.btnDongKetNoi.Location = new System.Drawing.Point(152, 21);
            this.btnDongKetNoi.Name = "btnDongKetNoi";
            this.btnDongKetNoi.Size = new System.Drawing.Size(125, 30);
            this.btnDongKetNoi.TabIndex = 1;
            this.btnDongKetNoi.Text = "Đóng Kết Nối";
            this.btnDongKetNoi.UseVisualStyleBackColor = true;
            this.btnDongKetNoi.Click += new System.EventHandler(this.btnDongKetNoi_Click);
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.btnDemSV);
            this.groupBox1.Location = new System.Drawing.Point(12, 69);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(776, 73);
            this.groupBox1.TabIndex = 2;
            this.groupBox1.TabStop = false;
            this.groupBox1.Text = "1. Truy vấn lấy 1 giá trị (ExecuteScalar)";
            // 
            // btnDemSV
            // 
            this.btnDemSV.Location = new System.Drawing.Point(21, 29);
            this.btnDemSV.Name = "btnDemSV";
            this.btnDemSV.Size = new System.Drawing.Size(193, 30);
            this.btnDemSV.TabIndex = 0;
            this.btnDemSV.Text = "Đếm số lượng sinh viên";
            this.btnDemSV.UseVisualStyleBackColor = true;
            this.btnDemSV.Click += new System.EventHandler(this.btnDemSV_Click);
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txtNgaySinh);
            this.groupBox2.Controls.Add(this.label4);
            this.groupBox2.Controls.Add(this.txtHoTenSV);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.btnXemThongTin);
            this.groupBox2.Controls.Add(this.txtNhapMaSV);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Location = new System.Drawing.Point(12, 148);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(776, 111);
            this.groupBox2.TabIndex = 3;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "2. Truy vấn lấy 1 dòng dữ liệu (ExecuteReader)";
            // 
            // txtNgaySinh
            // 
            this.txtNgaySinh.Location = new System.Drawing.Point(495, 68);
            this.txtNgaySinh.Name = "txtNgaySinh";
            this.txtNgaySinh.ReadOnly = true;
            this.txtNgaySinh.Size = new System.Drawing.Size(262, 22);
            this.txtNgaySinh.TabIndex = 6;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Location = new System.Drawing.Point(420, 71);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(70, 16);
            this.label4.TabIndex = 5;
            this.label4.Text = "Ngày sinh:";
            // 
            // txtHoTenSV
            // 
            this.txtHoTenSV.Location = new System.Drawing.Point(144, 71);
            this.txtHoTenSV.Name = "txtHoTenSV";
            this.txtHoTenSV.ReadOnly = true;
            this.txtHoTenSV.Size = new System.Drawing.Size(262, 22);
            this.txtHoTenSV.TabIndex = 4;
            this.txtHoTenSV.TextChanged += new System.EventHandler(this.txtHoTenSV_TextChanged);
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(18, 71);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(89, 16);
            this.label3.TabIndex = 3;
            this.label3.Text = "Tên sinh viên:";
            // 
            // btnXemThongTin
            // 
            this.btnXemThongTin.Location = new System.Drawing.Point(433, 26);
            this.btnXemThongTin.Name = "btnXemThongTin";
            this.btnXemThongTin.Size = new System.Drawing.Size(193, 30);
            this.btnXemThongTin.TabIndex = 2;
            this.btnXemThongTin.Text = "Xem thông tin chi tiết";
            this.btnXemThongTin.UseVisualStyleBackColor = true;
            this.btnXemThongTin.Click += new System.EventHandler(this.btnXemThongTin_Click);
            // 
            // txtNhapMaSV
            // 
            this.txtNhapMaSV.Location = new System.Drawing.Point(144, 30);
            this.txtNhapMaSV.Name = "txtNhapMaSV";
            this.txtNhapMaSV.Size = new System.Drawing.Size(262, 22);
            this.txtNhapMaSV.TabIndex = 1;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(18, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(120, 16);
            this.label1.TabIndex = 0;
            this.label1.Text = "Nhập mã sinh viên:";
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.lvSinhVien);
            this.groupBox3.Controls.Add(this.btnXemDanhSach);
            this.groupBox3.Location = new System.Drawing.Point(12, 265);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(776, 284);
            this.groupBox3.TabIndex = 4;
            this.groupBox3.TabStop = false;
            this.groupBox3.Text = "3. Truy vấn lấy nhiều dòng dữ liệu (ExecuteReader)";
            // 
            // lvSinhVien
            // 
            this.lvSinhVien.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colMaSV,
            this.colHoTen,
            this.colNgaySinh,
            this.colMaLop});
            this.lvSinhVien.GridLines = true;
            this.lvSinhVien.HideSelection = false;
            this.lvSinhVien.Location = new System.Drawing.Point(21, 67);
            this.lvSinhVien.Name = "lvSinhVien";
            this.lvSinhVien.Size = new System.Drawing.Size(736, 202);
            this.lvSinhVien.TabIndex = 1;
            this.lvSinhVien.UseCompatibleStateImageBehavior = false;
            this.lvSinhVien.View = System.Windows.Forms.View.Details;
            // 
            // colMaSV
            // 
            this.colMaSV.Text = "Mã sinh viên";
            this.colMaSV.Width = 120;
            // 
            // colHoTen
            // 
            this.colHoTen.Text = "Họ tên sinh viên";
            this.colHoTen.Width = 200;
            // 
            // colNgaySinh
            // 
            this.colNgaySinh.Text = "Ngày sinh";
            this.colNgaySinh.Width = 120;
            // 
            // colMaLop
            // 
            this.colMaLop.Text = "Mã lớp";
            this.colMaLop.Width = 100;
            // 
            // btnXemDanhSach
            // 
            this.btnXemDanhSach.Location = new System.Drawing.Point(21, 21);
            this.btnXemDanhSach.Name = "btnXemDanhSach";
            this.btnXemDanhSach.Size = new System.Drawing.Size(193, 30);
            this.btnXemDanhSach.TabIndex = 0;
            this.btnXemDanhSach.Text = "Xem danh sách";
            this.btnXemDanhSach.UseVisualStyleBackColor = true;
            this.btnXemDanhSach.Click += new System.EventHandler(this.btnXemDanhSach_Click);
            // 
            // groupBox4
            // 
            this.groupBox4.Controls.Add(this.lvLopTheoKhoa);
            this.groupBox4.Controls.Add(this.btnXemDSLopTheoKhoa);
            this.groupBox4.Controls.Add(this.txtNhapTenKhoa);
            this.groupBox4.Controls.Add(this.label2);
            this.groupBox4.Location = new System.Drawing.Point(12, 555);
            this.groupBox4.Name = "groupBox4";
            this.groupBox4.Size = new System.Drawing.Size(776, 230);
            this.groupBox4.TabIndex = 5;
            this.groupBox4.TabStop = false;
            this.groupBox4.Text = "4. Sử dụng Parameter để truy vấn dữ liệu";
            // 
            // lvLopTheoKhoa
            // 
            this.lvLopTheoKhoa.Columns.AddRange(new System.Windows.Forms.ColumnHeader[] {
            this.colTenLop,
            this.colMaLop2});
            this.lvLopTheoKhoa.GridLines = true;
            this.lvLopTheoKhoa.HideSelection = false;
            this.lvLopTheoKhoa.Location = new System.Drawing.Point(21, 74);
            this.lvLopTheoKhoa.Name = "lvLopTheoKhoa";
            this.lvLopTheoKhoa.Size = new System.Drawing.Size(736, 141);
            this.lvLopTheoKhoa.TabIndex = 3;
            this.lvLopTheoKhoa.UseCompatibleStateImageBehavior = false;
            this.lvLopTheoKhoa.View = System.Windows.Forms.View.Details;
            // 
            // colTenLop
            // 
            this.colTenLop.Text = "Tên Lớp";
            this.colTenLop.Width = 250;
            // 
            // colMaLop2
            // 
            this.colMaLop2.Text = "Mã Lớp";
            this.colMaLop2.Width = 150;
            // 
            // btnXemDSLopTheoKhoa
            // 
            this.btnXemDSLopTheoKhoa.Location = new System.Drawing.Point(396, 29);
            this.btnXemDSLopTheoKhoa.Name = "btnXemDSLopTheoKhoa";
            this.btnXemDSLopTheoKhoa.Size = new System.Drawing.Size(193, 30);
            this.btnXemDSLopTheoKhoa.TabIndex = 2;
            this.btnXemDSLopTheoKhoa.Text = "Xem danh sách";
            this.btnXemDSLopTheoKhoa.UseVisualStyleBackColor = true;
            this.btnXemDSLopTheoKhoa.Click += new System.EventHandler(this.btnXemDSLopTheoKhoa_Click);
            // 
            // txtNhapTenKhoa
            // 
            this.txtNhapTenKhoa.Location = new System.Drawing.Point(128, 33);
            this.txtNhapTenKhoa.Name = "txtNhapTenKhoa";
            this.txtNhapTenKhoa.Size = new System.Drawing.Size(262, 22);
            this.txtNhapTenKhoa.TabIndex = 1;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(18, 36);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(97, 16);
            this.label2.TabIndex = 0;
            this.label2.Text = "Nhập tên khoa:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 797);
            this.Controls.Add(this.groupBox4);
            this.Controls.Add(this.groupBox3);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.btnDongKetNoi);
            this.Controls.Add(this.btnMoKetNoi);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Thực hành 2 - Truy vấn dữ liệu";
            this.groupBox1.ResumeLayout(false);
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.groupBox3.ResumeLayout(false);
            this.groupBox4.ResumeLayout(false);
            this.groupBox4.PerformLayout();
            this.ResumeLayout(false);

        }
        #endregion

        private System.Windows.Forms.Button btnMoKetNoi;
        private System.Windows.Forms.Button btnDongKetNoi;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.Button btnDemSV;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.Button btnXemThongTin;
        private System.Windows.Forms.TextBox txtNhapMaSV;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.TextBox txtNgaySinh;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtHoTenSV;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.ListView lvSinhVien;
        private System.Windows.Forms.Button btnXemDanhSach;
        private System.Windows.Forms.ColumnHeader colMaSV;
        private System.Windows.Forms.ColumnHeader colHoTen;
        private System.Windows.Forms.ColumnHeader colNgaySinh;
        private System.Windows.Forms.ColumnHeader colMaLop;
        private System.Windows.Forms.GroupBox groupBox4;
        private System.Windows.Forms.ListView lvLopTheoKhoa;
        private System.Windows.Forms.Button btnXemDSLopTheoKhoa;
        private System.Windows.Forms.TextBox txtNhapTenKhoa;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ColumnHeader colTenLop;
        private System.Windows.Forms.ColumnHeader colMaLop2;
    }
}