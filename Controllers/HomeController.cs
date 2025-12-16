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
                 group dg by dg.IDSP into g // tới bước này mới chỉ là nhóm đánh giá chưa phải sản phẩm
                 select g.FirstOrDefault().tblSanPham)
                .Distinct()
                .ToList();

            // ===================== SẢN PHẨM MỚI (7 NGÀY) =====================
            DateTime threeDaysAgo = DateTime.Now.AddDays(-7);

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
        // =================== TRANG ĐƠN HÀNG ===================
        // Action hiển thị lịch sử đơn hàng
        public ActionResult TrangDonHang()
        {
            // 1. Kiểm tra đăng nhập
            if (Session["User"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // 2. Lấy User ID từ Session
            // (Giả sử bạn lưu đối tượng User trong Session["User"])
            var user = Session["User"] as tblNguoiDung;
            int userId = user.IDND;

            // 3. Lấy danh sách đơn hàng của User đó
            // Sắp xếp: Đơn mới nhất lên đầu (OrderByDescending)
            var listDonHang = db.tblDonHangs
                                .Where(dh => dh.IDND == userId)
                                .OrderByDescending(dh => dh.NgayDH)
                                .ToList();

            return View(listDonHang);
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
            var sp = db.tblSanPhams.Find(id);
            if (sp == null) return HttpNotFound();

            // --- LOGIC CŨ (Giữ nguyên) ---
            var reviews = db.tblDanhGias.Where(x => x.IDSP == id).OrderByDescending(x => x.NgayDanhGia).ToList();
            ViewBag.Reviews = reviews;
            ViewBag.ReviewCount = reviews.Count;
            ViewBag.AvgRating = reviews.Any() ? reviews.Average(x => x.SoSao) : 0;

            // --- LOGIC MỚI: KIỂM TRA QUYỀN ĐÁNH GIÁ ---
            bool canReview = false;
            string reviewMessage = "";

            if (Session["User"] != null)
            {
                var user = Session["User"] as tblNguoiDung;
                int userId = user.IDND;

                // a. Kiểm tra xem đã mua sản phẩm này chưa? 
                // (Join bảng DonHang và ChiTietDH)
                bool hasBought = (from dh in db.tblDonHangs
                                  join ct in db.tblChiTietDHs on dh.MaDH equals ct.MaDH
                                  where dh.IDND == userId && ct.IDSP == id
                                  select dh).Any();

                // b. Kiểm tra xem đã đánh giá sản phẩm này chưa? (Tránh spam 1 người đánh giá nhiều lần)
                bool hasReviewed = db.tblDanhGias.Any(dg => dg.IDND == userId && dg.IDSP == id);

                if (!hasBought)
                {
                    reviewMessage = "Bạn cần mua sản phẩm này để viết đánh giá.";
                }
                else if (hasReviewed)
                {
                    reviewMessage = "Bạn đã đánh giá sản phẩm này rồi.";
                }
                else
                {
                    canReview = true; // Đủ điều kiện: Đã mua + Chưa đánh giá
                }
            }
            else
            {
                reviewMessage = "Vui lòng đăng nhập để viết đánh giá.";
            }

            ViewBag.CanReview = canReview;
            ViewBag.ReviewMessage = reviewMessage;

            return View(sp);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult AddReview(int id, int rating, string comment)
        {
            if (Session["User"] == null) return RedirectToAction("Login", "Account");

            var user = Session["User"] as tblNguoiDung;

            // Kiểm tra lại lần nữa ở Server cho chắc chắn
            bool hasReviewed = db.tblDanhGias.Any(dg => dg.IDND == user.IDND && dg.IDSP == id);
            if (hasReviewed) return RedirectToAction("Detail", new { id = id });

            try
            {
                var review = new tblDanhGia();
                review.IDSP = id;
                review.IDND = user.IDND;
                review.TenNguoiDG = user.HoTen; // Lấy tên từ tài khoản
                review.SoSao = rating;
                review.BinhLuan = comment;
                review.NgayDanhGia = DateTime.Now;

                db.tblDanhGias.Add(review);
                db.SaveChanges();
            }
            catch
            {
                // Ghi log lỗi nếu cần
            }

            return RedirectToAction("Detail", new { id = id });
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

        // =================== TRANG LIÊN HỆ CHO NGƯỜI DÙNG ===================
        [HttpGet]
        public ActionResult LienHe()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult LienHe(string GioiTinh, string Email, string SDT, string NoiDung)
        {
            try
            {
                var lienHe = new tblLienHe();

                // Lấy thông tin từ form
                lienHe.GioTinhNgLH = GioiTinh;
                lienHe.EmailNgLH = Email;
                lienHe.SDTNgLH = SDT;
                lienHe.VanBanLH = NoiDung;
                lienHe.NgayLH = DateTime.Now;

                // Nếu người dùng đã đăng nhập, lưu IDND
                if (Session["IDND"] != null)
                {
                    int idnd;
                    if (int.TryParse(Session["IDND"].ToString(), out idnd))
                    {
                        lienHe.IDND = idnd;
                    }
                }

                db.tblLienHes.Add(lienHe);
                db.SaveChanges();

                // THÊM DÒNG NÀY ĐỂ XÓA FORM SAU KHI GỬI THÀNH CÔNG
                ModelState.Clear();

                ViewBag.SuccessMessage = "Cảm ơn bạn đã liên hệ! Chúng tôi sẽ phản hồi sớm nhất.";
                return View();
            }
            catch (Exception ex)
            {
                ViewBag.ErrorMessage = "Có lỗi xảy ra khi gửi liên hệ: " + ex.Message;
                return View();
            }
        }

        // =================== LỊCH SỬ ĐƠN HÀNG CỦA KHÁCH HÀNG ===================


    }
}