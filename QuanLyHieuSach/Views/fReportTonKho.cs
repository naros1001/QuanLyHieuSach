using System;
using System.Drawing;
using System.Windows.Forms;
using QuanLyHieuSach.Controllers;

namespace QuanLyHieuSach.Views
{
    public partial class fReportTonKho : Form
    {
        ThongKeController controller = new ThongKeController();

        public fReportTonKho()
        {
            InitializeComponent();
        }

        private void fReportTonKho_Load(object sender, EventArgs e)
        {
            // Lấy dữ liệu từ Controller
            dgvTonKho.DataSource = controller.LayTonKho();

            // Logic trang trí: Tô màu đỏ cho hàng có số lượng tồn < 5
            foreach (DataGridViewRow row in dgvTonKho.Rows)
            {
                // Giả sử cột số lượng tồn tên là "Số Lượng Tồn"
                if (row.Cells["Số Lượng Tồn"].Value != null)
                {
                    int ton = Convert.ToInt32(row.Cells["Số Lượng Tồn"].Value);
                    if (ton < 5)
                    {
                        row.DefaultCellStyle.BackColor = Color.LightPink;
                        row.DefaultCellStyle.ForeColor = Color.Red;
                    }
                }
            }
        }
    }
}