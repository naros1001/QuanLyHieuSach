using System;
using System.Windows.Forms;
using QuanLyHieuSach.Controllers;

namespace QuanLyHieuSach.Views
{
    public partial class fReportLichSuNhapHang : Form
    {
        ThongKeController controller = new ThongKeController();

        public fReportLichSuNhapHang()
        {
            InitializeComponent();
        }

        private void btnXemBaoCao_Click(object sender, EventArgs e)
        {
            // Gọi hàm LayLichSuNhap đã viết trong Controller
            dgvNhapHang.DataSource = controller.LayLichSuNhap(dtpTuNgay.Value, dtpDenNgay.Value);

            // Định dạng cột tiền cho dễ nhìn
            if (dgvNhapHang.Columns.Contains("Tổng Tiền"))
                dgvNhapHang.Columns["Tổng Tiền"].DefaultCellStyle.Format = "N0";
        }
    }
}