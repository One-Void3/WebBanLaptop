using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace Web_Ban_Laptop.Models
{
    public class AdvancedSearchViewModel
    {
        // Tham số lọc theo giá (radio button)
        public string price { get; set; }

        // Tham số lọc theo nhiều Danh Mục (checkboxes)
        // Sẽ nhận một mảng các ID (int)
        public int[] DanhMucs { get; set; }

        // Tham số lọc theo nhiều Thương Hiệu (checkboxes)
        // Sẽ nhận một mảng các ID (int)
        public int[] ThuongHieus { get; set; }

        // Tham số sắp xếp (radio button)
        public string sort { get; set; }
    }
}