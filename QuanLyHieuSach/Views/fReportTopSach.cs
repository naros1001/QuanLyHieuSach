using QuanLyHieuSach.Controllers;
using System;
using System.Data;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;

namespace QuanLyHieuSach.Views
{
    public partial class fReportTopSach : Form
    {
        ThongKeController controller = new ThongKeController();

        public fReportTopSach()
        {
            InitializeComponent();
        }

        private void fReportTopSach_Load(object sender, EventArgs e)
        {
            VeBieuDoTron();
        }

        private void VeBieuDoTron()
        {
            DataTable dt = controller.LayTopSach();
            chartTopSach.Series[0].Points.Clear();

            // Cài đặt Palette cho màu sắc tươi sáng
            chartTopSach.Palette = ChartColorPalette.BrightPastel;

            foreach (DataRow r in dt.Rows)
            {
                int i = chartTopSach.Series[0].Points.AddXY(r["Tên Sách"], r["Đã Bán"]);

                // Hiển thị: Tên sách và Phần trăm (Ví dụ: Lập trình C#: 27.27%)
                chartTopSach.Series[0].Points[i].Label = "#VALX: #PERCENT";
                chartTopSach.Series[0].Points[i].LegendText = "#VALX";
            }
        }
    }
}