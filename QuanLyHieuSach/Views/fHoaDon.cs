using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;
using QuanLyHieuSach.Database;
using QuanLyHieuSach.Models;
using QuanLyHieuSach.Controllers;

namespace QuanLyHieuSach.Views
{
    public partial class fHoaDon : Form
    {
        private HoaDonController hoaDonController = new HoaDonController();
        private KhachHangController khachHangController = new KhachHangController();
        private List<ChiTietHoaDon> dsChiTietHienTai = new List<ChiTietHoaDon>();
        private string MaNVDangDung;

        public fHoaDon(string maNV = "")
        {
            InitializeComponent();
            MaNVDangDung = maNV;
        }

        private void fHoaDon_Load(object sender, EventArgs e)
        {
            LoadComboBoxKhachHang();
            LoadComboBoxSach();
            InitializeDataGridView();
            LoadDanhSachHoaDon();
            GenerateMaHD();
        }

        private void GenerateMaHD()
        {
            string prefix = "HD" + DateTime.Now.ToString("yyyyMMdd");
            int count = 1;
            string maHD = prefix + count.ToString("D3");

            // Kiểm tra trùng lặp và tăng số thứ tự nếu cần
            while (hoaDonController.CheckMa(maHD))
            {
                count++;
                maHD = prefix + count.ToString("D3");
            }

            txtMaHD.Text = maHD;
            txtMaHD.ReadOnly = true;
        }

        private void LoadComboBoxKhachHang()
        {
            try
            {
                DataTable dt = khachHangController.GetDanhSachKH();
                cbKhachHang.DataSource = dt;
                cbKhachHang.DisplayMember = "TenKH";
                cbKhachHang.ValueMember = "MaKH";
                cbKhachHang.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách khách hàng: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadComboBoxSach()
        {
            try
            {
                string sql = "SELECT MaSach, TenSach, GiaBan, SoLuong FROM Sach";
                DataTable dt = DBConnection.GetDataTable(sql);
                cbSach.DataSource = dt;
                cbSach.DisplayMember = "TenSach";
                cbSach.ValueMember = "MaSach";
                cbSach.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách sách: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadDanhSachHoaDon()
        {
            try
            {
                DataTable dt = hoaDonController.GetAllData();
                DGV_HoaDon.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải danh sách hóa đơn: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btThemKH_Click(object sender, EventArgs e)
        {
            fThemKhachHang formThemKH = new fThemKhachHang();
            if (formThemKH.ShowDialog() == DialogResult.OK)
            {
                LoadComboBoxKhachHang();
            }
        }

        private void btThemSach_Click(object sender, EventArgs e)
        {
            try
            {
                if (cbSach.SelectedIndex < 0)
                {
                    MessageBox.Show("Vui lòng chọn sách!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!int.TryParse(txtSoLuong.Text, out int soLuong) || soLuong <= 0)
                {
                    MessageBox.Show("Số lượng không hợp lệ!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string maSach = cbSach.SelectedValue.ToString();
                DataRow row = ((DataTable)cbSach.DataSource).Rows[cbSach.SelectedIndex];
                string tenSach = row["TenSach"].ToString();
                decimal donGia = Convert.ToDecimal(row["GiaBan"]);
                int tonKho = Convert.ToInt32(row["SoLuong"]);

                if (soLuong > tonKho)
                {
                    MessageBox.Show($"Số lượng không đủ! Tồn kho: {tonKho}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Ensure DataGridView has columns initialized for editing
                if (DGV_ChiTiet.Columns.Count == 0 || !DGV_ChiTiet.Columns.Contains("MaSach"))
                {
                    InitializeDataGridView();
                }

                // Kiểm tra sách đã được thêm hay chưa
                bool exists = false;
                foreach (DataGridViewRow existingRow in DGV_ChiTiet.Rows)
                {
                    if (existingRow.Cells["MaSach"].Value?.ToString() == maSach)
                    {
                        int soLuongCu = Convert.ToInt32(existingRow.Cells["SoLuong"].Value);
                        int soLuongMoi = soLuongCu + soLuong;

                        if (soLuongMoi > tonKho)
                        {
                            MessageBox.Show($"Tổng số lượng vượt quá tồn kho! Tồn kho: {tonKho}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                            return;
                        }

                        existingRow.Cells["SoLuong"].Value = soLuongMoi;
                        existingRow.Cells["ThanhTien"].Value = soLuongMoi * donGia;
                        exists = true;
                        break;
                    }
                }

                if (!exists)
                {
                    DGV_ChiTiet.Rows.Add(maSach, tenSach, soLuong, donGia, soLuong * donGia);
                }

                txtSoLuong.Text = "1";
                cbSach.SelectedIndex = -1;
                TinhTongTien();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi thêm sách: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void TinhTongTien()
        {
            decimal tongTien = 0;
            foreach (DataGridViewRow row in DGV_ChiTiet.Rows)
            {
                if (row.Cells["ThanhTien"].Value != null && decimal.TryParse(row.Cells["ThanhTien"].Value.ToString(), out decimal thanhTien))
                {
                    tongTien += thanhTien;
                }
            }

            decimal giamGia = 0;
            if (decimal.TryParse(txtGiamGia.Text.Replace(",", ""), out giamGia))
            {
                tongTien -= giamGia;
            }

            if (tongTien < 0) tongTien = 0;
            txtTongTien.Text = tongTien.ToString("N0");
            TinhTienThua();
        }

        private void TinhTienThua()
        {
            if (!decimal.TryParse(txtTongTien.Text.Replace(",", ""), out decimal tongTien))
            {
                txtTienThua.Text = "0";
                return;
            }

            if (!decimal.TryParse(txtTienKhachDua.Text.Replace(",", ""), out decimal tienKhachDua))
            {
                txtTienThua.Text = "0";
                return;
            }

            decimal tienThua = tienKhachDua - tongTien;
            txtTienThua.Text = (tienThua >= 0 ? tienThua : 0).ToString("N0");
        }

        private void btLuu_Click(object sender, EventArgs e)
        {
            try
            {
                // Kiểm tra dữ liệu
                if (string.IsNullOrEmpty(txtMaHD.Text.Trim()))
                {
                    MessageBox.Show("Mã hóa đơn trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (cbKhachHang.SelectedIndex < 0)
                {
                    MessageBox.Show("Vui lòng chọn khách hàng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (DGV_ChiTiet.Rows.Count == 0)
                {
                    MessageBox.Show("Vui lòng thêm sách vào hóa đơn!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                if (!decimal.TryParse(txtTienKhachDua.Text.Replace(",", ""), out decimal tienKhachDua) || tienKhachDua <= 0)
                {
                    MessageBox.Show("Vui lòng nhập tiền khách đưa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // Lấy thông tin hóa đơn
                string maHD = txtMaHD.Text.Trim();
                DateTime ngayBan = dtpNgayBan.Value;
                int maKH = Convert.ToInt32(cbKhachHang.SelectedValue);
                string maNV = MaNVDangDung;
                decimal tongTien = 0;
                decimal giamGia = decimal.TryParse(txtGiamGia.Text.Replace(",", ""), out decimal gg) ? gg : 0;

                // Tạo danh sách chi tiết hóa đơn
                List<ChiTietHoaDon> dsChiTiet = new List<ChiTietHoaDon>();
                foreach (DataGridViewRow row in DGV_ChiTiet.Rows)
                {
                    if (row.Cells["MaSach"].Value == null)
                        continue;

                    string maSach = row.Cells["MaSach"].Value.ToString();
                    int soLuong = Convert.ToInt32(row.Cells["SoLuong"].Value);
                    decimal donGia = Convert.ToDecimal(row.Cells["DonGia"].Value);
                    decimal thanhTien = Convert.ToDecimal(row.Cells["ThanhTien"].Value);

                    dsChiTiet.Add(new ChiTietHoaDon(maHD, maSach, soLuong, donGia));
                    tongTien += thanhTien;
                }

                tongTien -= giamGia;
                if (tongTien < 0) tongTien = 0;

                // Tạo hóa đơn
                HoaDon hd = new HoaDon(maHD, ngayBan, maKH, maNV, tongTien);

                // Lưu hóa đơn
                if (hoaDonController.LuuHoaDon(hd, dsChiTiet))
                {
                    MessageBox.Show("Lưu hóa đơn thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    
                    // In hóa đơn
                    if (MessageBox.Show("Bạn có muốn in hóa đơn?", "In hóa đơn", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                    {
                        InHoaDon(maHD, tongTien, tienKhachDua);
                    }
                    
                    ResetForm();
                    LoadDanhSachHoaDon();
                }
                else
                {
                    MessageBox.Show("Lưu hóa đơn thất bại! Mã hóa đơn có thể đã tồn tại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }                   
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu hóa đơn: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void InHoaDon(string maHD, decimal tongTien, decimal tienKhachDua)
        {
            try
            {
                DataTable dt = hoaDonController.GetChiTiet(maHD);
                string tenKH = cbKhachHang.Text;
                decimal tienThua = tienKhachDua - tongTien;

                // Tạo nội dung hóa đơn
                string hoaDonContent = $@"
========== HÓA ĐƠN BÁN SÁCH ==========
Mã HĐ: {maHD}
Ngày: {dtpNgayBan.Value:dd/MM/yyyy}
Khách hàng: {tenKH}
Nhân viên: {MaNVDangDung}
=====================================
";
                foreach (DataRow row in dt.Rows)
                {
                    hoaDonContent += $@"{row["TenSach"],-30}
  SL: {row["SoLuong"]} × {row["DonGia"]:N0} = {row["ThanhTien"]:N0}
";
                }

                hoaDonContent += $@"=====================================
Tổng tiền: {tongTien:N0}
Tiền khách đưa: {tienKhachDua:N0}
Tiền thừa: {tienThua:N0}
=====================================
Cảm ơn quý khách!
";

                // In bằng PrintDialog
                PrintDialog printDialog = new PrintDialog();
                if (printDialog.ShowDialog() == DialogResult.OK)
                {
                    System.Drawing.Printing.PrintDocument printDoc = new System.Drawing.Printing.PrintDocument();
                    printDoc.PrintPage += (sender, e) =>
                    {
                        e.Graphics.DrawString(hoaDonContent, new System.Drawing.Font("Courier New", 10), System.Drawing.Brushes.Black, 10, 10);
                    };
                    printDoc.Print();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi in hóa đơn: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btHuy_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void ResetForm()
        {
            GenerateMaHD();
            dtpNgayBan.Value = DateTime.Now;
            cbKhachHang.SelectedIndex = -1;
            cbSach.SelectedIndex = -1;
            txtSoLuong.Text = "1";
            txtGiamGia.Text = "0";
            txtTienKhachDua.Text = "0";
            txtTongTien.Text = "0";
            txtTienThua.Text = "0";
            DGV_ChiTiet.DataSource = null;
            DGV_ChiTiet.Columns.Clear();
            DGV_ChiTiet.Rows.Clear();
            dsChiTietHienTai.Clear();
            InitializeDataGridView();
        }

        private void InitializeDataGridView()
        {
            // Clear existing columns and rows
            DGV_ChiTiet.Columns.Clear();
            DGV_ChiTiet.Rows.Clear();
            DGV_ChiTiet.DataSource = null;

            // Add columns
            DGV_ChiTiet.Columns.Add("MaSach", "Mã sách");
            DGV_ChiTiet.Columns.Add("TenSach", "Tên sách");
            DGV_ChiTiet.Columns.Add("SoLuong", "Số lượng");
            DGV_ChiTiet.Columns.Add("DonGia", "Đơn giá");
            DGV_ChiTiet.Columns.Add("ThanhTien", "Thành tiền");
        }

        private void DGV_HoaDon_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            try
            {
                DataGridViewRow row = DGV_HoaDon.Rows[e.RowIndex];
                string maHD = row.Cells[0].Value?.ToString();

                if (!string.IsNullOrEmpty(maHD))
                {
                    LoadChiTietHoaDon(maHD);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadChiTietHoaDon(string maHD)
        {
            try
            {
                DataTable dt = hoaDonController.GetChiTiet(maHD);

                // Completely reset the DataGridView
                DGV_ChiTiet.DataSource = null;
                DGV_ChiTiet.Columns.Clear();
                DGV_ChiTiet.Rows.Clear();

                // Bind the data
                DGV_ChiTiet.DataSource = dt;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải chi tiết hóa đơn: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtGiamGia_TextChanged(object sender, EventArgs e)
        {
            TinhTongTien();
        }

        private void txtTienKhachDua_TextChanged(object sender, EventArgs e)
        {
            TinhTienThua();
        }
    }
}
