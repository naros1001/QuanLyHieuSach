namespace QuanLyHieuSach.Views
{
    partial class fMain
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.menuHeThong = new System.Windows.Forms.ToolStripMenuItem();
            this.menuDangXuat = new System.Windows.Forms.ToolStripMenuItem();
            this.menuThoat = new System.Windows.Forms.ToolStripMenuItem();
            this.menuQLNguoiDung = new System.Windows.Forms.ToolStripMenuItem();
            this.menuQLSach = new System.Windows.Forms.ToolStripMenuItem();
            this.menuQLNhapHang = new System.Windows.Forms.ToolStripMenuItem();
            this.menuQLBanHang = new System.Windows.Forms.ToolStripMenuItem();
            this.menuThongKe = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.GripMargin = new System.Windows.Forms.Padding(2, 2, 0, 2);
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuHeThong,
            this.menuQLNguoiDung,
            this.menuQLSach,
            this.menuQLNhapHang,
            this.menuQLBanHang,
            this.menuThongKe});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(9, 3, 0, 3);
            this.menuStrip1.Size = new System.Drawing.Size(1858, 44);
            this.menuStrip1.TabIndex = 1;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // menuHeThong
            // 
            this.menuHeThong.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.menuDangXuat,
            this.menuThoat});
            this.menuHeThong.Name = "menuHeThong";
            this.menuHeThong.Size = new System.Drawing.Size(135, 36);
            this.menuHeThong.Text = "Hệ thống";
            // 
            // menuDangXuat
            // 
            this.menuDangXuat.Name = "menuDangXuat";
            this.menuDangXuat.Size = new System.Drawing.Size(359, 44);
            this.menuDangXuat.Text = "Đăng xuất";
            this.menuDangXuat.Click += new System.EventHandler(this.menuDangXuat_Click);
            // 
            // menuThoat
            // 
            this.menuThoat.Name = "menuThoat";
            this.menuThoat.Size = new System.Drawing.Size(359, 44);
            this.menuThoat.Text = "Thoát";
            this.menuThoat.Click += new System.EventHandler(this.menuThoat_Click);
            // 
            // menuQLNguoiDung
            // 
            this.menuQLNguoiDung.Name = "menuQLNguoiDung";
            this.menuQLNguoiDung.Size = new System.Drawing.Size(199, 36);
            this.menuQLNguoiDung.Text = "QL Người dùng";
            this.menuQLNguoiDung.Click += new System.EventHandler(this.menuQLNguoiDung_Click);
            // 
            // menuQLSach
            // 
            this.menuQLSach.Name = "menuQLSach";
            this.menuQLSach.Size = new System.Drawing.Size(120, 36);
            this.menuQLSach.Text = "QL Sách";
            this.menuQLSach.Click += new System.EventHandler(this.menuQLSach_Click);
            // 
            // menuQLNhapHang
            // 
            this.menuQLNhapHang.Name = "menuQLNhapHang";
            this.menuQLNhapHang.Size = new System.Drawing.Size(189, 36);
            this.menuQLNhapHang.Text = "QL Nhập hàng";
            this.menuQLNhapHang.Click += new System.EventHandler(this.menuQLNhapHang_Click);
            // 
            // menuQLBanHang
            // 
            this.menuQLBanHang.Name = "menuQLBanHang";
            this.menuQLBanHang.Size = new System.Drawing.Size(171, 36);
            this.menuQLBanHang.Text = "QL Bán hàng";
            this.menuQLBanHang.Click += new System.EventHandler(this.menuQLBanHang_Click);
            // 
            // menuThongKe
            // 
            this.menuThongKe.Name = "menuThongKe";
            this.menuThongKe.Size = new System.Drawing.Size(226, 36);
            this.menuThongKe.Text = "Thống kê Báo cáo";
            this.menuThongKe.Click += new System.EventHandler(this.menuThongKe_Click);
            // 
            // fMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1858, 1037);
            this.Controls.Add(this.menuStrip1);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.Name = "fMain";
            this.Text = "fMain";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.Load += new System.EventHandler(this.fMain_Load);
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem menuHeThong;
        private System.Windows.Forms.ToolStripMenuItem menuDangXuat;
        private System.Windows.Forms.ToolStripMenuItem menuThoat;
        private System.Windows.Forms.ToolStripMenuItem menuQLNguoiDung;
        private System.Windows.Forms.ToolStripMenuItem menuQLSach;
        private System.Windows.Forms.ToolStripMenuItem menuQLNhapHang;
        private System.Windows.Forms.ToolStripMenuItem menuQLBanHang;
        private System.Windows.Forms.ToolStripMenuItem menuThongKe;
    }
}