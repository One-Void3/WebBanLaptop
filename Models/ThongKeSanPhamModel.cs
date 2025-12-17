using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web_Ban_Laptop.Models
{
    // Model cho thống kê sản phẩm (dùng trong TrangDonHang)
    public class ThongKeSanPhamModel
    {
        public int IDSP { get; set; }
        public string TenSP { get; set; }
        public int SoLuongDon { get; set; }
        public int TongSoLuong { get; set; }
    }
}