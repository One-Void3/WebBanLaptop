using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web_Ban_Laptop.Models
{
    // Model cho thống kê danh mục (dùng trong TrangDonHang)
    public class ThongKeDanhMucModel
    {
        public int MaDM { get; set; }
        public string TenDM { get; set; }
        public int SoLuongDon { get; set; }
    }
}