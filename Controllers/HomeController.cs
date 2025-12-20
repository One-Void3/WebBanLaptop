using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web_Ban_Laptop.Models;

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
                .Take(10)
                .ToList();

            // ===================== SẢN PHẨM MỚI (7 NGÀY) =====================
           

            var sanPhamMoi = db.tblSanPhams
                       .OrderByDescending(sp => sp.IDSP)
                       .Take(12) // Lấy top 8 sản phẩm mới nhập
                       .ToList();

            // ===================== SẢN PHẨM GIẢM GIÁ =====================
            var giamGia = db.tblSanPhams
                            .Where(sp => sp.GiamGia > 0)
                            .OrderByDescending(sp => sp.GiamGia)
                            .Take(12)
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
        // =================== PARTIAL VIEW TÌM KIẾM NÂNG CAO ===================
        public ActionResult _TimKiemNangCao()
        {
            ViewBag.ListDanhMuc = new SelectList(db.tblDanhMucs.ToList(), "MaDM", "TenDM");
            ViewBag.ListThuongHieu = new SelectList(db.tblThuongHieux.ToList(), "MaTH", "TenTH");

            return PartialView();
        }
        // Thuộc tính cần thiết cho form gửi lên

        [HttpPost]
        public ActionResult TimKiemNangCao(AdvancedSearchViewModel searchModel)
        {
            // Khởi tạo truy vấn LINQ trên cơ sở dữ liệu
            IQueryable<tblSanPham> query = db.tblSanPhams;

            // Khai báo min/max cho logic giá
            decimal min = 0, max = 0;

            // 1. Lọc theo Khoảng Giá
            if (!string.IsNullOrEmpty(searchModel.price))
            {
                switch (searchModel.price)
                {
                    case "0": // Dưới 10 triệu
                        min = 0; max = 10000000;
                        query = query.Where(x => x.Gia >= min && x.Gia <= max);
                        break;

                    case "1": // 10–20 triệu
                        min = 10000000; max = 20000000;
                        query = query.Where(x => x.Gia >= min && x.Gia <= max);
                        break;

                    case "2": // 20 triệu trở lên
                        min = 20000000;
                        query = query.Where(x => x.Gia >= min);
                        break;

                    // Thêm các khoảng giá bổ sung nếu cần, ví dụ:
                    case "3":
                        min = 30000000; max = 40000000;
                        query = query.Where(x => x.Gia >= min && x.Gia <= max);
                        break;

                    case "4": // 40 triệu trở lên
                        min = 40000000;
                        query = query.Where(x => x.Gia >= min);
                        break;
                        // 'all' sẽ được bỏ qua, giữ nguyên query ban đầu
                }
            }

            // 2. Lọc theo Nhiều Danh Mục (Many-to-Many - Checkboxes)
            if (searchModel.DanhMucs != null && searchModel.DanhMucs.Length > 0)
            {
                // Lọc sản phẩm có ít nhất một MaDM nằm trong mảng DanhMucs được chọn
                query = query.Where(sp => sp.tblSanPham_DanhMuc
                                            .Any(dm => searchModel.DanhMucs.Contains(dm.MaDM)));
            }

            if (searchModel.ThuongHieus != null && searchModel.ThuongHieus.Length > 0)
            {
                // Kiểm tra NULL: Chỉ chọn những sản phẩm có MaTH không NULL VÀ
                // MaTH đó phải nằm trong danh sách ThuongHieus được chọn.
                query = query.Where(sp => sp.MaTH.HasValue && searchModel.ThuongHieus.Contains(sp.MaTH.Value));

                // Hoặc nếu MaTH là kiểu int (không Nullable), bạn chỉ cần:
                // query = query.Where(sp => searchModel.ThuongHieus.Contains(sp.MaTH));
            }

            // 4. Sắp xếp
            if (!string.IsNullOrEmpty(searchModel.sort))
            {
                if (searchModel.sort == "asc")
                {
                    query = query.OrderBy(x => x.Gia);
                }
                else if (searchModel.sort == "desc")
                {
                    query = query.OrderByDescending(x => x.Gia);
                }
            }

            // Thực thi truy vấn và lấy kết quả cuối cùng
            List<tblSanPham> listKetQua = query.ToList();

            // Trả về View kết quả
            return View("TrangChu", listKetQua);
        }

        // =================== CHI TIẾT SẢN PHẨM ===================
        public ActionResult Detail(int id)
        {
            // 1. Lấy sản phẩm + Ảnh
            var sp = db.tblSanPhams.Include("tblHinAnhs").FirstOrDefault(x => x.IDSP == id);
            if (sp == null) return HttpNotFound();

            // 2. Lấy danh sách đánh giá
            var reviews = db.tblDanhGias.Where(x => x.IDSP == id).OrderByDescending(x => x.NgayDanhGia).ToList();
            ViewBag.Reviews = reviews;
            ViewBag.ReviewCount = reviews.Count;
            double diemTB = reviews.Any() ? reviews.Average(x => x.SoSao ?? 0) : 0;
            ViewBag.AvgRating = Math.Round(diemTB, 1);

            // 3. Kiểm tra quyền đánh giá (Đã thêm điều kiện Hoàn thành)
            bool canReview = false;
            string reviewMessage = "";

            if (Session["User"] != null)
            {
                var user = Session["User"] as tblNguoiDung;
                int userId = user.IDND;

                // [QUAN TRỌNG] Thêm điều kiện && dh.TrangThaiDH == "Hoàn thành"
                bool hasBought = (from dh in db.tblDonHangs
                                  join ct in db.tblChiTietDHs on dh.MaDH equals ct.MaDH
                                  where dh.IDND == userId
                                     && ct.IDSP == id
                                     && dh.TrangThaiDH == "Hoàn thành" // <--- Bổ sung dòng này
                                  select dh).Any();

                bool hasReviewed = db.tblDanhGias.Any(dg => dg.IDND == userId && dg.IDSP == id);

                if (!hasBought) reviewMessage = "Bạn cần mua và nhận hàng thành công để viết đánh giá.";
                else if (hasReviewed) reviewMessage = "Bạn đã đánh giá sản phẩm này rồi.";
                else canReview = true;
            }
            else
            {
                reviewMessage = "Vui lòng đăng nhập để viết đánh giá.";
            }

            ViewBag.CanReview = canReview;
            ViewBag.ReviewMessage = reviewMessage;

            // 4. Lấy sản phẩm liên quan theo THƯƠNG HIỆU (Code của bạn đã đúng)
            var relatedProducts = db.tblSanPhams
                .Where(p => p.MaTH == sp.MaTH && p.IDSP != id && p.SoLuongTonKho > 0) // Lọc theo MaTH
                .OrderBy(x => Guid.NewGuid())
                .Take(3)
                .ToList();

            ViewBag.RelatedProducts = relatedProducts;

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

        [HttpPost]
        public ActionResult HuyDonHang(int maDH)
        {
            try
            {
                // 1. Kiểm tra đăng nhập
                if (Session["User"] == null)
                {
                    return Json(new { success = false, message = "Bạn cần đăng nhập để thực hiện thao tác này." });
                }

                // 2. Tìm đơn hàng
                var donHang = db.tblDonHangs.Find(maDH);
                if (donHang == null)
                {
                    return Json(new { success = false, message = "Đơn hàng không tồn tại." });
                }

                // 3. Kiểm tra quyền sở hữu (Khách hàng A không được hủy đơn của khách B)
                var user = Session["User"] as tblNguoiDung;
                if (donHang.IDND != user.IDND)
                {
                    return Json(new { success = false, message = "Bạn không có quyền hủy đơn hàng này." });
                }

                // 4. Kiểm tra trạng thái (Chỉ được hủy khi đang chờ xử lý)
                if (donHang.TrangThaiDH != "Đang chờ xử lý")
                {
                    return Json(new { success = false, message = "Đơn hàng đã được xử lý hoặc giao hàng, không thể hủy." });
                }

                // 5. Cập nhật trạng thái
                donHang.TrangThaiDH = "Đã hủy";

                // 6. Hoàn lại số lượng tồn kho (QUAN TRỌNG)
                // Vì khi đặt hàng đã trừ tồn kho, nên khi hủy phải cộng lại
                var chiTietDH = db.tblChiTietDHs.Where(ct => ct.MaDH == maDH).ToList();
                foreach (var item in chiTietDH)
                {
                    var sanPham = db.tblSanPhams.Find(item.IDSP);
                    if (sanPham != null)
                    {
                        sanPham.SoLuongTonKho += item.SoLuong;
                    }
                }

                db.SaveChanges();

                return Json(new { success = true, message = "Hủy đơn hàng thành công!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi hệ thống: " + ex.Message });
            }
        }
    }
}