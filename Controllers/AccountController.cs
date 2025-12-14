using Google.Apis.Auth; // Nhớ using cái này
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Security.Policy;
using System.Threading.Tasks;
using System.Web.Mvc;
using Web_Ban_Laptop.Models;

namespace Web_Ban_Laptop.Controllers
{
    // Controller Quản Lý Tài Khoản Người Dùng (Đăng Ký, Đăng Nhập, Đăng Xuất, Quên Mật Khẩu)
    public class AccountController : Controller
    {
        QL_LapTopEntities1 db = new QL_LapTopEntities1();

        // 1. ĐĂNG KÝ (Mặc định là Khách Hàng)
        [HttpGet]
        public ActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Register(tblNguoiDung user, string ConfirmPassword)
        {
            if (ModelState.IsValid)
            {
                var check = db.tblNguoiDungs.FirstOrDefault(u => u.Email == user.Email);
                if (check != null)
                {
                    ModelState.AddModelError("", "Email này đã được sử dụng.");
                    return View();
                }

                if (user.MatKhau != ConfirmPassword)
                {
                    ModelState.AddModelError("", "Mật khẩu xác nhận không khớp.");
                    return View();
                }

                // Gán cứng vai trò là Khách Hàng
                user.VaiTro = "KhachHang";
                // Lưu mật khẩu thường (chưa mã hóa)
                db.tblNguoiDungs.Add(user);
                db.SaveChanges();
                return RedirectToAction("Login");
            }
            return View();
        }

        // 2. ĐĂNG NHẬP (Chỉ dành cho Khách Hàng)
        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Login(string Email, string MatKhau)
        {
            // Kiểm tra khớp Email và Mật khẩu (dạng văn bản thường)
            var user = db.tblNguoiDungs.FirstOrDefault(u => u.Email == Email && u.MatKhau == MatKhau);

            if (user != null)
            {
                // Lưu thông tin vào Session
                Session["User"] = user;
                Session["IDND"] = user.IDND;
                Session["HoTen"] = user.HoTen;

                MigrateShoppingCart(user);

                // Điều hướng về Trang chủ bán hàng
                return RedirectToAction("TrangChu", "Home");
            }
            else
            {
                ModelState.AddModelError("", "Email hoặc mật khẩu không đúng.");
            }
            return View();
        }

        

    [HttpPost]
    public async Task<ActionResult> LoginGoogle(string token)
    {
        try
        {
            // 1. Xác thực Token với Google (để đảm bảo không bị giả mạo)
            var payload = await GoogleJsonWebSignature.ValidateAsync(token);

            string email = payload.Email;
            string name = payload.Name;
            // string picture = payload.Picture; // Lấy ảnh đại diện nếu cần

            // 2. Kiểm tra xem Email này đã tồn tại trong DB chưa
            var user = db.tblNguoiDungs.FirstOrDefault(u => u.Email == email);

            if (user == null)
            {
                // --- TRƯỜNG HỢP 1: CHƯA CÓ TÀI KHOẢN -> ĐĂNG KÝ MỚI ---
                user = new tblNguoiDung();
                user.Email = email;
                user.HoTen = name;
                user.VaiTro = "KhachHang";

                // Xử lý các trường bắt buộc khác (nếu có)
                user.SDT = "";
                user.DiaChi = "";
                user.GioiTinh = "Nam"; // Giá trị mặc định hoặc null nếu cột cho phép null

                // QUAN TRỌNG: Mật khẩu. 
                // Vì đăng nhập Google không có pass, ta tạo 1 pass ngẫu nhiên dài ngoằng để bảo mật
                // Người dùng sẽ không bao giờ dùng pass này để đăng nhập thủ công
                user.MatKhau = Guid.NewGuid().ToString();
                    MigrateShoppingCart(user);

                    db.tblNguoiDungs.Add(user);
                db.SaveChanges();
            }

            // --- TRƯỜNG HỢP 2: ĐÃ CÓ TÀI KHOẢN (HOẶC VỪA TẠO XONG) -> ĐĂNG NHẬP ---

            // Lưu Session giống hệt hàm Login thường
            Session["User"] = user;
            Session["IDND"] = user.IDND;
            Session["HoTen"] = user.HoTen;

            return Json(new { success = true, url = Url.Action("TrangChu", "Home") });
        }
        catch (Exception ex)
        {
            // Token không hợp lệ hoặc lỗi server
            return Json(new { success = false, message = "Lỗi xác thực Google: " + ex.Message });
        }
    }

        public ActionResult Logout()
        {
                Session.Clear(); // Xóa sạch session
                return RedirectToAction("TrangChu", "Home");
        }


        // Phần khôi phục mật khẩu qua Email
        // 1. Action GET: Hiển thị trang nhập Email
        [HttpGet]
        public ActionResult ForgotPassword()
        {
            return View();
        }

        //// 2. Action POST: Xử lý gửi mail
        

        // 3. Hàm phụ trợ gửi Email (Dùng Gmail làm ví dụ)
        private bool SendEmail(string toEmail, string subject, string body)
        {
            try
            {
                // Cấu hình gửi mail (Bạn phải dùng Email thật của bạn)
                var senderEmail = "laptopstore037@gmail.com";
                var senderPassword = "ntsz hphk bxdi zsdg"; // Vào Google Account > Security > App Passwords để lấy

                var smtp = new SmtpClient("smtp.gmail.com", 587)
                {
                    EnableSsl = true,
                    DeliveryMethod = SmtpDeliveryMethod.Network,
                    UseDefaultCredentials = false,
                    Credentials = new NetworkCredential(senderEmail, senderPassword)
                };

                var mail = new MailMessage(senderEmail, toEmail)
                {
                    Subject = subject,
                    Body = body,
                    IsBodyHtml = true
                };

                smtp.Send(mail);
                return true;
            }
            catch (Exception ex)
            {
                // Ghi log lỗi ex.Message nếu cần
                return false;
            }
        }

        // Kiểm tra email tồn tại (Dùng cho AJAX)
        [HttpPost]
        public JsonResult CheckEmailAvailability(string email)
        {
            // Tìm xem có ai dùng email này chưa (chuyển về chữ thường để so sánh chính xác)
            var user = db.tblNguoiDungs.FirstOrDefault(u => u.Email.ToLower() == email.ToLower());

            // Nếu user != null nghĩa là đã tồn tại -> isTaken = true
            bool isTaken = (user != null);

            return Json(new { isTaken = isTaken });
        }




        // 1. [SỬA LẠI] Action ForgotPassword (POST): Tạo Link và gửi Email
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ForgotPassword(string Email)
        {
            // Kiểm tra email
            var user = db.tblNguoiDungs.FirstOrDefault(u => u.Email == Email);
            if (user == null)
            {
                ViewBag.Error = "Email này chưa được đăng ký.";
                return View();
            }

            // 1. Tạo mã Token ngẫu nhiên (UUID)
            string token = Guid.NewGuid().ToString();

            // 2. Lưu Token và Hạn sử dụng (ví dụ 15 phút) vào DB
            user.ResetPasswordToken = token;
            user.ResetPasswordExpiry = DateTime.Now.AddMinutes(15);
            db.SaveChanges();

            // 3. Tạo Link Reset (trỏ đến Action ResetPassword)
            // Url.Action sẽ tạo ra link dạng: domain/Account/ResetPassword?token=...
            string resetLink = Url.Action("ResetPassword", "Account", new { token = token }, Request.Url.Scheme);

            // 4. Gửi Email chứa Link
            string subject = "Yêu cầu đặt lại mật khẩu - Laptop Store";
            string body = $"Xin chào {user.HoTen},<br/><br/>" +
                          $"Bạn vừa yêu cầu đặt lại mật khẩu. Vui lòng bấm vào link dưới đây để thiết lập mật khẩu mới (Link chỉ có hiệu lực trong 15 phút):<br/><br/>" +
                          $"<a href='{resetLink}' style='background-color:#1abc9c;color:white;padding:10px 20px;text-decoration:none;border-radius:5px;'>ĐẶT LẠI MẬT KHẨU</a><br/><br/>" +
                          $"Hoặc copy đường dẫn này: {resetLink}";

            bool guiThanhCong = SendEmail(user.Email, subject, body);

            if (guiThanhCong)
            {
                ViewBag.Message = "Link đặt lại mật khẩu đã được gửi vào Email của bạn.";
            }
            else
            {
                ViewBag.Error = "Gửi email thất bại. Vui lòng thử lại.";
            }

            return View();
        }

        // 2. [THÊM MỚI] Action ResetPassword (GET): Hiển thị form nhập pass mới khi click link
        [HttpGet]
        public ActionResult ResetPassword(string token)
        {
            // Tìm user có token khớp và chưa hết hạn
            var user = db.tblNguoiDungs.FirstOrDefault(u => u.ResetPasswordToken == token && u.ResetPasswordExpiry > DateTime.Now);

            if (user == null)
            {
                ViewBag.Error = "Link đặt lại mật khẩu không hợp lệ hoặc đã hết hạn.";
                return View("Error"); // Hoặc trả về View thông báo lỗi
            }

            // Truyền token qua View để tí nữa gửi lại Server
            ViewBag.Token = token;
            return View();
        }

        // 3. [THÊM MỚI] Action ResetPassword (POST): Xử lý đổi mật khẩu
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult ResetPassword(string token, string NewPassword, string ConfirmPassword)
        {
            if (NewPassword != ConfirmPassword)
            {
                ViewBag.Error = "Mật khẩu xác nhận không khớp.";
                ViewBag.Token = token; // Giữ lại token để không bị lỗi form
                return View();
            }

            // Kiểm tra token lần nữa cho chắc chắn
            var user = db.tblNguoiDungs.FirstOrDefault(u => u.ResetPasswordToken == token && u.ResetPasswordExpiry > DateTime.Now);

            if (user == null)
            {
                ViewBag.Error = "Phiên làm việc đã hết hạn. Vui lòng gửi lại yêu cầu.";
                return View();
            }

            // Đổi mật khẩu
            user.MatKhau = NewPassword;

            // Xóa Token đi để link này không dùng được lần 2
            user.ResetPasswordToken = null;
            user.ResetPasswordExpiry = null;

            db.SaveChanges();

            // Chuyển hướng về trang Login
            TempData["SuccessMessage"] = "Đổi mật khẩu thành công! Vui lòng đăng nhập.";
            return RedirectToAction("Login");
        }

        // Hàm phụ trợ di chuyển giỏ hàng từ Guest sang User sau khi đăng nhập
        private void MigrateShoppingCart(tblNguoiDung user)
        {
            // 1. Lấy giỏ hàng tạm (Guest Cart) hiện tại
            var guestCart = Session["Cart"] as List<CartItem>;

            // Nếu giỏ hàng trống thì không cần làm gì
            if (guestCart == null || !guestCart.Any()) return;

            

            // 2. Cập nhật lại Session["Cart"] 
            // (Thao tác này đảm bảo Session Cart được gán lại rõ ràng cho phiên đăng nhập mới)
            Session["Cart"] = guestCart;
        }


        // =================== HẾT PHẦN QUẢN LÝ TÀI KHOẢN ==================

        // =================== THÔNG TIN NGƯỜI DÙNG ==================
        // GET: Hiển thị trang hồ sơ
        public ActionResult Profiles()
        {
            if (Session["User"] == null)
            {
                return RedirectToAction("Login", "Account");
            }

            // Lấy thông tin user từ Session
            var userSession = Session["User"] as tblNguoiDung;
            var user = db.tblNguoiDungs.Find(userSession.IDND);

            // --- TÍNH TOÁN THỐNG KÊ (Cho phần 3 ô màu) ---
            // 1. Tổng đơn hàng
            int totalOrders = db.tblDonHangs.Count(d => d.IDND == user.IDND);

            // 2. Tổng chi tiêu (Chỉ tính đơn đã thanh toán hoặc đã xử lý tùy logic của bạn)
            decimal totalSpent = db.tblDonHangs
                .Where(d => d.IDND == user.IDND && d.TrangThaiDH == "Đã xử lý") // Ví dụ logic
                .Sum(d => d.TongTien) ?? 0;

            // 3. Chi tiêu năm nay
            decimal yearSpent = db.tblDonHangs
                .Where(d => d.IDND == user.IDND && d.TrangThaiDH == "Đã xử lý" && d.NgayDH.Year == System.DateTime.Now.Year)
                .Sum(d => d.TongTien) ?? 0;

            ViewBag.TotalOrders = totalOrders;
            ViewBag.TotalSpent = totalSpent;
            ViewBag.YearSpent = yearSpent;

            return View(user);
        }

        // POST: Cập nhật thông tin
        [HttpPost]
        public ActionResult UpdateProfile(tblNguoiDung updatedUser)
        {
            var user = db.tblNguoiDungs.Find(updatedUser.IDND);
            if (user != null)
            {
                user.HoTen = updatedUser.HoTen;
                user.SDT = updatedUser.SDT; // Sửa lại tên cột cho khớp DB của bạn (SDT hay SoDienThoai)
                user.DiaChi = updatedUser.DiaChi;
                user.GioiTinh = updatedUser.GioiTinh;
                user.NgaySinh = updatedUser.NgaySinh;
                // Không cho sửa Email để đảm bảo an toàn tài khoản

                db.SaveChanges();

                // Cập nhật lại Session
                Session["User"] = user;
                Session["HoTen"] = user.HoTen;

                TempData["Success"] = "Cập nhật thông tin thành công!";
            }
            return RedirectToAction("Profiles");
        }
        // =================== HẾT PHẦN THÔNG TIN NGƯỜI DÙNG ==================

    }








}