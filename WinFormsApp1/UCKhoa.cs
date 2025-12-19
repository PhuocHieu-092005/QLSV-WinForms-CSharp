using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class UCKhoa : UserControl
    {
        Database db = new Database();

        // Khai báo các Control giao diện
        DataGridView dgvKhoa = new DataGridView();
        TextBox txtMaKhoa = new TextBox();
        TextBox txtTenKhoa = new TextBox();
        Button btnLuu = new Button();
        Button btnXoa = new Button();

        public UCKhoa()
        {
            InitializeComponent(); // Gọi từ file Designer
            SetupUI();             // Vẽ giao diện hiện đại
        }

        private void UCKhoa_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        private void LoadData()
        {
            dgvKhoa.DataSource = db.GetKhoa();
            if (dgvKhoa.Columns.Count >= 2)
            {
                dgvKhoa.Columns[0].HeaderText = "Mã Khoa";
                dgvKhoa.Columns[1].HeaderText = "Tên Khoa";
            }
        }

        void SetupUI()
        {
            this.BackColor = Color.White;

            // GroupBox nhập liệu
            GroupBox gb = new GroupBox()
            {
                Text = "THÔNG TIN KHOA",
                Location = new Point(20, 20),
                Size = new Size(860, 180),
                Font = new Font("Segoe UI", 10, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80)
            };

            Label lbl1 = new Label() { Text = "Mã Khoa:", Location = new Point(30, 45), AutoSize = true };
            txtMaKhoa.Location = new Point(150, 42); txtMaKhoa.Size = new Size(200, 30);

            Label lbl2 = new Label() { Text = "Tên Khoa:", Location = new Point(30, 95), AutoSize = true };
            txtTenKhoa.Location = new Point(150, 92); txtTenKhoa.Size = new Size(300, 30);

            // Nút bấm Modern
            StyleButton(btnLuu, Color.FromArgb(26, 188, 156), "✔  LƯU KHOA", new Point(150, 135));
            StyleButton(btnXoa, Color.FromArgb(231, 76, 60), "🗑  XÓA KHOA", new Point(310, 135));

            btnLuu.Click += (s, e) => {
                if (!string.IsNullOrEmpty(txtMaKhoa.Text))
                {
                    db.dtKhoa.Rows.Add(txtMaKhoa.Text, txtTenKhoa.Text);
                    db.SaveData();
                    MessageBox.Show("Đã thêm khoa thành công!");
                    txtMaKhoa.Clear(); txtTenKhoa.Clear();
                }
            };

            btnXoa.Click += (s, e) => {
                if (dgvKhoa.CurrentRow != null)
                {
                    dgvKhoa.Rows.Remove(dgvKhoa.CurrentRow);
                    db.SaveData();
                }
            };

            gb.Controls.AddRange(new Control[] { lbl1, txtMaKhoa, lbl2, txtTenKhoa, btnLuu, btnXoa });

            // DataGridView Modern
            dgvKhoa.Location = new Point(20, 220);
            dgvKhoa.Size = new Size(860, 350);
            dgvKhoa.BackgroundColor = Color.White;
            dgvKhoa.BorderStyle = BorderStyle.None;
            dgvKhoa.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvKhoa.EnableHeadersVisualStyles = false;
            dgvKhoa.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(44, 62, 80);
            dgvKhoa.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvKhoa.ColumnHeadersHeight = 40;
            dgvKhoa.SelectionMode = DataGridViewSelectionMode.FullRowSelect;

            this.Controls.AddRange(new Control[] { gb, dgvKhoa });
            this.Load += UCKhoa_Load;
        }

        private void StyleButton(Button btn, Color color, string text, Point loc)
        {
            btn.Location = loc; btn.Size = new Size(150, 40);
            btn.FlatStyle = FlatStyle.Flat; btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = color; btn.ForeColor = Color.White;
            btn.Font = new Font("Segoe UI", 9, FontStyle.Bold);
            btn.Text = text; btn.Cursor = Cursors.Hand;
        }
    }
}