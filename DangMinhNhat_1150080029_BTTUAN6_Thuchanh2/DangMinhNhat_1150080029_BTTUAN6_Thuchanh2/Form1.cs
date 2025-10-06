using System;
using System.Windows.Forms;

namespace DangMinhNhat_1150080029_BTTUAN6_Thuchanh2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtHoTen.Text))
            {
                MessageBox.Show("Họ tên sinh viên không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtHoTen.Focus();
                return;
            }

            ListViewItem newItem = new ListViewItem(txtHoTen.Text);
            newItem.SubItems.Add(dtpNgaySinh.Value.ToString("dd/MM/yyyy"));
            newItem.SubItems.Add(txtLop.Text);
            newItem.SubItems.Add(txtDiaChi.Text);

            lvSinhVien.Items.Add(newItem);
            XoaThongTinNhap();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (lvSinhVien.SelectedItems.Count > 0)
            {
                if (string.IsNullOrWhiteSpace(txtHoTen.Text))
                {
                    MessageBox.Show("Họ tên sinh viên không được để trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtHoTen.Focus();
                    return;
                }

                ListViewItem selectedItem = lvSinhVien.SelectedItems[0];
                selectedItem.SubItems[0].Text = txtHoTen.Text;
                selectedItem.SubItems[1].Text = dtpNgaySinh.Value.ToString("dd/MM/yyyy");
                selectedItem.SubItems[2].Text = txtLop.Text;
                selectedItem.SubItems[3].Text = txtDiaChi.Text;

                MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một sinh viên trong danh sách để sửa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (lvSinhVien.SelectedItems.Count > 0)
            {
                DialogResult result = MessageBox.Show("Bạn có chắc chắn muốn xóa sinh viên này?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (result == DialogResult.Yes)
                {
                    lvSinhVien.Items.Remove(lvSinhVien.SelectedItems[0]);
                    XoaThongTinNhap();
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một sinh viên trong danh sách để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lvSinhVien_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lvSinhVien.SelectedItems.Count > 0)
            {
                ListViewItem selectedItem = lvSinhVien.SelectedItems[0];
                txtHoTen.Text = selectedItem.SubItems[0].Text;
                dtpNgaySinh.Value = DateTime.ParseExact(selectedItem.SubItems[1].Text, "dd/MM/yyyy", null);
                txtLop.Text = selectedItem.SubItems[2].Text;
                txtDiaChi.Text = selectedItem.SubItems[3].Text;
            }
        }

        private void XoaThongTinNhap()
        {
            txtHoTen.Clear();
            txtLop.Clear();
            txtDiaChi.Clear();
            dtpNgaySinh.Value = DateTime.Now;
            txtHoTen.Focus();
        }
    }
}
