using System;
using System.Data;
using System.Data.SqlClient;
using QuanLyHieuSach.Database;

namespace QuanLyHieuSach.Models
{
    public class ThongKeModel
    {
        // 1. Thống kê doanh thu theo ngày (Hàm cũ - Giữ nguyên cho các trang khác)
        public DataTable ThongKeDoanhThu(DateTime tuNgay, DateTime denNgay)
        {
            string sql = @"SELECT CAST(NgayBan AS DATE) AS [Ngày], 
                          COUNT(MaHD) AS [Số Đơn], 
                          SUM(TongTien) AS [Doanh Thu]
                          FROM HoaDonBan 
                          WHERE TrangThai = 1 AND CAST(NgayBan AS DATE) BETWEEN @tu AND @den
                          GROUP BY CAST(NgayBan AS DATE)
                          ORDER BY CAST(NgayBan AS DATE)";

            SqlParameter[] p = {
                new SqlParameter("@tu", SqlDbType.Date) { Value = tuNgay.Date },
                new SqlParameter("@den", SqlDbType.Date) { Value = denNgay.Date }
            };
            return DBConnection.GetDataTable(sql, p);
        }

        // 2. Thống kê Top 10 sách bán chạy
        public DataTable TopSachBanChay()
        {
            string sql = @"SELECT TOP 10 s.TenSach AS [Tên Sách], SUM(ct.SoLuong) AS [Đã Bán]
                          FROM ChiTietHoaDon ct
                          JOIN Sach s ON ct.MaSach = s.MaSach
                          GROUP BY s.TenSach
                          ORDER BY [Đã Bán] DESC";
            return DBConnection.GetDataTable(sql);
        }

        // 3. MỚI: Thống kê Doanh thu và Lợi nhuận (Dùng cho biểu đồ chuyên sâu)
        public DataTable ThongKeDoanhThuVaLoiNhuan(DateTime tuNgay, DateTime denNgay)
        {
            string sql = @"SELECT 
                        CAST(hd.NgayBan AS DATE) AS [Ngày],
                        SUM(hd.TongTien) AS [Doanh Thu],
                        SUM(ct.SoLuong * s.GiaNhap) AS [Giá Vốn],
                        SUM(hd.TongTien) - SUM(ct.SoLuong * s.GiaNhap) AS [Lợi Nhuận]
                    FROM HoaDonBan hd
                    JOIN ChiTietHoaDon ct ON hd.MaHD = ct.MaHD
                    JOIN Sach s ON ct.MaSach = s.MaSach
                    WHERE hd.TrangThai = 1 AND CAST(hd.NgayBan AS DATE) BETWEEN @tu AND @den
                    GROUP BY CAST(hd.NgayBan AS DATE)
                    ORDER BY [Ngày]";

            SqlParameter[] p = {
                new SqlParameter("@tu", SqlDbType.Date) { Value = tuNgay.Date },
                new SqlParameter("@den", SqlDbType.Date) { Value = denNgay.Date }
            };

            return DBConnection.GetDataTable(sql, p);
        }

        // 4. FIX LỖI CS1061: Lấy lịch sử nhập hàng theo khoảng thời gian
        public DataTable LayLichSuNhap(DateTime tuNgay, DateTime denNgay)
        {
            // Lưu ý: Đã đổi ct.DonGia thành ct.GiaNhap để khớp với Database của bạn
            string sql = @"SELECT CAST(pn.NgayNhap AS DATE) AS [Ngày],
                                  pn.MaPN AS [Mã Phiếu],
                                  s.TenSach AS [Tên Sách],
                                  ct.SoLuong AS [Số Lượng],
                                  ct.GiaNhap AS [Giá Nhập],
                                  (ct.SoLuong * ct.GiaNhap) AS [Tổng Tiền]
                           FROM PhieuNhap pn
                           JOIN ChiTietPhieuNhap ct ON pn.MaPN = ct.MaPN
                           JOIN Sach s ON ct.MaSach = s.MaSach
                           WHERE CAST(pn.NgayNhap AS DATE) BETWEEN @tu AND @den
                           ORDER BY pn.NgayNhap";

            SqlParameter[] p = {
                new SqlParameter("@tu", SqlDbType.Date) { Value = tuNgay.Date },
                new SqlParameter("@den", SqlDbType.Date) { Value = denNgay.Date }
            };

            return DBConnection.GetDataTable(sql, p);
        }

        // 5. Lấy tồn kho (Tự động dò cột)
        public DataTable LayTonKho()
        {
            try
            {
                string[] candidates = { "SoLuongTon", "SoLuong", "TonKho", "SoLuongConLai", "SLTon", "Ton" };
                string foundColumn = null;
                foreach (var cand in candidates)
                {
                    string checkSql = @"SELECT COLUMN_NAME FROM INFORMATION_SCHEMA.COLUMNS 
                                        WHERE TABLE_NAME = 'Sach' AND COLUMN_NAME = @col";
                    var paCheck = new SqlParameter[] { new SqlParameter("@col", SqlDbType.NVarChar) { Value = cand } };
                    DataTable dtCheck = DBConnection.GetDataTable(checkSql, paCheck);
                    if (dtCheck != null && dtCheck.Rows.Count > 0) { foundColumn = cand; break; }
                }

                if (!string.IsNullOrEmpty(foundColumn))
                {
                    string sql = $@"SELECT s.MaSach, s.TenSach, ISNULL(s.[{foundColumn}], 0) AS [Số Lượng Tồn]
                                    FROM Sach s ORDER BY s.TenSach";
                    return DBConnection.GetDataTable(sql);
                }
                else
                {
                    string sql = @"SELECT s.MaSach, s.TenSach FROM Sach s ORDER BY s.TenSach";
                    DataTable dt = DBConnection.GetDataTable(sql);
                    if (dt != null)
                    {
                        if (!dt.Columns.Contains("Số Lượng Tồn")) dt.Columns.Add("Số Lượng Tồn", typeof(int));
                        foreach (DataRow r in dt.Rows) r["Số Lượng Tồn"] = 0;
                    }
                    return dt;
                }
            }
            catch { return new DataTable(); }
        }
    }
}