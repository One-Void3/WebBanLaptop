using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Web_Ban_Laptop.Controllers
{
    // HomeController sinh ra để làm giao diện cho Khách hàng
    public class HomeController : Controller
    {
        QL_LapTopEntities1 db = new QL_LapTopEntities1();
        
        // =================== TRANG CHỦ ===================
        public ActionResult TrangChu()
        {
            //if (Session["VaiTro"]?.ToString() != "KhachHang")
            //    return RedirectToAction("Login", "Account");
            // ===================== SẢN PHẨM NỔI BẬT =====================
            var noiBat =
                (from dg in db.tblDanhGias
                 where dg.SoSao >= 4
                 group dg by dg.IDSP into g
                 select g.FirstOrDefault().tblSanPham)
                .Distinct()
                .ToList();

            // ===================== SẢN PHẨM MỚI (3 NGÀY) =====================
            DateTime threeDaysAgo = DateTime.Now.AddDays(-3);

            var sanPhamMoi =
                (from dg in db.tblDanhGias
                 where dg.NgayDanhGia >= threeDaysAgo
                 group dg by dg.IDSP into g
                 select g.FirstOrDefault().tblSanPham)
                .Distinct()
                .ToList();

            // ===================== SẢN PHẨM GIẢM GIÁ =====================
            var giamGia = db.tblSanPhams
                            .Where(sp => sp.GiamGia > 0)
                            .ToList();

            // Truyền qua View
            ViewBag.SanPhamNoiBat = noiBat;
            ViewBag.SanPhamMoi = sanPhamMoi;
            ViewBag.SanPhamGiamGia = giamGia;

            return View();
        }





        // =================== LOAD DANH MỤC ===================
        public ActionResult _DanhMuc()
        {
            return PartialView(db.tblDanhMucs.ToList());
        }

        // =================== LOAD THƯƠNG HIỆU ===================
        public ActionResult _ThuongHieu()
        {
            return PartialView(db.tblThuongHieux.ToList());
        }

        // =================== TÌM THEO DANH MỤC ===================
        public ActionResult TimTheoDanhMuc(int id)
        {
            // SP liên kết nhiều danh mục → bảng tblSanPham_DanhMuc
            var list = db.tblSanPham_DanhMuc
                         .Where(x => x.MaDM == id)
                         .Select(x => x.tblSanPham)
                         .ToList();

            return View("TrangChu", list);
        }

        // =================== TÌM THEO THƯƠNG HIỆU ===================
        public ActionResult TimTheoThuongHieu(int id)
        {
            var list = db.tblSanPhams.Where(x => x.MaTH == id).ToList();
            return View("TrangChu", list);
        }

        // =================== TÌM THEO TỪ KHÓA ===================
        public ActionResult TimTheoTuKhoa(string keyword)
        {
            var list = db.tblSanPhams
                         .Where(x => x.TenSP.ToLower().Contains(keyword.ToLower()))
                         .ToList();

            return View("TrangChu", list);
        }


        // =================== TÌM THEO giá ===================

        public ActionResult TimTheoGia(string price)
        {
            decimal min = 0, max = 0;
            List<tblSanPham> list = db.tblSanPhams.ToList();
            switch (price)
            {
                case "0": // Dưới 10 triệu
                    min = 0; max = 10000000;
                    list = list.Where(x => x.Gia >= min && x.Gia <= max).ToList();
                    break;
                case "1": // 10–20 triệu
                    min = 10000000; max = 20000000;
                    list = list.Where(x => x.Gia >= min && x.Gia <= max).ToList();
                    break;
                case "2": // Trên 20 triệu
                    min = 20000000;max=30000000;
                    list = list.Where(x => x.Gia >= min && x.Gia <= max).ToList();
                    break;
                case "3":
                    min = 30000000;max=40000000;
                    list = list.Where(x => x.Gia >= min && x.Gia <= max).ToList();
                    break;
                case "4":
                    min = 40000000;
                    list = list.Where(x => x.Gia >= min ).ToList();
                    break;
                case "all":
                    list = db.tblSanPhams.ToList();
                    break;
            }
            return View("TrangChu", list);
        }

        // =================== TÌM KIẾM NÂNG CAO ===================
        public ActionResult TimKiemNangCao(FormCollection collect)
        {
            string price = "all";
            int danhMuc = -1;
            int thuongHieu = -1;
            string sort = "";
          
            if (!string.IsNullOrEmpty(collect["price"]))
            {
                price = collect["price"];
            }

            if (!string.IsNullOrEmpty(collect["DanhMuc"]))
            {
                danhMuc = Convert.ToInt32(collect["DanhMuc"]);
            }
            

            if (!string.IsNullOrEmpty(collect["ThuongHieu"]))
            {
                thuongHieu = Convert.ToInt32(collect["ThuongHieu"]);
            }
            if (!string.IsNullOrEmpty(collect["sort"]))
            {
                sort = collect["sort"];
            }

            //string price = collect["price"];
            //int danhMuc = Convert.ToInt32(collect["DanhMuc"]);
            //int thuongHieu = Convert.ToInt32(collect["ThuongHieu"]);

            List<tblSanPham> list = db.tblSanPhams.ToList();

            decimal min = 0, max = 0;

            switch (price)
            {
                case "0": // Dưới 10 triệu
                    min = 0; max = 10000000;
                    list = list.Where(x => x.Gia >= min && x.Gia <= max).ToList();
                    break;

                case "1": // 10–20 triệu
                    min = 10000000; max = 20000000;
                    list = list.Where(x => x.Gia >= min && x.Gia <= max).ToList();
                    break;

                case "2": // Trên 20 triệu
                    min = 20000000;
                    list = list.Where(x => x.Gia >= min).ToList();
                    break;
                case "3":
                    min = 30000000; max = 40000000;
                    list = list.Where(x => x.Gia >= min && x.Gia <= max).ToList();
                    break;
                case "4":
                    min = 40000000;
                    list = list.Where(x => x.Gia >= min).ToList();
                    break;
                case "all":
                    list = db.tblSanPhams.ToList();
                    break;
            }

            // Lọc theo danh mục (nhiều-nhiều)
            if (danhMuc != -1 && danhMuc > 0)
            {
                list = list
                    .Where(sp => sp.tblSanPham_DanhMuc
                    .Any(dm => dm.MaDM == danhMuc))
                    .ToList();
            }

            // Lọc theo thương hiệu
            if (thuongHieu !=-1 && thuongHieu> 0)
            {
                list = list.Where(x => x.MaTH == thuongHieu).ToList();
            }

            if (sort == "asc")
            {
                list = list.OrderBy(x => x.Gia).ToList();
            }
            else if (sort == "desc")
            {
                list = list.OrderByDescending(x => x.Gia).ToList();
            }



            return View("TrangChu", list);
        }

        // =================== CHI TIẾT SẢN PHẨM ===================
        public ActionResult Detail(int id)
        {
            tblSanPham sp = db.tblSanPhams.FirstOrDefault(x => x.IDSP == id);

            if (sp == null)
                return HttpNotFound();

            // Sản phẩm liên quan
            var splq = db.tblSanPhams
                         .Where(x => x.MaTH == sp.MaTH && x.IDSP != sp.IDSP)
                         .ToList();

            ViewBag.splq = splq;

            // Lấy danh sách đánh giá của sản phẩm, sắp xếp theo số sao giảm dần rồi theo ngày
            var reviews = db.tblDanhGias
                            .Where(dg => dg.IDSP == id)
                            .OrderByDescending(dg => dg.SoSao)
                            .ThenByDescending(dg => dg.NgayDanhGia)
                            .ToList();

            ViewBag.Reviews = reviews;

            int reviewCount = reviews.Count;
            double avg = reviewCount > 0 ? reviews.Average(dg => (double)(dg.SoSao ?? 0)) : 0;
            ViewBag.ReviewCount = reviewCount;
            ViewBag.AvgRating = Math.Round(avg, 1);

            return View(sp);
        }

        // =================== PARTIAL VIEW TÌM KIẾM NÂNG CAO ===================
        public ActionResult _TimKiemNangCao()
        {
            ViewBag.ListDanhMuc = new SelectList(db.tblDanhMucs.ToList(), "MaDM", "TenDM");
            ViewBag.ListThuongHieu = new SelectList(db.tblThuongHieux.ToList(), "MaTH", "TenTH");

            return PartialView();
        }
        // =================== Drop Down dữ liệu của tỉnh thành quận huyện ===================
        public ActionResult GetDiaGioiHanhChinh()
        {
            // 1. Lấy đường dẫn file trên server
            string filePath = Server.MapPath("~/Content/Data/data.json");

            // 2. Đọc nội dung file
            if (System.IO.File.Exists(filePath))
            {
                string json = System.IO.File.ReadAllText(filePath);
                // 3. Trả về dưới dạng JSON
                return Content(json, "application/json");
            }

            return HttpNotFound();
        }
    }
}