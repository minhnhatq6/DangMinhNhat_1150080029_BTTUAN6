using System;
using System.Data; 
using System.Data.SqlClient; 
using System.Windows.Forms;

namespace DangMinhNhat_1150080029_BTTUAN6_Lab4th1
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
    }
}