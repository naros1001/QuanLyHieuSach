using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;
using QuanLyHieuSach.Database; // Khai báo để dùng DBConnection

namespace QuanLyHieuSach.Views
{
    public partial class fLogin : Form
    {
        // Khai báo thuộc tính để Program.cs có thể lấy giá trị sau khi form đóng
        public int VaiTro { get; set; }

        public fLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            string user = txtUser.Text.Trim();
            string pass = txtPass.Text.Trim();

            if (string.IsNullOrEmpty(user) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // ĐÃ SỬA: Đổi bảng 'Users' thành 'TaiKhoan'
            // ĐÃ THÊM: Điều kiện 'TrangThai = 1' để chỉ cho phép tài khoản đang hoạt động đăng nhập
            string sql = "SELECT VaiTro FROM TaiKhoan WHERE TenDangNhap = @user AND MatKhau = @pass AND TrangThai = 1";
            SqlParameter[] p = {
                new SqlParameter("@user", user),
                new SqlParameter("@pass", pass)
            };

            DataTable dt = DBConnection.GetDataTable(sql, p);

            if (dt.Rows.Count > 0)
            {
                // 1. Lưu lại quyền hạn vào biến public
                this.VaiTro = Convert.ToInt32(dt.Rows[0]["VaiTro"]);

                // 2. Gán DialogResult là OK để Program.cs biết là đã đăng nhập đúng
                this.DialogResult = DialogResult.OK;

                // 3. Đóng form đăng nhập lại (Lúc này Program.cs sẽ tự chạy tiếp sang fMain)
                this.Close();
            }
            else
            {
                // ĐÃ SỬA: Cập nhật câu thông báo chi tiết hơn
                MessageBox.Show("Tên đăng nhập, mật khẩu không chính xác hoặc tài khoản đã bị khóa!", "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}