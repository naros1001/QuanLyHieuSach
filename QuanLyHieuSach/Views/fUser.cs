using System;
using System.Data;
using System.Windows.Forms;
using System.Data.SqlClient;
using QuanLyHieuSach.Database;

namespace QuanLyHieuSach.Views
{
    public partial class fUser : Form
    {
        public fUser()
        {
            InitializeComponent();
        }

        private void fUser_Load(object sender, EventArgs e)
        {
            LoadData();

            // 1. Đổ dữ liệu mẫu cho ComboBox Vai trò
            if (cboRole.Items.Count == 0)
            {
                cboRole.Items.Add("Admin");
                cboRole.Items.Add("User");
                cboRole.SelectedIndex = 0;
            }

            // 2. MỚI: Đổ dữ liệu mẫu cho ComboBox Trạng Thái
            if (cboTrangThai.Items.Count == 0)
            {
                cboTrangThai.Items.Add("Hoạt động");
                cboTrangThai.Items.Add("Đã khóa");
                cboTrangThai.SelectedIndex = 0; // Mặc định chọn Hoạt động
            }
        }

        // Tải dữ liệu 
        private void LoadData()
        {
            try
            {
                string sql = "SELECT MaNV, HoTen, TenDangNhap, MatKhau, VaiTro, TrangThai FROM TaiKhoan";
                dgvUser.DataSource = DBConnection.GetDataTable(sql);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối: " + ex.Message);
            }
        }

        // Thêm mới 
        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                // Dịch VaiTro và TrangThai từ chữ (ComboBox) sang số (CSDL)
                int roleValue = (cboRole.Text == "Admin" || cboRole.Text == "Quản trị viên") ? 1 : 0;
                int statusValue = (cboTrangThai.Text == "Hoạt động") ? 1 : 0;

                // MỚI: Truyền tham số @trangthai thay vì gán cứng số 1
                string sql = "INSERT INTO TaiKhoan (MaNV, HoTen, TenDangNhap, MatKhau, VaiTro, TrangThai) VALUES (@ma, @ten, @user, @pass, @role, @trangthai)";
                SqlParameter[] p = {
                    new SqlParameter("@ma", txtMaNV.Text.Trim()),
                    new SqlParameter("@ten", txtHoTen.Text),
                    new SqlParameter("@user", txtUsername.Text),
                    new SqlParameter("@pass", txtPassword.Text),
                    new SqlParameter("@role", roleValue),
                    new SqlParameter("@trangthai", statusValue) // Đẩy giá trị trạng thái vào DB
                };

                if (DBConnection.ExecuteNonQuery(sql, p) > 0)
                {
                    MessageBox.Show("Thêm thành công!");
                    LoadData();
                    btnReset_Click(null, null);
                }
            }
            catch (SqlException ex)
            {
                if (ex.Number == 2627)
                {
                    MessageBox.Show("Mã nhân viên này đã tồn tại! Vui lòng nhập mã khác.", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    txtMaNV.Focus();
                }
                else
                {
                    MessageBox.Show("Lỗi cơ sở dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Sửa thông tin
        private void btnEdit_Click(object sender, EventArgs e)
        {
            // Dịch VaiTro và TrangThai từ chữ (ComboBox) sang số (CSDL)
            int roleValue = (cboRole.Text == "Admin" || cboRole.Text == "Quản trị viên") ? 1 : 0;
            int statusValue = (cboTrangThai.Text == "Hoạt động") ? 1 : 0;

            // MỚI: Thêm TrangThai=@trangthai vào câu lệnh UPDATE
            string sql = "UPDATE TaiKhoan SET HoTen=@ten, TenDangNhap=@user, MatKhau=@pass, VaiTro=@role, TrangThai=@trangthai WHERE MaNV=@ma";
            SqlParameter[] p = {
                new SqlParameter("@ten", txtHoTen.Text),
                new SqlParameter("@user", txtUsername.Text),
                new SqlParameter("@pass", txtPassword.Text),
                new SqlParameter("@role", roleValue),
                new SqlParameter("@trangthai", statusValue), // Cập nhật trạng thái
                new SqlParameter("@ma", txtMaNV.Text)
            };

            if (DBConnection.ExecuteNonQuery(sql, p) > 0)
            {
                MessageBox.Show("Cập nhật thành công!");
                LoadData();
            }
        }

        // Xóa
        private void btnDel_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc muốn xóa?", "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                string sql = "DELETE FROM TaiKhoan WHERE MaNV=@ma";
                SqlParameter[] p = { new SqlParameter("@ma", txtMaNV.Text) };

                if (DBConnection.ExecuteNonQuery(sql, p) > 0)
                {
                    MessageBox.Show("Đã xóa!");
                    LoadData();
                    btnReset_Click(null, null);
                }
            }
        }

        // Tìm kiếm
        private void btnSearch_Click(object sender, EventArgs e)
        {
            string sql = "SELECT * FROM TaiKhoan WHERE HoTen LIKE @key OR MaNV LIKE @key";
            SqlParameter[] p = { new SqlParameter("@key", "%" + txtSearch.Text + "%") };
            dgvUser.DataSource = DBConnection.GetDataTable(sql, p);
        }

        // Reset Form
        private void btnReset_Click(object sender, EventArgs e)
        {
            txtMaNV.Clear();
            txtHoTen.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            txtSearch.Clear();
            cboRole.SelectedIndex = 0;
            cboTrangThai.SelectedIndex = 0; // Reset cả trạng thái
            txtMaNV.Focus();
            LoadData();
        }

        // Click vào bảng hiện lên TextBox
        private void dgvUser_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow r = dgvUser.Rows[e.RowIndex];
                txtMaNV.Text = r.Cells["MaNV"].Value.ToString();
                txtHoTen.Text = r.Cells["HoTen"].Value.ToString();
                txtUsername.Text = r.Cells["TenDangNhap"].Value.ToString();
                txtPassword.Text = r.Cells["MatKhau"].Value.ToString();

                // Dịch ngược Vai Trò
                string roleFromDB = r.Cells["VaiTro"].Value.ToString();
                cboRole.Text = (roleFromDB == "1") ? "Admin" : "User";

                // MỚI: Dịch ngược Trạng Thái từ CSDL lên ComboBox
                string statusFromDB = r.Cells["TrangThai"].Value.ToString();
                cboTrangThai.Text = (statusFromDB == "1" || statusFromDB.ToLower() == "true") ? "Hoạt động" : "Đã khóa";
            }
        }
    }
}