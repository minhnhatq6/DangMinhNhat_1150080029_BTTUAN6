using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace DangMinhNhat_1150080029_BTTUAN6_Lab4th2
{
    public partial class Form1 : Form
    {
        
        string strCon = @"Data Source=NHAT;Initial Catalog=QuanLySinhVienDB;Integrated Security=True;TrustServerCertificate=True";

        SqlConnection sqlCon = null;

        public Form1()
        {
            InitializeComponent();
        }

        
        private void btnMoKetNoi_Click(object sender, EventArgs e)
        {
            try
            {
                if (sqlCon == null)
                {
                    sqlCon = new SqlConnection(strCon);
                }
                if (sqlCon.State == ConnectionState.Closed)
                {
                    sqlCon.Open();
                    MessageBox.Show("Kết nối thành công!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message);
            }
        }

        private void btnDongKetNoi_Click(object sender, EventArgs e)
        {
            if (sqlCon != null && sqlCon.State == ConnectionState.Open)
            {
                sqlCon.Close();
                MessageBox.Show("Đóng kết nối thành công!");
            }
            else
            {
                MessageBox.Show("Chưa tạo kết nối hoặc kết nối đã đóng!");
            }
        }

        
        private void btnDemSV_Click(object sender, EventArgs e)
        {
            if (sqlCon == null || sqlCon.State == ConnectionState.Closed)
            {
                MessageBox.Show("Vui lòng mở kết nối trước!");
                return;
            }

            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandType = CommandType.Text;
            sqlCmd.CommandText = "SELECT COUNT(*) FROM SinhVien";
            sqlCmd.Connection = sqlCon;

            try
            {
                
                int soLuongSV = (int)sqlCmd.ExecuteScalar();
                MessageBox.Show("Số lượng sinh viên là: " + soLuongSV);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thực thi truy vấn: " + ex.Message);
            }
        }

        
        private void btnXemThongTin_Click(object sender, EventArgs e)
        {
            if (sqlCon == null || sqlCon.State == ConnectionState.Closed)
            {
                MessageBox.Show("Vui lòng mở kết nối trước!");
                return;
            }

            string maSV = txtNhapMaSV.Text.Trim();
            if (string.IsNullOrEmpty(maSV))
            {
                MessageBox.Show("Vui lòng nhập mã sinh viên!");
                return;
            }

            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandType = CommandType.Text;
            sqlCmd.CommandText = "SELECT * FROM SinhVien WHERE MaSV = @maSV";

            
            sqlCmd.Parameters.AddWithValue("@maSV", maSV);

            sqlCmd.Connection = sqlCon;

            try
            {
                SqlDataReader reader = sqlCmd.ExecuteReader();
                if (reader.Read()) 
                {
                    txtHoTenSV.Text = reader.GetString(1);
                    txtNgaySinh.Text = reader.GetDateTime(2).ToString("dd/MM/yyyy");
                }
                else
                {
                    MessageBox.Show("Không tìm thấy sinh viên có mã " + maSV);
                    txtHoTenSV.Text = "";
                    txtNgaySinh.Text = "";
                }
                reader.Close(); 
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thực thi truy vấn: " + ex.Message);
            }
        }

       
        private void btnXemDanhSach_Click(object sender, EventArgs e)
        {
            if (sqlCon == null || sqlCon.State == ConnectionState.Closed)
            {
                MessageBox.Show("Vui lòng mở kết nối trước!");
                return;
            }

            lvSinhVien.Items.Clear(); 

            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandType = CommandType.Text;
            sqlCmd.CommandText = "SELECT * FROM SinhVien";
            sqlCmd.Connection = sqlCon;

            try
            {
                SqlDataReader reader = sqlCmd.ExecuteReader();
                while (reader.Read()) 
                {
                    string maSV = reader.GetString(0);
                    string hoTen = reader.GetString(1);
                    string ngaySinh = reader.GetDateTime(2).ToString("dd/MM/yyyy");
                    string maLop = reader.GetString(3);

                    
                    ListViewItem lvi = new ListViewItem(maSV);
                    lvi.SubItems.Add(hoTen);
                    lvi.SubItems.Add(ngaySinh);
                    lvi.SubItems.Add(maLop);

                    
                    lvSinhVien.Items.Add(lvi);
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thực thi truy vấn: " + ex.Message);
            }
        }

        private void txtNhapMaSV_TextChanged(object sender, EventArgs e)
        {

        }

        private void btnXemDSLopTheoKhoa_Click(object sender, EventArgs e)
        {
            if (sqlCon == null || sqlCon.State == ConnectionState.Closed)
            {
                MessageBox.Show("Vui lòng mở kết nối trước!");
                return;
            }

            string tenKhoa = txtNhapTenKhoa.Text.Trim();
            if (string.IsNullOrEmpty(tenKhoa))
            {
                MessageBox.Show("Vui lòng nhập tên khoa!");
                return;
            }


            string maKhoa = "";
            if (tenKhoa.Equals("Công nghệ thông tin", StringComparison.OrdinalIgnoreCase))
            {
                maKhoa = "CNTT";
            }
            else if (tenKhoa.Equals("Cơ khí", StringComparison.OrdinalIgnoreCase))
            {
                maKhoa = "CK";
            }
            else if (tenKhoa.Equals("Điện tử", StringComparison.OrdinalIgnoreCase))
            {
                maKhoa = "DT";
            }
            else
            {
                MessageBox.Show("Không tìm thấy khoa '" + tenKhoa + "'.\nVui lòng thử lại với: Công nghệ thông tin, Cơ khí, Điện tử.");
                return;
            }

            lvLopTheoKhoa.Items.Clear(); 


            SqlCommand sqlCmd = new SqlCommand();
            sqlCmd.CommandType = CommandType.Text;
            sqlCmd.CommandText = "SELECT * FROM Lop WHERE MaKhoa = @maKhoa";


            SqlParameter parMaKhoa = new SqlParameter("@maKhoa", SqlDbType.Char);
            parMaKhoa.Value = maKhoa;
            sqlCmd.Parameters.Add(parMaKhoa);

            sqlCmd.Connection = sqlCon;

            try
            {
                SqlDataReader reader = sqlCmd.ExecuteReader();
                while (reader.Read())
                {
                    string maLop = reader.GetString(0);
                    string tenLop = reader.GetString(1);

                    ListViewItem lvi = new ListViewItem(tenLop);
                    lvi.SubItems.Add(maLop);
                    lvLopTheoKhoa.Items.Add(lvi);
                }
                reader.Close();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thực thi truy vấn: " + ex.Message);
            }
        }

        private void txtHoTenSV_TextChanged(object sender, EventArgs e)
        {

        }
    }
}