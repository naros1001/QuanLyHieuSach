using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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

        // Sự kiện khi form vừa load lên
        private void fMain_Load(object sender, EventArgs e)
        {
            PhanQuyen();
        }

        // Logic ẩn/hiện chức năng theo yêu cầu đặc tả (Vai trò)
        private void PhanQuyen()
        {
            if (vaiTroHienTai == 0) // Nếu là Nhân viên
            {
                // Ẩn 2 menu không thuộc thẩm quyền
                menuQLNguoiDung.Visible = false;
                menuQLNhapHang.Visible = false;
            }
            // Nếu là Admin (vaiTroHienTai == 1) thì giữ nguyên mặc định hiển thị tất cả
        }

        // Hàm tiện ích: Tránh việc click nhiều lần mở ra hàng loạt form giống nhau
        private void OpenChildForm(Form childForm)
        {
            foreach (Form f in this.MdiChildren)
            {
                // Nếu form đã mở rồi thì chỉ đưa nó lên trên cùng
                if (f.Name == childForm.Name)
                {
                    f.Activate();
                    return;
                }
            }
            // Nếu chưa mở thì set MdiParent và mở lên
            childForm.MdiParent = this;
            childForm.Show();
        }

        // ================= CÁC SỰ KIỆN CLICK MENU HỆ THỐNG =================

        private void menuDangXuat_Click(object sender, EventArgs e)
        {
            // Khởi động lại toàn bộ ứng dụng, tự động quay về form fLogin
            Application.Restart();
        }

        private void menuThoat_Click(object sender, EventArgs e)
        {
            DialogResult tl = MessageBox.Show("Bạn có chắc chắn muốn thoát phần mềm?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (tl == DialogResult.Yes)
            {
                Application.Exit(); // Tắt hoàn toàn chương trình
            }
        }

        // ================= CÁC SỰ KIỆN CLICK MENU CHỨC NĂNG =================

        private void menuQLNguoiDung_Click(object sender, EventArgs e)
        {
            // Khi Nguyễn Quý Dương hoặc các bạn khác làm xong fTaiKhoan thì bỏ dấu // ở dưới
            // OpenChildForm(new fTaiKhoan());
        }

        private void menuQLSach_Click(object sender, EventArgs e)
        {
            // OpenChildForm(new fSach());
        }

        private void menuQLNhapHang_Click(object sender, EventArgs e)
        {
            // OpenChildForm(new fNhapHang());
        }

        private void menuQLBanHang_Click(object sender, EventArgs e)
        {
            // OpenChildForm(new fBanHang());
        }

        private void menuThongKe_Click(object sender, EventArgs e)
        {
            // OpenChildForm(new fThongKe());
        }
    }
}
