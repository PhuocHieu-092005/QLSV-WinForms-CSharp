using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class UCSinhVien : UserControl
    {
        Database db = new Database();
        DataTable dt = new DataTable();

        public UCSinhVien()
        {
            InitializeComponent();
        }

        private void UCSinhVien_Load(object sender, EventArgs e)
        {
            dt = db.GetSinhVien();
            dgvSinhVien.DataSource = dt;
            cboLop.DataSource = db.GetLop();
            cboLop.DisplayMember = "TenLop";
            cboLop.ValueMember = "MaLop";
            SetEnable(false);
            txtTimKiem.Text = "Nhập tên để tìm...";
        }

        private void btnChonAnh_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Images|*.jpg;*.png;*.jpeg";
                if (ofd.ShowDialog() == DialogResult.OK)
                    picAnh.Image = Image.FromFile(ofd.FileName);
            }
        }

        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            string search = txtTimKiem.Text.Trim();
            if (string.IsNullOrEmpty(search) || search == "Nhập tên để tìm...")
                dgvSinhVien.DataSource = dt;
            else
            {
                DataView dv = dt.DefaultView;
                dv.RowFilter = $"HoTen LIKE '%{search}%' OR MaSV LIKE '%{search}%'";
                dgvSinhVien.DataSource = dv.ToTable();
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaSV.Text)) { MessageBox.Show("Mã SV không được để trống!"); return; }
            string gt = rdoNam.Checked ? "Nam" : "Nữ";
            if (txtMaSV.Enabled)
            {
                if (dt.Select($"MaSV='{txtMaSV.Text}'").Length > 0) { MessageBox.Show("Mã đã tồn tại!"); return; }
                dt.Rows.Add(txtMaSV.Text, txtTenSV.Text, dtpNgaySinh.Value.ToShortDateString(), gt, txtDiaChi.Text, cboLop.Text);
            }
            else
            {
                DataRow[] rows = dt.Select($"MaSV='{txtMaSV.Text}'");
                if (rows.Length > 0) { rows[0]["HoTen"] = txtTenSV.Text; rows[0]["TenLop"] = cboLop.Text; rows[0]["DiaChi"] = txtDiaChi.Text; }
            }
            db.SaveData();
            SetEnable(false);
            MessageBox.Show("✔ Đã lưu thành công!");
        }

        void SetEnable(bool mo)
        {
            txtMaSV.Enabled = mo; txtTenSV.Enabled = mo; txtDiaChi.Enabled = mo;
            btnLuu.Enabled = mo; btnHuy.Enabled = mo;
            btnThem.Enabled = !mo; btnSua.Enabled = !mo; btnXoa.Enabled = !mo;
        }

        private void btnThem_Click(object sender, EventArgs e) { SetEnable(true); txtMaSV.Focus(); txtMaSV.Text = ""; txtTenSV.Text = ""; }
        private void btnSua_Click(object sender, EventArgs e) { if (txtMaSV.Text != "") { SetEnable(true); txtMaSV.Enabled = false; } }
        private void btnXoa_Click(object sender, EventArgs e) { if (dgvSinhVien.CurrentRow != null) { dgvSinhVien.Rows.Remove(dgvSinhVien.CurrentRow); db.SaveData(); } }
        private void btnHuy_Click(object sender, EventArgs e) { SetEnable(false); }

        private void dgvSinhVien_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var r = dgvSinhVien.Rows[e.RowIndex];
                txtMaSV.Text = r.Cells["MaSV"].Value?.ToString();
                txtTenSV.Text = r.Cells["HoTen"].Value?.ToString();
                cboLop.Text = r.Cells["TenLop"].Value?.ToString();
            }
        }

        // CÁC HÀM SỬA LỖI CS0103 (Do file Designer yêu cầu)
        private void cboLop_SelectedIndexChanged(object sender, EventArgs e) { }
        private void txtMaSV_TextChanged(object sender, EventArgs e) { }
        private void dgvSinhVien_CellContentClick(object sender, DataGridViewCellEventArgs e) { }
    }
}