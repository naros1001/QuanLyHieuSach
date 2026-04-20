using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;
using QuanLyHieuSach.Views;

namespace QuanLyHieuSach
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // 1. Khởi tạo form Đăng nhập
            fLogin loginForm = new fLogin();

            // 2. Mở form Đăng nhập lên và chờ. Nếu form trả về kết quả OK (đăng nhập đúng)
            if (loginForm.ShowDialog() == DialogResult.OK)
            {
                // Lấy cái vai trò vừa lưu ở fLogin
                int quyenHan = loginForm.VaiTro;

                // 3. Khởi chạy form Main và nhét quyền hạn vào cho nó tự xử lý ẩn/hiện
                Application.Run(new fMain(quyenHan));
            }
            else
            {
                // Nếu bấm dấu X tắt form đăng nhập thì thoát luôn app
                Application.Exit();
            }
        }
    }
}