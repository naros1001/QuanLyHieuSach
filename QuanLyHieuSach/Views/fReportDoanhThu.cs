using QuanLyHieuSach.Controllers;
using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace QuanLyHieuSach.Views
{
    public partial class fReportDoanhThu : Form
    {
        // FIX 1: Bạn đã khai báo 'controller' nhưng bên dưới lại gọi 'model'
        ThongKeController controller = new ThongKeController();

        public fReportDoanhThu()
        {
            InitializeComponent();
        }

        private void btnXemBaoCao_Click(object sender, EventArgs e)
        {
            DataTable dt = controller.LayDoanhThuVaLoiNhuan(dtpTuNgay.Value, dtpDenNgay.Value);

            decimal tongDT = 0;
            decimal tongLN = 0;

            // Xóa dữ liệu cũ trên biểu đồ
            chartDoanhThu.Series["Doanh Thu"].Points.Clear();
            chartDoanhThu.Series["Lợi Nhuận"].Points.Clear();

            foreach (DataRow r in dt.Rows)
            {
                string ngay = Convert.ToDateTime(r["Ngày"]).ToString("dd/MM");
                decimal doanhThu = Convert.ToDecimal(r["Doanh Thu"]);
                decimal loiNhuan = Convert.ToDecimal(r["Lợi Nhuận"]);

                // Thêm điểm vào biểu đồ
                chartDoanhThu.Series["Doanh Thu"].Points.AddXY(ngay, doanhThu);
                chartDoanhThu.Series["Lợi Nhuận"].Points.AddXY(ngay, loiNhuan);

                // Cộng dồn tổng
                tongDT += doanhThu;
                tongLN += loiNhuan;
            }

            // Hiển thị lên giao diện theo yêu cầu trái/phải
            lblTongTien.Text = string.Format("Tổng lợi nhuận: {0:N0} VNĐ", tongLN); // Bên trái
            lblTongDoanhThu.Text = string.Format("Tổng doanh thu: {0:N0} VNĐ", tongDT); // Bên phải
        }
        // FIX 4: Đảm bảo tên hàm Load này trùng khớp với file Designer (dòng 116)
        private void fReportDoanhThu_Load(object sender, EventArgs e)
        {
            dtpTuNgay.Value = DateTime.Now.AddDays(-7);
            dtpDenNgay.Value = DateTime.Now;
        }

        private void fReportDoanhThu_Load_1(object sender, EventArgs e)
        {

        }
    }
}