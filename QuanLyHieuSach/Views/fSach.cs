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
    public partial class fSach : Form
    {
        public fSach()
        {
            InitializeComponent();
        }

        private void fSach_Load(object sender, EventArgs e)
        {
            LoadData();
        }

        // --- 1. TẢI DỮ LIỆU LÊN BẢNG ---
        private void LoadData()
        {
            // Chỉ hiển thị các sách đang bán (TrangThai = 1)
            string sql = "SELECT MaSach, TenSach, TheLoai, NamXB, GiaNhap, GiaBan, SoLuong FROM Sach WHERE TrangThai = 1";
            dgvSach.DataSource = DBConnection.GetDataTable(sql);

            // Format tiêu đề cột cho đẹp mắt
            if (dgvSach.Columns.Count > 0)
            {
                dgvSach.Columns["MaSach"].HeaderText = "Mã Sách";
                dgvSach.Columns["TenSach"].HeaderText = "Tên Sách";
                dgvSach.Columns["TheLoai"].HeaderText = "Thể Loại";
                dgvSach.Columns["NamXB"].HeaderText = "Năm XB";
                dgvSach.Columns["GiaNhap"].HeaderText = "Giá Nhập";
                dgvSach.Columns["GiaBan"].HeaderText = "Giá Bán";
                dgvSach.Columns["SoLuong"].HeaderText = "Số Lượng";
            }
        }

        // --- 2. CLICK VÀO LƯỚI HIỂN THỊ LÊN TEXTBOX ---
        private void dgvSach_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvSach.Rows[e.RowIndex];
                txtMaSach.Text = row.Cells["MaSach"].Value.ToString();
                txtTenSach.Text = row.Cells["TenSach"].Value.ToString();
                txtTheLoai.Text = row.Cells["TheLoai"].Value.ToString();
                txtNamXB.Text = row.Cells["NamXB"].Value.ToString();
                txtGiaNhap.Text = (Convert.ToDecimal(row.Cells["GiaNhap"].Value)).ToString("0.##");
                txtGiaBan.Text = (Convert.ToDecimal(row.Cells["GiaBan"].Value)).ToString("0.##");
                txtSoLuong.Text = row.Cells["SoLuong"].Value.ToString();

                txtMaSach.ReadOnly = true; // Khóa mã sách không cho sửa để tránh lỗi DB
            }
        }

        // --- 3. CÁC NÚT THÊM - SỬA - XÓA - RESET ---
        private void btnThem_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            string sql = "INSERT INTO Sach (MaSach, TenSach, TheLoai, NamXB, GiaNhap, GiaBan, SoLuong, TrangThai) " +
                         "VALUES (@ma, @ten, @tl, @nam, @gn, @gb, @sl, 1)";

            if (ExecuteCommand(sql) > 0)
            {
                MessageBox.Show("Thêm sách mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
                btnReset_Click(sender, e);
            }
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            string sql = "UPDATE Sach SET TenSach=@ten, TheLoai=@tl, NamXB=@nam, GiaNhap=@gn, GiaBan=@gb, SoLuong=@sl WHERE MaSach=@ma";

            if (ExecuteCommand(sql) > 0)
            {
                MessageBox.Show("Cập nhật thông tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                LoadData();
            }
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtMaSach.Text))
            {
                MessageBox.Show("Vui lòng chọn sách cần xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show("Bạn có chắc chắn muốn ngừng kinh doanh đầu sách này?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                // Xóa ảo: Chỉ đổi TrangThai = 0 để không làm hỏng lịch sử hóa đơn
                string sql = "UPDATE Sach SET TrangThai = 0 WHERE MaSach = @ma";
                SqlParameter[] pa = { new SqlParameter("@ma", txtMaSach.Text) };

                DBConnection.ExecuteNonQuery(sql, pa);
                LoadData();
                btnReset_Click(sender, e);
            }
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            txtMaSach.ReadOnly = false;
            txtMaSach.Clear();
            txtTenSach.Clear();
            txtTheLoai.Clear();
            txtNamXB.Clear();
            txtGiaNhap.Clear();
            txtGiaBan.Clear();
            txtSoLuong.Clear();
            txtTimKiem.Clear();
            txtMaSach.Focus();
            LoadData(); // Load lại toàn bộ bảng trong trường hợp đang tìm kiếm
        }

        // --- 4. TÌM KIẾM THEO NÚT BẤM VÀ PHÍM ENTER ---
        private void ThucHienTimKiem()
        {
            string keyword = txtTimKiem.Text.Trim();
            string sql = "SELECT MaSach, TenSach, TheLoai, NamXB, GiaNhap, GiaBan, SoLuong FROM Sach " +
                         "WHERE TrangThai = 1 AND (TenSach LIKE @key OR MaSach LIKE @key OR TheLoai LIKE @key)";
            SqlParameter[] pa = { new SqlParameter("@key", "%" + keyword + "%") };

            dgvSach.DataSource = DBConnection.GetDataTable(sql, pa);
        }
        private void btnTimKiem_Click(object sender, EventArgs e)
        {
            ThucHienTimKiem();
        }

        private void txtTimKiem_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                ThucHienTimKiem();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }
        private void txtTimKiem_TextChanged(object sender, EventArgs e)
        {
            ThucHienTimKiem();
        }

        // --- 5. CÁC HÀM HỖ TRỢ XỬ LÝ DỮ LIỆU ---
        private int ExecuteCommand(string sql)
        {
            SqlParameter[] pa = {
                new SqlParameter("@ma", txtMaSach.Text.Trim()),
                new SqlParameter("@ten", txtTenSach.Text.Trim()),
                new SqlParameter("@tl", txtTheLoai.Text.Trim()),
                new SqlParameter("@nam", txtNamXB.Text.Trim()),
                new SqlParameter("@gn", txtGiaNhap.Text.Trim()),
                new SqlParameter("@gb", txtGiaBan.Text.Trim()),
                new SqlParameter("@sl", txtSoLuong.Text.Trim())
            };
            return DBConnection.ExecuteNonQuery(sql, pa);
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtMaSach.Text) || string.IsNullOrWhiteSpace(txtTenSach.Text))
            {
                MessageBox.Show("Mã và Tên sách không được để trống!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!int.TryParse(txtNamXB.Text, out _) ||
                !decimal.TryParse(txtGiaNhap.Text, out _) ||
                !decimal.TryParse(txtGiaBan.Text, out _) ||
                !int.TryParse(txtSoLuong.Text, out _))
            {
                MessageBox.Show("Năm XB, Giá và Số lượng phải là số hợp lệ!", "Lỗi nhập liệu", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }
    }
}