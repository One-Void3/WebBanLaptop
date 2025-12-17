using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web_Ban_Laptop.Models
{
    // Model cho thống kê sản phẩm chi tiết (dùng trong ThongKeDonHang)
    public class ThongKeSanPhamChiTietModel
    {
        public int IDSP { get; set; }
        public string TenSP { get; set; }
        public int SoLuongDon { get; set; }
        public int TongSoLuong { get; set; }
        public decimal TongTien { get; set; }
    }
}