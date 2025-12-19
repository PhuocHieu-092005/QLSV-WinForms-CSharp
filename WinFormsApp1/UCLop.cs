using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class UCLop : UserControl
    {
        Database db = new Database();
        ComboBox cboKhoa = new ComboBox();
        TextBox txtMa = new TextBox();
        TextBox txtTen = new TextBox();
        DataGridView dgv = new DataGridView();
        Button btnLuu = new Button();

        public UCLop()
        {
            InitializeComponent(); // Hàm này sẽ gọi từ file Designer.cs
            SetupUI();
        }

        void SetupUI()
        {
            this.BackColor = Color.White;
            Label l0 = new Label() { Text = "Chọn Khoa:", Location = new Point(50, 30), Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            cboKhoa.Location = new Point(150, 27); cboKhoa.Size = new Size(250, 30);
            cboKhoa.DropDownStyle = ComboBoxStyle.DropDownList;

            Label l1 = new Label() { Text = "Mã Lớp:", Location = new Point(50, 75), Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            txtMa.Location = new Point(150, 72); txtMa.Size = new Size(200, 30);
            Label l2 = new Label() { Text = "Tên Lớp:", Location = new Point(50, 120), Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            txtTen.Location = new Point(150, 117); txtTen.Size = new Size(250, 30);

            btnLuu.Text = "✔ LƯU LỚP"; btnLuu.Location = new Point(150, 165); btnLuu.Size = new Size(150, 45);
            btnLuu.BackColor = Color.FromArgb(52, 152, 219); btnLuu.ForeColor = Color.White; btnLuu.FlatStyle = FlatStyle.Flat;
            btnLuu.Click += (s, e) => {
                if (!string.IsNullOrEmpty(txtMa.Text) && cboKhoa.SelectedValue != null)
                {
                    db.dtLop.Rows.Add(txtMa.Text, txtTen.Text, cboKhoa.SelectedValue.ToString());
                    db.SaveData();
                    MessageBox.Show("Đã thêm lớp học thành công!");
                }
            };

            dgv.Location = new Point(50, 230); dgv.Size = new Size(800, 340);
            dgv.BackgroundColor = Color.White; dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            this.Controls.AddRange(new Control[] { l0, cboKhoa, l1, txtMa, l2, txtTen, btnLuu, dgv });
            this.Load += UCLop_Load;
        }

        private void UCLop_Load(object sender, EventArgs e)
        {
            cboKhoa.DataSource = db.GetKhoa();
            cboKhoa.DisplayMember = "TenKhoa";
            cboKhoa.ValueMember = "MaKhoa";
            dgv.DataSource = db.GetLop();
        }
    }
}