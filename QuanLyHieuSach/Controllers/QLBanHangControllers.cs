using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using QuanLyHieuSach.Models;
using QuanLyHieuSach.Database;

namespace QuanLyHieuSach.Controllers
{
    public class HoaDonController
    {
        public DataTable GetAllData()
        {
            string sql = @"SELECT h.MaHD, h.NgayBan, k.TenKH, t.HoTen AS TenNV, h.TongTien
                           FROM HoaDonBan h LEFT JOIN KhachHang k ON h.MaKH=k.MaKH
                           LEFT JOIN TaiKhoan t ON h.MaNV=t.MaNV";
            return DBConnection.GetDataTable(sql);
        }

        public DataTable GetChiTiet(string maHD)
        {
            string sql = @"SELECT ct.MaSach, s.TenSach, ct.SoLuong, ct.DonGia, ct.ThanhTien
                           FROM ChiTietHoaDon ct JOIN Sach s ON ct.MaSach=s.MaSach
                           WHERE ct.MaHD=@ma";
            SqlParameter[] pa = { new SqlParameter("@ma", maHD) };
            return DBConnection.GetDataTable(sql, pa);
        }

        public bool CheckMa(string maHD)
        {
            string sql = "SELECT COUNT(*) FROM HoaDonBan WHERE MaHD=@ma";
            SqlParameter[] pa = { new SqlParameter("@ma", maHD) };
            return int.Parse(DBConnection.GetDataTable(sql,pa).Rows[0][0].ToString()) > 0;
        }

        // Lưu hóa đơn + trừ tồn kho
        public bool LuuHoaDon(HoaDon hd, List<ChiTietHoaDon> dsChiTiet)
        {
            if (CheckMa(hd.MaHD)) return false;

            string sqlHD = @"INSERT INTO HoaDonBan (MaHD,NgayBan,MaKH,MaNV,TongTien)
                             VALUES (@ma,@ngay,@kh,@nv,@tt)";
            SqlParameter[] paHD = {
                new SqlParameter("@ma",   hd.MaHD),
                new SqlParameter("@ngay", hd.NgayBan),
                new SqlParameter("@kh",   hd.MaKH),
                new SqlParameter("@nv",   hd.MaNV),
                new SqlParameter("@tt",   hd.TongTien)
            };
            if (DBConnection.ExecuteNonQuery(sqlHD, paHD) == 0) return false;

            foreach (var ct in dsChiTiet)
            {
                string sqlCT = @"INSERT INTO ChiTietHoaDon (MaHD,MaSach,SoLuong,DonGia)
                                 VALUES (@ma,@sach,@sl,@dg)";
                SqlParameter[] paCT = {
                    new SqlParameter("@ma",   ct.MaHD),
                    new SqlParameter("@sach", ct.MaSach),
                    new SqlParameter("@sl",   ct.SoLuong),
                    new SqlParameter("@dg",   ct.DonGia)
                };
                DBConnection.ExecuteNonQuery(sqlCT, paCT);

                // Trừ tồn kho
                string sqlTon = @"UPDATE Sach SET SoLuong=SoLuong-@sl WHERE MaSach=@sach";
                DBConnection.ExecuteNonQuery(sqlTon, new[] {
                    new SqlParameter("@sl",   ct.SoLuong),
                    new SqlParameter("@sach", ct.MaSach)
                });
            }
            return true;
        }
    }

    public class KhachHangController
    {
        public DataTable GetAllData()
            => DBConnection.GetDataTable(
               "SELECT MaKH, TenKH, SDT, DiaChi FROM KhachHang");

        public bool Add(KhachHang kh)
        {
            string sql = @"INSERT INTO KhachHang (TenKH, SDT, DiaChi)
                           VALUES (@ten, @sdt, @dc)";
            SqlParameter[] pa = {
                new SqlParameter("@ten", kh.TenKH),
                new SqlParameter("@sdt", kh.SDT),
                new SqlParameter("@dc",  kh.DiaChi)
            };
            return DBConnection.ExecuteNonQuery(sql, pa) > 0;
        }

        public DataTable GetDanhSachKH()
            => DBConnection.GetDataTable(
               "SELECT MaKH, TenKH FROM KhachHang");
    }
}
