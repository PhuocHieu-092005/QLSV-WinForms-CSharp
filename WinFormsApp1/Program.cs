using System;
using System.Windows.Forms;
using QLSV; // Thêm dòng này

namespace WinFormsApp1
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();
            Application.Run(new Login()); // Đảm bảo `Login` tồn tại trong namespace QLSV
        }
    }
}