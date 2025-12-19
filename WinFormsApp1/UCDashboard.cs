using System;
using System.Drawing;
using System.Windows.Forms;

namespace WinFormsApp1
{
    public partial class UCDashboard : UserControl
    {
        Database db = new Database();
        public UCDashboard()
        {
            InitializeComponent(); // Hàm này sẽ gọi từ file .Designer.cs
            this.BackColor = Color.White;
            this.Dock = DockStyle.Fill;
            SetupUI();
        }

        void SetupUI()
        {
            Label lblHello = new Label()
            {
                Text = "HỆ THỐNG QUẢN LÝ ĐÀO TẠO",
                Font = new Font("Segoe UI", 20, FontStyle.Bold),
                ForeColor = Color.FromArgb(44, 62, 80),
                Location = new Point(30, 20),
                AutoSize = true
            };
            this.Controls.Add(lblHello);
            CreateBox("SINH VIÊN", db.CountSV().ToString(), Color.FromArgb(52, 152, 219), 30, 80);
            CreateBox("MÔN HỌC", db.CountMH().ToString(), Color.FromArgb(46, 204, 113), 280, 80);
            CreateBox("BẢNG ĐIỂM", db.CountDiem().ToString(), Color.FromArgb(231, 76, 60), 530, 80);
        }

        void CreateBox(string title, string value, Color color, int x, int y)
        {
            Panel p = new Panel() { BackColor = color, Size = new Size(230, 130), Location = new Point(x, y) };
            Label lTitle = new Label() { Text = title, ForeColor = Color.White, Font = new Font("Segoe UI", 12, FontStyle.Bold), Location = new Point(15, 15), AutoSize = true };
            Label lVal = new Label() { Text = value, ForeColor = Color.White, Font = new Font("Segoe UI", 30, FontStyle.Bold), Location = new Point(15, 50), AutoSize = true };
            p.Controls.Add(lTitle); p.Controls.Add(lVal);
            this.Controls.Add(p);
        }

        // KHÔNG VIẾT HÀM InitializeComponent Ở ĐÂY NỮA
    }
}