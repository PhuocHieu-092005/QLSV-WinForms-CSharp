using System;
using System.Drawing;
using System.Windows.Forms;
using WinFormsApp1; // Thêm namespace của form QLSV

namespace QLSV
{
    public partial class Login : Form
    {
        public Login()
        {
            InitializeComponent();
        }

        // 1. Code nút Đóng (dấu X)
        private void btnClose_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        // 2. Code nút Đăng nhập
        private void btnLogin_Click(object sender, EventArgs e)
        {
            // Giả lập check tài khoản (sau này sẽ kết nối SQL)
            if (txtUser.Text == "admin" && txtPass.Text == "123")
            {
                // 1. Ẩn form Login đi
                this.Hide();

                // 2. Khởi tạo và mở Form QLSV
                // Sửa dòng bị lỗi thành dòng này:
                WinFormsApp1.QLSV mainForm = new WinFormsApp1.QLSV(); 
                mainForm.ShowDialog(); // Dùng ShowDialog để khi tắt QLSV thì chương trình dừng hẳn

                // 3. Khi QLSV đóng lại thì đóng luôn cả ứng dụng
                this.Close();   
            }
            else
            {
                MessageBox.Show("Sai tên đăng nhập hoặc mật khẩu!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // 3. Hiệu ứng Placeholder (Khi click vào thì mất chữ "Username")
        private void txtUser_Click(object sender, EventArgs e)
        {
            if (txtUser.Text == "Tên đăng nhập")
            {
                txtUser.Text = "";
                txtUser.ForeColor = Color.Black;
            }
        }

        private void txtPass_Click(object sender, EventArgs e)
        {
            if (txtPass.Text == "Mật khẩu")
            {
                txtPass.Text = "";
                txtPass.UseSystemPasswordChar = true; // Bắt đầu hiện dấu *
                txtPass.ForeColor = Color.Black;
            }
        }

        // 4. Code để kéo thả cửa sổ khi không có thanh tiêu đề
        public const int WM_NCLBUTTONDOWN = 0xA1;
        public const int HT_CAPTION = 0x2;

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern int SendMessage(IntPtr hWnd, int Msg, int wParam, int lParam);

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        public static extern bool ReleaseCapture();

        private void Login_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                ReleaseCapture();
                SendMessage(Handle, WM_NCLBUTTONDOWN, HT_CAPTION, 0);
            }
        }
    }
}