namespace QuanLyHieuSach.Models
{
    public class HoaDon
    {
        public string   MaHD     { get; set; }
        public System.DateTime NgayBan  { get; set; }
        public int      MaKH     { get; set; }
        public string   MaNV     { get; set; }
        public decimal  TongTien { get; set; }

        public HoaDon() { }
        public HoaDon(string maHD, System.DateTime ngayBan, int maKH,
                      string maNV, decimal tongTien)
        { MaHD=maHD; NgayBan=ngayBan; MaKH=maKH; MaNV=maNV; TongTien=tongTien; }
    }

    public class ChiTietHoaDon
    {
        public string  MaHD    { get; set; }
        public string  MaSach  { get; set; }
        public int     SoLuong { get; set; }
        public decimal DonGia  { get; set; }
        public decimal ThanhTienHienThi => SoLuong * DonGia;

        public ChiTietHoaDon() { }
        public ChiTietHoaDon(string maHD, string maSach, int soLuong, decimal donGia)
        { MaHD=maHD; MaSach=maSach; SoLuong=soLuong; DonGia=donGia; }
    }

    public class KhachHang
    {
        public int    MaKH   { get; set; }
        public string TenKH  { get; set; }
        public string SDT    { get; set; }
        public string DiaChi { get; set; }

        public KhachHang() { }
        public KhachHang(string tenKH, string sdt, string diaChi)
        { TenKH=tenKH; SDT=sdt; DiaChi=diaChi; }
    }
}
