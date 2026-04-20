using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Data.SqlClient;
using QuanLyHieuSach.Database;

namespace QuanLyHieuSach.Views
{
    public partial class fLogin : Form
    {
        // Tạo một biến public để lưu Quyền, lát nữa Program.cs sẽ lấy biến này truyền cho fMain
        public int VaiTro { get; private set; }

        public fLogin()
        {
            InitializeComponent();
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string user = txtTenDangNhap.Text.Trim();
            string pass = txtMatKhau.Text.Trim();

            // 1. Kiểm tra rỗng
            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tên đăng nhập và mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 2. Truy vấn vào Database kiểm tra tài khoản
            string sql = "SELECT VaiTro FROM TaiKhoan WHERE TenDangNhap = @user AND MatKhau = @pass";
            SqlParameter[] pa = {
                new SqlParameter("@user", user),
                new SqlParameter("@pass", pass)
            };

            // Dùng class DBConnection tĩnh để lấy dữ liệu
            DataTable dt = DBConnection.GetDataTable(sql, pa);

            // 3. Xử lý kết quả
            if (dt.Rows.Count > 0)
            {
                // Đăng nhập thành công -> Lấy vai trò (1 là Admin, 0 là Nhân viên)
                VaiTro = Convert.ToInt32(dt.Rows[0]["VaiTro"]);

                // Gửi tín hiệu OK ra hệ thống và đóng form đăng nhập lại
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            else
            {
                // Đăng nhập thất bại
                MessageBox.Show("Tên đăng nhập hoặc mật khẩu không chính xác!", "Lỗi đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Tùy chọn: Nút Thoát trên màn hình đăng nhập
        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
