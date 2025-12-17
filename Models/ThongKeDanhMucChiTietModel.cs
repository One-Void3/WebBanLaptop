using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web_Ban_Laptop.Models
{
    // Model cho thống kê danh mục chi tiết (dùng trong ThongKeDonHang)
    public class ThongKeDanhMucChiTietModel
    {
        public int MaDM { get; set; }
        public string TenDM { get; set; }
        public int SoLuongDon { get; set; }
        public int TongSoLuongSP { get; set; }
        public decimal TongTien { get; set; }
    }
}