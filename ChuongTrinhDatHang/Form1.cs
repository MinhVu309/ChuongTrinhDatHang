using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ChuongTrinhDatHang
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            cboThanhToan.Items.Add("ATM");
            cboThanhToan.Items.Add("Tiền mặt");
            cboThanhToan.Items.Add("Ví điện tử");
            cboThanhToan.SelectedIndex = 0;
        }

        private void Form1_Load(object sender, EventArgs e)
        {

        }

        private void btnDatHang_Click(object sender, EventArgs e)
        {
            string khachHang = txtKhachHang.Text;
            string dienThoai = txtDienThoai.Text;
            string thanhToan = cboThanhToan.SelectedItem.ToString();

            // Dùng StringBuilder để ghép danh sách sản phẩm
            StringBuilder dsSanPham = new StringBuilder();
            foreach (var item in lstSanPham.SelectedItems)
            {
                dsSanPham.AppendLine("- " + item.ToString());
            }

            // Ghép thông tin đơn hàng
            string thongTin = $"Khách hàng: {khachHang}\n" +
                              $"Điện thoại: {dienThoai}\n" +
                              $"Sản phẩm đặt mua:\n{dsSanPham.ToString()}\n" +
                              $"Cách thanh toán: {thanhToan}";

            txtThongTinDonHang.Text = thongTin;
        }
    }
}
