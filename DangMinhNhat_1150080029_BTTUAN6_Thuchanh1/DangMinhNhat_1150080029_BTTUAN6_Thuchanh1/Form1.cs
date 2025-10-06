using System;
using System.Drawing;
using System.Windows.Forms;

namespace DangMinhNhat_1150080029_BTTUAN6_Thuchanh1
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            try
            {
                
                string imagePath = @"E:\burger.jpg";



                picLogo.Image = Image.FromFile(imagePath);
            }
            catch (Exception ex)
            {
                
                MessageBox.Show("Lỗi khi tải hình ảnh logo: " + ex.Message);
            }
            TaoDanhSachMonAn();
        }

        
        private void TaoDanhSachMonAn()
        {
            string[] dsMon = new string[]
            {
                "Cơm chiên trứng", "Bánh mỳ ốp la", "Coca", "Lipton",
                "Ốc rang muối", "Khoai tây chiên", "7 up", "Cam",
                "Mỳ xào hải sản", "Cá viên chiên", "Pepsi", "Cafe",
                "Burger bò nướng", "Đùi gà rán", "Bún bò Huế"
            };

            Button[] monAnButtons = new Button[dsMon.Length];
            int x = 20, y = 120, count = 0;

            for (int i = 0; i < dsMon.Length; i++)
            {
                monAnButtons[i] = new Button();
                monAnButtons[i].Text = dsMon[i];
                monAnButtons[i].Size = new Size(120, 30);
                monAnButtons[i].Location = new Point(x, y);
                monAnButtons[i].Click += MonAn_Click;
                this.Controls.Add(monAnButtons[i]);

                x += 130;
                count++;
                if ((i + 1) % 4 == 0) 
                {
                    x = 20;
                    y += 40;
                }
            }
        }

       
        private void MonAn_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            string mon = btn.Text;

            
            foreach (ListViewItem item in lvOrder.Items)
            {
                if (item.Text == mon)
                {
                    int soLuong = int.Parse(item.SubItems[1].Text);
                    item.SubItems[1].Text = (soLuong + 1).ToString();
                    return;
                }
            }

            
            ListViewItem newItem = new ListViewItem(mon);
            newItem.SubItems.Add("1");
            lvOrder.Items.Add(newItem);
        }

        
        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (lvOrder.SelectedItems.Count > 0)
            {
                foreach (ListViewItem item in lvOrder.SelectedItems)
                {
                    lvOrder.Items.Remove(item);
                }
            }
            else
            {
                MessageBox.Show("Vui lòng chọn một món ăn để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        
        private void btnOrder_Click(object sender, EventArgs e)
        {
            if (cbBan.SelectedIndex == -1)
            {
                MessageBox.Show("Vui lòng chọn bàn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (lvOrder.Items.Count == 0)
            {
                MessageBox.Show("Chưa có món ăn nào được chọn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string ban = cbBan.SelectedItem.ToString();
            
            string thongTinOrder = $"Bàn: {ban}\r\n";
            thongTinOrder += "-------------------------\r\n";
            foreach (ListViewItem item in lvOrder.Items)
            {
                thongTinOrder += $"{item.Text} - Số lượng: {item.SubItems[1].Text}\r\n";
            }

            
            System.IO.File.WriteAllText("order.txt", thongTinOrder);

            MessageBox.Show($"Đã gửi order của {ban} xuống bếp thành công!\n(Thông tin đã được lưu vào file order.txt)", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            lvOrder.Items.Clear();
            cbBan.SelectedIndex = -1;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }
    }
}