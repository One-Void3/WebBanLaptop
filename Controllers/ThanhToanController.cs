using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using Web_Ban_Laptop.Models;

namespace Web_Ban_Laptop.Controllers
{
    // ThanhToanController xử lý chức năng thanh toán đơn hàng
    public class ThanhToanController : Controller
    {
        QL_LapTopEntities1 db = new QL_LapTopEntities1();


        public ActionResult Index()
        {
            // 1. Kiểm tra giỏ hàng có trống không?
            var cart = Session["Cart"] as List<CartItem>;
            if (cart == null || !cart.Any())
            {
                return RedirectToAction("Index", "GioHang");
            }

            // 2. KIỂM TRA ĐĂNG NHẬP (QUAN TRỌNG)
            if (Session["User"] == null)
            {
                // Lưu lại trang hiện tại để sau khi login xong tự động quay lại trang thanh toán (Option nâng cao)
                // Session["ReturnUrl"] = "/ThanhToan/Index"; 

                return RedirectToAction("Login", "Account");
            }
            foreach (var item in cart)
            {
                // Tìm sản phẩm trong DB
                var productInDb = db.tblSanPhams.Find(item.IDSP);
                if (productInDb != null)
                {
                    // Gán số tồn kho thực tế vào item trong giỏ
                    item.SoLuongTonKho = productInDb.SoLuongTonKho ?? 0;
                }
            }
            // 1. Tính toán
            decimal tongTienGoc = cart.Sum(x => x.Gia * x.SoLuong);
            decimal giamGia = 0;

            // 3. Nếu đã đăng nhập, lấy thông tin User để điền sẵn vào form (Option)
            var user = Session["User"] as tblNguoiDung;
            if (user != null)
            {
                var userInDb = db.tblNguoiDungs.Find(user.IDND);
                if (userInDb != null && userInDb.TrangThaiSV == 2)
                {
                    giamGia = tongTienGoc * 0.05m; // 5%
                }
                ViewBag.User = userInDb; // Cập nhật lại user mới nhất
            }

            // Tính toán tổng tiền... (giữ nguyên code cũ của bạn)
            ViewBag.TongTienGoc = tongTienGoc;
            ViewBag.GiamGia = giamGia;
            ViewBag.Total = tongTienGoc - giamGia;

            return View();
        }

        //[Chí Tâm]
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(string HoTen, string SDT, string Email, string DiaChiGiaoHang, string Tinh, string Quan, string Phuong, string PhuongThucTT, string GhiChu)
        {
            try
            {
                // Get current user id if stored in session (optional)
                int? idnd = null;
                if (Session["IDND"] != null)
                {
                    int tmp;
                    if (int.TryParse(Session["IDND"].ToString(), out tmp)) idnd = tmp;
                }

                decimal total = 0;
                var cart = Session["Cart"] as List<CartItem>;
                if (cart != null)
                {
                    total = cart.Sum(x => x.Gia * x.SoLuong);
                    Session["CartTotal"] = total;
                }
                else if (Session["CartTotal"] != null)
                {
                    decimal.TryParse(Session["CartTotal"].ToString(), out total);
                }

                // Biến để lưu địa chỉ giao hàng đầy đủ (ghép 4 ô input từ ThanhToan/Index.cshtml)
                string diaChiDayDu = string.Format("{0}, {1}, {2}, {3}", DiaChiGiaoHang, Phuong, Quan, Tinh);

                // Create new order
                var donHang = new tblDonHang
                {
                    IDND = idnd, // Lưu ID tài khoản để biết ai đặt (để tích điểm, xem lịch sử)
                    NgayDH = DateTime.Now,

                    // --- [THÊM MỚI] LƯU THÔNG TIN NGƯỜI NHẬN ---
                    // Lưu dữ liệu từ form vào 3 cột mới trong Database
                    TenNguoiNhan = HoTen,   // Tên người nhận hàng
                    SDTNguoiNhan = SDT,     // Số điện thoại người nhận để Shipper gọi
                    EmailNguoiNhan = Email, // Email để gửi hóa đơn (nếu cần)
                                            // ---------------------------------------------

                    DiaChiGiaoHang = diaChiDayDu, // Địa chỉ giao hàng cụ thể của đơn này
                    TongTien = total,
                    GhiChu = GhiChu,
                    TrangThaiDH = "Đang chờ xử lý",
                    PhiVanChuyen = 0,

                    
                };

                db.tblDonHangs.Add(donHang);
                db.SaveChanges();

                // Create payment record
                var thanhToan = new tblThanhToan
                {
                    MaDH = donHang.MaDH,
                    PhuongThucTT = PhuongThucTT,
                    NgayTT = DateTime.Now,
                    ThanhTien = total,
                    // Lưu ý: Chuỗi này phải khớp với Check Constraint trong SQL
                    TrangThaiTT = "Chưa thanh toán"
                };

                db.tblThanhToans.Add(thanhToan);
                db.SaveChanges();

                // If cart items exist in Session, create tblChiTietDH records here.
                if (cart != null && cart.Any())
                {
                    foreach (var it in cart)
                    {
                        var ct = new tblChiTietDH
                        {
                            MaDH = donHang.MaDH,
                            IDSP = it.IDSP,
                            GiaBan = it.Gia,
                            SoLuong = it.SoLuong
                        };
                        db.tblChiTietDHs.Add(ct);
                    }
                    db.SaveChanges();
                }

                // Clear cart session
                Session["Cart"] = null;
                Session["CartTotal"] = null;

                // Redirect to success page and require rating for purchased products
                return RedirectToAction("Success", new { id = donHang.MaDH });
            }
            catch (Exception ex)
            {
                // 1. Ghi nhận lỗi để hiện ra màn hình
                ModelState.AddModelError("", "Có lỗi khi tạo đơn hàng: " + ex.Message);

                // 2. [QUAN TRỌNG] TÍNH LẠI DỮ LIỆU CHO VIEW (để tránh bị lỗi crash trang)
                var cart = Session["Cart"] as List<CartItem>;
                decimal tongTienGoc = 0;
                decimal giamGia = 0;

                if (cart != null)
                {
                    tongTienGoc = cart.Sum(x => x.Gia * x.SoLuong);
                }

                // Tính lại giảm giá (Copy logic từ phần GET xuống)
                int? idnd = null;
                if (Session["IDND"] != null && int.TryParse(Session["IDND"].ToString(), out int tmp))
                {
                    idnd = tmp;
                    var userInDb = db.tblNguoiDungs.Find(idnd);
                    if (userInDb != null && userInDb.TrangThaiSV == 2)
                    {
                        giamGia = tongTienGoc * 0.05m;
                    }
                }

                // 3. Gán lại vào ViewBag
                ViewBag.TongTienGoc = tongTienGoc;
                ViewBag.GiamGia = giamGia;
                ViewBag.Total = tongTienGoc - giamGia; // Tổng thanh toán cuối cùng

                // 4. Trả về View
                return View();
            }
        }

        // Show success page with rating form for order's products
        // GET: ThanhToan/Success/5
        public ActionResult Success(int id)
        {
            // Kiểm tra xem đơn hàng có tồn tại không
            var donHang = db.tblDonHangs.Find(id);
            if (donHang == null)
            {
                return RedirectToAction("Index", "Home");
            }

            // Chỉ cần truyền Mã đơn hàng và Tên người nhận để hiển thị lời cảm ơn
            ViewBag.OrderId = id;
            ViewBag.TenNguoiNhan = donHang.TenNguoiNhan;

            // Bạn có thể xóa hoặc comment lại action 'SubmitRatings' vì không dùng ở trang này nữa
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult SubmitRatings(int maDH, FormCollection form)
        {
            // Ensure order exists
            var donHang = db.tblDonHangs.Find(maDH);
            if (donHang == null)
                return HttpNotFound();

            var chiTiets = db.tblChiTietDHs.Where(x => x.MaDH == maDH).ToList();
            if (!chiTiets.Any())
            {
                ModelState.AddModelError("", "Không có sản phẩm để đánh giá.");
                return RedirectToAction("Success", new { id = maDH });
            }

            // Get current user info if available
            int? idnd = null;
            string tenNguoi = null;
            if (Session["IDND"] != null)
            {
                int tmp;
                if (int.TryParse(Session["IDND"].ToString(), out tmp)) idnd = tmp;
                var nd = db.tblNguoiDungs.Find(idnd);
                if (nd != null) tenNguoi = nd.HoTen;
            }

            var ratingsToAdd = new List<tblDanhGia>();

            foreach (var ct in chiTiets)
            {
                string keyRating = "rating_" + ct.IDSP;
                string keyComment = "comment_" + ct.IDSP;

                var ratingStr = form[keyRating];
                var comment = form[keyComment];

                int ratingVal = 0;
                if (string.IsNullOrEmpty(ratingStr) || !int.TryParse(ratingStr, out ratingVal) || ratingVal < 1 || ratingVal > 5)
                {
                    ModelState.AddModelError("", "Bạn phải đánh giá từ 1 đến 5 sao cho tất cả sản phẩm.");
                    return RedirectToAction("Success", new { id = maDH });
                }

                var dg = new tblDanhGia
                {
                    IDSP = ct.IDSP,
                    IDND = idnd,
                    TenNguoiDG = tenNguoi ?? "Khách hàng",
                    SoSao = ratingVal,
                    BinhLuan = comment,
                    NgayDanhGia = DateTime.Now
                };

                ratingsToAdd.Add(dg);
            }

            // Save all ratings
            foreach (var r in ratingsToAdd)
            {
                db.tblDanhGias.Add(r);
            }
            db.SaveChanges();

            // After saving, reload reviews to show updated list
            var productIds = chiTiets.Select(x => x.IDSP ?? 0).ToList();
            var reviews = db.tblDanhGias
                            .Where(dg => productIds.Contains(dg.IDSP ?? 0))
                            .OrderByDescending(dg => dg.SoSao)
                            .ThenByDescending(dg => dg.NgayDanhGia)
                            .ToList();

            ViewBag.OrderId = maDH;
            ViewBag.Products = chiTiets.Select(x => x.tblSanPham).ToList();
            ViewBag.Reviews = reviews;
            ViewBag.Message = "Cảm ơn bạn đã đánh giá.";

            return View("Success");
        }
    }
}