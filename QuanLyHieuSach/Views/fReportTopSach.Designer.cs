namespace QuanLyHieuSach.Views
{
    partial class fReportTopSach
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.DataGridView dgvTopSach;
        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartTopSach;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.lblHeader = new System.Windows.Forms.Label();
            this.dgvTopSach = new System.Windows.Forms.DataGridView();
            this.chartTopSach = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopSach)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartTopSach)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlTop (Thanh tiêu đề phía trên)
            // 
            this.pnlTop.BackColor = System.Drawing.Color.SteelBlue;
            this.pnlTop.Controls.Add(this.lblHeader);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(984, 70);
            this.pnlTop.TabIndex = 1;
            // 
            // lblHeader
            // 
            this.lblHeader.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 20F, System.Drawing.FontStyle.Bold); // Tăng cỡ chữ tiêu đề
            this.lblHeader.ForeColor = System.Drawing.Color.White;
            this.lblHeader.Location = new System.Drawing.Point(0, 0);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(984, 70);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "TOP 10 SÁCH BÁN CHẠY NHẤT";
            this.lblHeader.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // dgvTopSach (Tạm thời để Dock.Fill nếu muốn xem bảng)
            // 
            this.dgvTopSach.AllowUserToAddRows = false;
            this.dgvTopSach.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTopSach.BackgroundColor = System.Drawing.Color.White;
            this.dgvTopSach.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvTopSach.ColumnHeadersHeight = 35;
            this.dgvTopSach.Location = new System.Drawing.Point(0, 70);
            this.dgvTopSach.Name = "dgvTopSach";
            this.dgvTopSach.ReadOnly = true;
            this.dgvTopSach.RowHeadersVisible = false;
            this.dgvTopSach.RowTemplate.Height = 30;
            this.dgvTopSach.Size = new System.Drawing.Size(400, 430); // Thu nhỏ lại để nhường chỗ cho Chart
            this.dgvTopSach.TabIndex = 0;
            this.dgvTopSach.Visible = false; // Ẩn đi nếu chỉ muốn hiện biểu đồ
            // 
            // chartTopSach (CẤU HÌNH BIỂU ĐỒ TRÒN)
            // 
            chartArea1.Area3DStyle.Enable3D = true; // BẬT CHẾ ĐỘ 3D
            chartArea1.Name = "ChartArea1";
            this.chartTopSach.ChartAreas.Add(chartArea1);
            this.chartTopSach.Dock = System.Windows.Forms.DockStyle.Fill; // Lấp đầy vùng trống bên dưới header
            legend1.Font = new System.Drawing.Font("Segoe UI", 12F); // PHÓNG TO CHỮ CHÚ THÍCH
            legend1.Name = "Legend1";
            this.chartTopSach.Legends.Add(legend1);
            this.chartTopSach.Location = new System.Drawing.Point(0, 70);
            this.chartTopSach.Name = "chartTopSach";
            series1.ChartArea = "ChartArea1";
            series1.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Pie;
            series1.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold); // PHÓNG TO CHỮ TRÊN MIẾNG BÁNH
            series1.Legend = "Legend1";
            series1.Name = "Sách";
            series1.IsValueShownAsLabel = true;
            this.chartTopSach.Series.Add(series1);
            this.chartTopSach.Size = new System.Drawing.Size(984, 491);
            this.chartTopSach.TabIndex = 2;
            this.chartTopSach.Text = "chartTopSach";
            // 
            // fReportTopSach
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(984, 561); // Tăng kích thước form để nhìn rộng hơn
            this.Controls.Add(this.chartTopSach);
            this.Controls.Add(this.dgvTopSach);
            this.Controls.Add(this.pnlTop);
            this.Name = "fReportTopSach";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Báo Cáo Sản Phẩm Bán Chạy";
            this.Load += new System.EventHandler(this.fReportTopSach_Load);
            this.pnlTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTopSach)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chartTopSach)).EndInit();
            this.ResumeLayout(false);
        }
    }
}