using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class QLSV : Form
    {
        public QLSV()
        {
            InitializeComponent();
            ShowUC(new UCDashboard());
            lblTitle.Text = "🏠 TRANG CHỦ THỐNG KÊ";
        }

        private void ShowUC(UserControl uc)
        {
            panelDesktop.Controls.Clear();
            uc.Dock = DockStyle.Fill;
            panelDesktop.Controls.Add(uc);
        }

        private void btnSinhVien_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "👤 QUẢN LÝ SINH VIÊN";
            ShowUC(new UCSinhVien());
        }

        private void btnMonHoc_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "📚 QUẢN LÝ MÔN HỌC";
            ShowUC(new UCMonHoc());
        }

        private void btnDiem_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "📊 QUẢN LÝ ĐIỂM";
            ShowUC(new UCDiem());
        }

        // THÊM 2 NÚT MỚI
        private void btnKhoa_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "🏫 QUẢN LÝ KHOA";
            ShowUC(new UCKhoa());
        }

        private void btnLop_Click(object sender, EventArgs e)
        {
            lblTitle.Text = "🏫 QUẢN LÝ LỚP HỌC";
            ShowUC(new UCLop());
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn muốn thoát ứng dụng?", "Thoát", MessageBoxButtons.YesNo) == DialogResult.Yes)
                Application.Exit();
        }
    }
}