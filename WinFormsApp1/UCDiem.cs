using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class UCDiem : UserControl
    {
        Database db = new Database();
        DataTable dtDiem = new DataTable();

        ComboBox cboSV = new ComboBox();
        ComboBox cboMH = new ComboBox();
        TextBox txtDiem = new TextBox();
        DataGridView dgvDiem = new DataGridView();
        Button btnLuu = new Button();
        Button btnXoa = new Button();

        public UCDiem()
        {
            InitializeComponent();
            SetupUI();
        }

        private void UCDiem_Load(object sender, EventArgs e)
        {
            cboSV.DataSource = db.GetSinhVien();
            cboSV.DisplayMember = "HoTen"; cboSV.ValueMember = "MaSV";
            cboMH.DataSource = db.GetMonHoc();
            cboMH.DisplayMember = "TenMH"; cboMH.ValueMember = "MaMH";
            dtDiem = db.GetDiem();
            dgvDiem.DataSource = dtDiem;
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (cboSV.SelectedValue == null || cboMH.SelectedValue == null) return;
            if (!double.TryParse(txtDiem.Text, out double diem) || diem < 0 || diem > 10)
            {
                MessageBox.Show("Điểm phải từ 0 đến 10!"); return;
            }
            string sv = cboSV.SelectedValue.ToString();
            string mh = cboMH.SelectedValue.ToString();
            DataRow[] rows = dtDiem.Select($"MaSV='{sv}' AND MaMH='{mh}'");
            if (rows.Length > 0) rows[0]["DiemSo"] = diem;
            else dtDiem.Rows.Add(sv, mh, diem);
            db.SaveDiem();
            MessageBox.Show("✔ Đã lưu điểm!");
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dgvDiem.CurrentRow != null) { dgvDiem.Rows.Remove(dgvDiem.CurrentRow); db.SaveDiem(); }
        }

        void SetupUI()
        {
            this.BackColor = Color.White;
            GroupBox gb = new GroupBox() { Text = "QUẢN LÝ ĐIỂM", Location = new Point(20, 20), Size = new Size(860, 180), Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            Label l1 = new Label() { Text = "Sinh Viên:", Location = new Point(30, 45), AutoSize = true };
            cboSV.Location = new Point(150, 42); cboSV.Size = new Size(250, 30); cboSV.DropDownStyle = ComboBoxStyle.DropDownList;
            Label l2 = new Label() { Text = "Môn Học:", Location = new Point(30, 90), AutoSize = true };
            cboMH.Location = new Point(150, 87); cboMH.Size = new Size(250, 30); cboMH.DropDownStyle = ComboBoxStyle.DropDownList;
            Label l3 = new Label() { Text = "Điểm:", Location = new Point(30, 135), AutoSize = true };
            txtDiem.Location = new Point(150, 132);
            btnLuu.Text = "LƯU"; btnLuu.Location = new Point(450, 40); btnLuu.Size = new Size(100, 40); btnLuu.BackColor = Color.LightGreen; btnLuu.Click += btnLuu_Click;
            btnXoa.Text = "XÓA"; btnXoa.Location = new Point(450, 90); btnXoa.Size = new Size(100, 40); btnXoa.BackColor = Color.LightCoral; btnXoa.Click += btnXoa_Click;
            gb.Controls.AddRange(new Control[] { l1, cboSV, l2, cboMH, l3, txtDiem, btnLuu, btnXoa });
            dgvDiem.Location = new Point(20, 220); dgvDiem.Size = new Size(860, 350); dgvDiem.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.Controls.AddRange(new Control[] { gb, dgvDiem });
            this.Load += UCDiem_Load;
        }
    }
}