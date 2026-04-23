using System;
using System.Windows.Forms;

namespace QuanLyHieuSach.Views
{
    public partial class fMain : Form
    {
        private int vaiTroHienTai;

        public fMain(int vaiTro)
        {
            InitializeComponent();
            this.vaiTroHienTai = vaiTro;
        }

        private void fMain_Load(object sender, EventArgs e)
        {
            PhanQuyen();

            // Nếu Designer chưa gán, gán thêm các sự kiện bằng tên không dấu (dự phòng)
            if (this.sảnPhẩmBánChạyToolStripMenuItem != null && !this.sảnPhẩmBánChạyToolStripMenuItem.HasDropDownItems)
                this.sảnPhẩmBánChạyToolStripMenuItem.Click += SanPhamBanChay_Click;

            if (this.tồnKhoToolStripMenuItem != null)
                this.tồnKhoToolStripMenuItem.Click += TonKho_Click;

            if (this.lịchSửVàChiPhíNhậpHàngToolStripMenuItem != null)
                this.lịchSửVàChiPhíNhậpHàngToolStripMenuItem.Click += LichSuNhap_Click;
        }

        private void PhanQuyen()
        {
            if (vaiTroHienTai == 0) // Nhân viên
            {
                menuQLNguoiDung.Visible = false;
                menuQLNhapHang.Visible = false;
            }
        }

        private void OpenChildForm(Form childForm)
        {
            foreach (Form f in this.MdiChildren)
            {
                if (f.Name == childForm.Name)
                {
                    f.Activate();
                    return;
                }
            }
            childForm.MdiParent = this;
            childForm.Show();
        }

        // Event handlers mở các Form báo cáo (không dấu)
        private void SanPhamBanChay_Click(object sender, EventArgs e)
        {
            OpenChildForm(new fReportTopSach());
        }

        private void TonKho_Click(object sender, EventArgs e)
        {
            OpenChildForm(new fReportTonKho());
        }

        private void LichSuNhap_Click(object sender, EventArgs e)
        {
            OpenChildForm(new fReportLichSuNhapHang());
        }

        private void doanhThuVàLợiNhuậnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenChildForm(new fReportDoanhThu());
        }

        // Wrapper methods matching Designer-assigned names (có dấu) — chuyển tiếp vào handlers không dấu
        private void sảnPhẩmBánChạyToolStripMenuItem_Click(object sender, EventArgs e) => SanPhamBanChay_Click(sender, e);
        private void tồnKhoToolStripMenuItem_Click(object sender, EventArgs e) => TonKho_Click(sender, e);
        private void lịchSửVàChiPhíNhậpHàngToolStripMenuItem_Click(object sender, EventArgs e) => LichSuNhap_Click(sender, e);

        // Các menu khác
        private void menuDangXuat_Click(object sender, EventArgs e) => Application.Restart();

        private void menuThoat_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có chắc chắn muốn thoát phần mềm?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
                Application.Exit();
        }

        private void menuQLNguoiDung_Click(object sender, EventArgs e) => OpenChildForm(new fUser());
        private void menuQLSach_Click(object sender, EventArgs e) { /* OpenChildForm(new fSach()); */ }
        private void menuQLNhapHang_Click(object sender, EventArgs e) { /* OpenChildForm(new fNhapHang()); */ }
        private void menuQLBanHang_Click(object sender, EventArgs e) { /* OpenChildForm(new fBanHang()); */ }
        private void menuThongKe_Click(object sender, EventArgs e) { /* optional */ }
    }
}
