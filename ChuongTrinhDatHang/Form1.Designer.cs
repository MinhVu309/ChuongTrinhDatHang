namespace ChuongTrinhDatHang
{
    partial class Form1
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
            this.lblFormDatHang = new System.Windows.Forms.Label();
            this.lblKhachHang = new System.Windows.Forms.Label();
            this.lblDienThoai = new System.Windows.Forms.Label();
            this.lblDanhSachSanPham = new System.Windows.Forms.Label();
            this.lblThanhToan = new System.Windows.Forms.Label();
            this.txtKhachHang = new System.Windows.Forms.TextBox();
            this.txtDienThoai = new System.Windows.Forms.TextBox();
            this.lstSanPham = new System.Windows.Forms.ListBox();
            this.cboThanhToan = new System.Windows.Forms.ComboBox();
            this.btnDatHang = new System.Windows.Forms.Button();
            this.txtThongTinDonHang = new System.Windows.Forms.RichTextBox();
            this.lblThongtinDonHang = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblFormDatHang
            // 
            this.lblFormDatHang.Font = new System.Drawing.Font("Microsoft Sans Serif", 19.875F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFormDatHang.Location = new System.Drawing.Point(41, 25);
            this.lblFormDatHang.Name = "lblFormDatHang";
            this.lblFormDatHang.Size = new System.Drawing.Size(432, 77);
            this.lblFormDatHang.TabIndex = 0;
            this.lblFormDatHang.Text = "Form Đặt Hàng";
            // 
            // lblKhachHang
            // 
            this.lblKhachHang.AutoSize = true;
            this.lblKhachHang.Location = new System.Drawing.Point(47, 128);
            this.lblKhachHang.Name = "lblKhachHang";
            this.lblKhachHang.Size = new System.Drawing.Size(130, 25);
            this.lblKhachHang.TabIndex = 1;
            this.lblKhachHang.Text = "Khách Hàng";
            // 
            // lblDienThoai
            // 
            this.lblDienThoai.AutoSize = true;
            this.lblDienThoai.Location = new System.Drawing.Point(47, 188);
            this.lblDienThoai.Name = "lblDienThoai";
            this.lblDienThoai.Size = new System.Drawing.Size(116, 25);
            this.lblDienThoai.TabIndex = 2;
            this.lblDienThoai.Text = "Điện Thoại";
            // 
            // lblDanhSachSanPham
            // 
            this.lblDanhSachSanPham.AutoSize = true;
            this.lblDanhSachSanPham.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDanhSachSanPham.Location = new System.Drawing.Point(46, 274);
            this.lblDanhSachSanPham.Name = "lblDanhSachSanPham";
            this.lblDanhSachSanPham.Size = new System.Drawing.Size(280, 31);
            this.lblDanhSachSanPham.TabIndex = 3;
            this.lblDanhSachSanPham.Text = "Danh Sách Sản Phẩm";
            // 
            // lblThanhToan
            // 
            this.lblThanhToan.AutoSize = true;
            this.lblThanhToan.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblThanhToan.Location = new System.Drawing.Point(47, 475);
            this.lblThanhToan.Name = "lblThanhToan";
            this.lblThanhToan.Size = new System.Drawing.Size(143, 29);
            this.lblThanhToan.TabIndex = 4;
            this.lblThanhToan.Text = "Thanh Toán";
            // 
            // txtKhachHang
            // 
            this.txtKhachHang.Location = new System.Drawing.Point(204, 128);
            this.txtKhachHang.Name = "txtKhachHang";
            this.txtKhachHang.Size = new System.Drawing.Size(269, 31);
            this.txtKhachHang.TabIndex = 5;
            // 
            // txtDienThoai
            // 
            this.txtDienThoai.Location = new System.Drawing.Point(204, 182);
            this.txtDienThoai.Name = "txtDienThoai";
            this.txtDienThoai.Size = new System.Drawing.Size(269, 31);
            this.txtDienThoai.TabIndex = 5;
            // 
            // lstSanPham
            // 
            this.lstSanPham.FormattingEnabled = true;
            this.lstSanPham.ItemHeight = 25;
            this.lstSanPham.Items.AddRange(new object[] {
            "TV",
            "Tủ Lạnh ",
            "Máy Giặt"});
            this.lstSanPham.Location = new System.Drawing.Point(52, 309);
            this.lstSanPham.Name = "lstSanPham";
            this.lstSanPham.SelectionMode = System.Windows.Forms.SelectionMode.MultiSimple;
            this.lstSanPham.Size = new System.Drawing.Size(421, 154);
            this.lstSanPham.TabIndex = 6;
            // 
            // cboThanhToan
            // 
            this.cboThanhToan.FormattingEnabled = true;
            this.cboThanhToan.Location = new System.Drawing.Point(52, 508);
            this.cboThanhToan.Name = "cboThanhToan";
            this.cboThanhToan.Size = new System.Drawing.Size(421, 33);
            this.cboThanhToan.TabIndex = 7;
            // 
            // btnDatHang
            // 
            this.btnDatHang.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnDatHang.Location = new System.Drawing.Point(52, 573);
            this.btnDatHang.Name = "btnDatHang";
            this.btnDatHang.Size = new System.Drawing.Size(257, 46);
            this.btnDatHang.TabIndex = 8;
            this.btnDatHang.Text = "Đặt Hàng";
            this.btnDatHang.UseVisualStyleBackColor = true;
            this.btnDatHang.Click += new System.EventHandler(this.btnDatHang_Click);
            // 
            // txtThongTinDonHang
            // 
            this.txtThongTinDonHang.Location = new System.Drawing.Point(533, 141);
            this.txtThongTinDonHang.Name = "txtThongTinDonHang";
            this.txtThongTinDonHang.Size = new System.Drawing.Size(381, 352);
            this.txtThongTinDonHang.TabIndex = 9;
            this.txtThongTinDonHang.Text = "";
            // 
            // lblThongtinDonHang
            // 
            this.lblThongtinDonHang.AutoSize = true;
            this.lblThongtinDonHang.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.125F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblThongtinDonHang.Location = new System.Drawing.Point(527, 96);
            this.lblThongtinDonHang.Name = "lblThongtinDonHang";
            this.lblThongtinDonHang.Size = new System.Drawing.Size(265, 31);
            this.lblThongtinDonHang.TabIndex = 10;
            this.lblThongtinDonHang.Text = "Thông Tin Đơn Hàng";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(12F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(965, 646);
            this.Controls.Add(this.lblThongtinDonHang);
            this.Controls.Add(this.txtThongTinDonHang);
            this.Controls.Add(this.btnDatHang);
            this.Controls.Add(this.cboThanhToan);
            this.Controls.Add(this.lstSanPham);
            this.Controls.Add(this.txtDienThoai);
            this.Controls.Add(this.txtKhachHang);
            this.Controls.Add(this.lblThanhToan);
            this.Controls.Add(this.lblDanhSachSanPham);
            this.Controls.Add(this.lblDienThoai);
            this.Controls.Add(this.lblKhachHang);
            this.Controls.Add(this.lblFormDatHang);
            this.Name = "Form1";
            this.Text = "Form1";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblFormDatHang;
        private System.Windows.Forms.Label lblKhachHang;
        private System.Windows.Forms.Label lblDienThoai;
        private System.Windows.Forms.Label lblDanhSachSanPham;
        private System.Windows.Forms.Label lblThanhToan;
        private System.Windows.Forms.TextBox txtKhachHang;
        private System.Windows.Forms.TextBox txtDienThoai;
        private System.Windows.Forms.ListBox lstSanPham;
        private System.Windows.Forms.ComboBox cboThanhToan;
        private System.Windows.Forms.Button btnDatHang;
        private System.Windows.Forms.RichTextBox txtThongTinDonHang;
        private System.Windows.Forms.Label lblThongtinDonHang;
    }
}

