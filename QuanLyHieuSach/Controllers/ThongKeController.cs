using System;
using System.Data;
using QuanLyHieuSach.Models; // Đảm bảo namespace này đúng với file ThongKeModel.cs

namespace QuanLyHieuSach.Controllers
{
    public class ThongKeController
    {
        // Khai báo đối tượng model để Controller có thể gọi dữ liệu từ DB
        ThongKeModel model = new ThongKeModel();

        public DataTable LayDoanhThu(DateTime tu, DateTime den)
        {
            return model.ThongKeDoanhThu(tu, den);
        }

        // Hàm này dùng để vẽ biểu đồ cột đôi (Doanh thu & Lợi nhuận)
        public DataTable LayDoanhThuVaLoiNhuan(DateTime tu, DateTime den)
        {
            // LƯU Ý: Phải chắc chắn trong file ThongKeModel.cs đã có hàm này
            return model.ThongKeDoanhThuVaLoiNhuan(tu, den);
        }

        public DataTable LayTopSach()
        {
            return model.TopSachBanChay();
        }

        public DataTable LayLichSuNhap(DateTime tu, DateTime den)
        {
            // LƯU Ý: Nếu Model báo lỗi đỏ ở đây, hãy vào file ThongKeModel.cs 
            // kiểm tra xem tên hàm có đúng là LayLichSuNhap không.
            return model.LayLichSuNhap(tu, den);
        }

        public DataTable LayTonKho()
        {
            return model.LayTonKho();
        }
    }
}