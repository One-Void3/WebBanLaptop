using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web_Ban_Laptop.Models
{
    public class CartItem
    {
        public int IDSP { get; set; }
        public string TenSP { get; set; }
        public string AnhDaiDienSP { get; set; }
        public decimal Gia { get; set; }
        public int SoLuong { get; set; }
        public int SoLuongTonKho { get; set; }
    }
}
