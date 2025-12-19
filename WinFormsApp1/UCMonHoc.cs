using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class UCMonHoc : UserControl
    {
        Database db = new Database();
        DataTable dt = new DataTable();

        DataGridView dgv = new DataGridView();
        TextBox txtMa = new TextBox();
        TextBox txtTen = new TextBox();
        Button btnAdd = new Button();
        Button btnSave = new Button();

        public UCMonHoc()
        {
            InitializeComponent();
            SetupModernUI();
        }

        void SetupModernUI()
        {
            this.BackColor = Color.White;
            Label l1 = new Label() { Text = "Mã Môn:", Location = new Point(50, 50), Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            txtMa.Location = new Point(150, 47); txtMa.Size = new Size(200, 30);
            Label l2 = new Label() { Text = "Tên Môn:", Location = new Point(50, 100), Font = new Font("Segoe UI", 10, FontStyle.Bold) };
            txtTen.Location = new Point(150, 97); txtTen.Size = new Size(300, 30);
            btnAdd.Text = "THÊM"; btnAdd.Location = new Point(150, 150); btnAdd.Click += (s, e) => { txtMa.Clear(); txtTen.Clear(); txtMa.Focus(); };
            btnSave.Text = "LƯU"; btnSave.Location = new Point(270, 150); btnSave.Click += (s, e) => {
                if (txtMa.Text != "") { dt.Rows.Add(txtMa.Text, txtTen.Text, 3); db.SaveData(); MessageBox.Show("Đã lưu!"); }
            };
            dgv.Location = new Point(50, 220); dgv.Size = new Size(800, 300); dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            this.Controls.AddRange(new Control[] { l1, txtMa, l2, txtTen, btnAdd, btnSave, dgv });
            this.Load += UCMonHoc_Load;
        }

        private void UCMonHoc_Load(object sender, EventArgs e)
        {
            dt = db.GetMonHoc();
            dgv.DataSource = dt;
        }
        private void InitializeComponent() { }
    }
}