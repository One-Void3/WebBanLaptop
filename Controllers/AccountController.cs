using Google.Apis.Auth; // Nhớ using cái này
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Security.Policy;
using System.Threading.Tasks;
using System.Web.Helpers; // Thư viện dùng để Băm (Hash) mật khẩu
using System.Web.Mvc;
using Web_Ban_Laptop.Models;
using System.Web;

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
                // 1. Mã hóa mật khẩu trước khi lưu
                user.MatKhau = Crypto.HashPassword(user.MatKhau);
                user.VaiTro = "KhachHang";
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
           //var user = db.tblNguoiDungs.FirstOrDefault(u => u.Email == Email && u.MatKhau == MatKhau);
            // 1. Tìm user theo Email trước
            var user = db.tblNguoiDungs.FirstOrDefault(u => u.Email == Email);
            if (user != null && Crypto.VerifyHashedPassword(user.MatKhau, MatKhau))
            {
                Session["User"] = user;
                Session["IDND"] = user.IDND;
                Session["HoTen"] = user.HoTen;

                // GỌI HÀM GỘP GIỎ HÀNG VỪA VIẾT
                // Hàm này sẽ tự động: Lấy giỏ cũ + Gộp giỏ mới -> Lưu DB -> Cập nhật Session
                MigrateShoppingCart(user);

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
                // 1. Xác thực Token
                var payload = await GoogleJsonWebSignature.ValidateAsync(token);
                string email = payload.Email;
                string name = payload.Name;

                // 2. Kiểm tra user tồn tại
                var user = db.tblNguoiDungs.FirstOrDefault(u => u.Email == email);

                if (user == null)
                {
                    // --- TRƯỜNG HỢP 1: TẠO TÀI KHOẢN MỚI ---
                    user = new tblNguoiDung();
                    user.Email = email;
                    user.HoTen = name;
                    user.VaiTro = "KhachHang";
                    user.SDT = "";
                    user.DiaChi = "";
                    user.GioiTinh = "Nam";

                    // Tạo mật khẩu ngẫu nhiên và Hash nó
                    string randomPass = Guid.NewGuid().ToString();
                    user.MatKhau = System.Web.Helpers.Crypto.HashPassword(randomPass);

                    // --- SỬA LỖI Ở ĐÂY: XỬ LÝ GIỎ HÀNG THỦ CÔNG ---
                    // Không gọi MigrateShoppingCart() vì user chưa có trong DB để mà Update
                    var guestCart = Session["Cart"] as List<CartItem>;
                    if (guestCart != null && guestCart.Any())
                    {
                        // Gán thẳng giỏ hàng vào thuộc tính, tí nữa Add(user) nó sẽ tự lưu
                        user.DataGioHang = JsonConvert.SerializeObject(guestCart);
                    }

                    db.tblNguoiDungs.Add(user);
                    db.SaveChanges(); // Lưu xong thì user mới có ID
                }
                else
                {
                    // --- TRƯỜNG HỢP 2: ĐÃ CÓ TÀI KHOẢN ---
                    // User đã tồn tại trong DB -> Gọi hàm này để nó thực hiện Update/Gộp giỏ
                    MigrateShoppingCart(user);
                }

                // --- ĐĂNG NHẬP THÀNH CÔNG ---
                Session["User"] = user;
                Session["IDND"] = user.IDND;
                Session["HoTen"] = user.HoTen;

                // Load lại giỏ hàng từ DB ra Session để hiển thị
                if (!string.IsNullOrEmpty(user.DataGioHang))
                {
                    var savedCart = JsonConvert.DeserializeObject<List<CartItem>>(user.DataGioHang);
                    Session["Cart"] = savedCart;
                }

                return Json(new { success = true, url = Url.Action("TrangChu", "Home") });
            }
            catch (Exception ex)
            {
                // Token không hợp lệ hoặc lỗi server
                return Json(new { success = false, message = "Lỗi xác thực của google: " + ex.Message });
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
            user.MatKhau = Crypto.HashPassword(NewPassword);
            //user.MatKhau = NewPassword;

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
            // 1. Lấy giỏ hàng hiện tại (Giỏ Guest)
            var guestCart = Session["Cart"] as List<CartItem>;
            if (guestCart == null) guestCart = new List<CartItem>();

            // 2. Lấy giỏ hàng đã lưu trong Database (Giỏ User cũ)
            var dbCart = new List<CartItem>();
            if (!string.IsNullOrEmpty(user.DataGioHang))
            {
                dbCart = JsonConvert.DeserializeObject<List<CartItem>>(user.DataGioHang);
            }

            // 3. GỘP GIỎ HÀNG (Logic quan trọng)
            // Duyệt qua từng món trong giỏ Guest để dồn vào giỏ DB
            foreach (var itemGuest in guestCart)
            {
                var itemDb = dbCart.FirstOrDefault(x => x.IDSP == itemGuest.IDSP);
                if (itemDb != null)
                {
                    // Nếu đã có -> Cộng dồn số lượng
                    itemDb.SoLuong = itemGuest.SoLuong;
                }
                else
                {
                    // Nếu chưa có -> Thêm mới vào danh sách
                    dbCart.Add(itemGuest);
                }
            }

            // 4. Lưu ngược lại vào Database (Để lần sau đăng nhập vẫn còn)
            user.DataGioHang = JsonConvert.SerializeObject(dbCart);

            // Quan trọng: Phải gọi SaveChanges để lưu chuỗi JSON mới vào bảng User
            // Lưu ý: db là biến cục bộ của Controller, nếu hàm này gọi từ Login thì dùng chung db của Login
            // Nhưng để an toàn trong hàm private, ta có thể dùng db context hiện tại
            db.Entry(user).State = System.Data.Entity.EntityState.Modified;
            db.SaveChanges();

            // 5. Cập nhật lại Session hiển thị cho người dùng
            Session["Cart"] = dbCart;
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
            int totalOrders = db.tblDonHangs.Count(d => d.IDND == user.IDND && d.TrangThaiDH == "Hoàn thành");

            // 2. Tổng chi tiêu (Chỉ tính đơn đã thanh toán hoặc đã xử lý tùy logic của bạn)
            decimal totalSpent = db.tblDonHangs
                .Where(d => d.IDND == user.IDND && d.TrangThaiDH == "Hoàn thành") // Ví dụ logic
                .Sum(d => d.TongTien) ?? 0;

            // 3. Chi tiêu năm nay
            decimal yearSpent = db.tblDonHangs
                .Where(d => d.IDND == user.IDND && d.TrangThaiDH == "Hoàn thành" && d.NgayDH.Year == System.DateTime.Now.Year)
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


        // =================== THAY ĐỔI MẬT KHẨU NGƯỜI DÙNG ==================
        // --- HÀM TẠM THỜI ĐỂ MÃ HÓA LẠI TOÀN BỘ MẬT KHẨU CŨ ---
        // Sau khi chạy xong nhớ xóa hàm này đi nhé!
        public ActionResult FixPass()
        {
            // 1. Lấy toàn bộ danh sách người dùng
            var users = db.tblNguoiDungs.ToList();
            int count = 0;

            foreach (var item in users)
            {
                // 2. Kiểm tra xem mật khẩu này đã mã hóa chưa
                // Mật khẩu băm (Hash) của MVC thường rất dài (khoảng 68 ký tự trở lên).
                // Mật khẩu thường (như 'user123') thì ngắn.
                // -> Nếu ngắn < 50 ký tự nghĩa là chưa mã hóa -> Cần mã hóa ngay.
                if (item.MatKhau != null && item.MatKhau.Length < 50)
                {
                    // 3. Thực hiện băm mật khẩu hiện tại
                    // Ví dụ: "user123" -> thành chuỗi "AF123...=="
                    item.MatKhau = System.Web.Helpers.Crypto.HashPassword(item.MatKhau);

                    // Đánh dấu là đã sửa
                    count++;
                }
            }

            // 4. Lưu tất cả thay đổi vào Database
            if (count > 0)
            {
                db.SaveChanges();
            }

            return Content($"Đã hoàn tất! Đã cập nhật mã hóa cho {count} tài khoản. Bây giờ bạn có thể đăng nhập bình thường.");
        }

        // =================== HẾT PHẦN THAY ĐỔI MẬT KHẨU NGƯỜI DÙNG ==================

        // =================== XÁC THỰC TÀI KHOẢN SINH VIÊN ==================

        // --- [PHẦN 1] XÁC THỰC TỰ ĐỘNG BẰNG EMAIL EDU ---

        // 1. Gửi mã OTP
        [HttpPost]
        public JsonResult SendStudentOTP(string eduEmail)
        {
            if (Session["User"] == null) return Json(new { success = false, msg = "Vui lòng đăng nhập." });

            // Kiểm tra đuôi email (Bạn có thể thêm các đuôi khác vào list)
            var validDomains = new List<string> { "edu.vn", "student" };
            bool isValid = validDomains.Any(d => eduEmail.ToLower().Contains(d));

            if (!isValid) return Json(new { success = false, msg = "Email không hợp lệ. Phải có đuôi .edu.vn hoặc chứa từ 'student'." });

            // Kiểm tra xem email này đã được dùng cho tài khoản khác chưa (tránh spam)
            var checkExist = db.tblNguoiDungs.Any(u => u.EmailSinhVien == eduEmail && u.TrangThaiSV == 2);
            if (checkExist) return Json(new { success = false, msg = "Email sinh viên này đã được sử dụng." });

            // Tạo OTP và lưu vào Session
            string otp = new Random().Next(100000, 999999).ToString();
            Session["StudentOTP"] = otp;
            Session["TempEduEmail"] = eduEmail; // Lưu tạm email để tí nữa update

            // Gửi mail
            string subject = "Mã xác thực Sinh viên - Laptop Store";
            string body = $"Mã OTP của bạn là: <b style='color:red; font-size:20px'>{otp}</b>. Vui lòng không chia sẻ mã này.";

            // Gọi hàm SendEmail bạn đã có
            bool sent = SendEmail(eduEmail, subject, body);

            if (sent) return Json(new { success = true, msg = "Mã OTP đã gửi! Vui lòng kiểm tra email." });
            else return Json(new { success = false, msg = "Lỗi gửi mail. Vui lòng thử lại." });
        }

        // 2. Xác nhận OTP -> Duyệt ngay lập tức
        [HttpPost]
        public JsonResult ConfirmStudentOTP(string otpInput)
        {
            if (Session["User"] == null) return Json(new { success = false });

            string serverOtp = Session["StudentOTP"] as string;
            string eduEmail = Session["TempEduEmail"] as string;

            if (!string.IsNullOrEmpty(serverOtp) && serverOtp == otpInput)
            {
                // CẬP NHẬT DATABASE
                var userSession = Session["User"] as tblNguoiDung;
                var user = db.tblNguoiDungs.Find(userSession.IDND);

                user.TrangThaiSV = 2; // DUYỆT NGAY LẬP TỨC
                user.EmailSinhVien = eduEmail;
                db.SaveChanges();

                // Update Session và Xóa OTP cũ
                Session["User"] = user;
                Session["StudentOTP"] = null;

                return Json(new { success = true, msg = "Xác thực thành công! Bạn đã là thành viên Sinh viên." });
            }
            return Json(new { success = false, msg = "Mã OTP không đúng." });
        }

        // --- [PHẦN 2] XÁC THỰC THỦ CÔNG BẰNG ẢNH ---

        // 3. Upload ảnh thẻ -> Chờ duyệt
       
        [HttpPost]
        public ActionResult RequestStudentViaPhoto(HttpPostedFileBase frontImage, HttpPostedFileBase backImage)
        {
            var userSession = Session["User"] as tblNguoiDung;
            if (userSession == null) return RedirectToAction("Login");

            // Kiểm tra bắt buộc phải có đủ 2 ảnh
            if (frontImage != null && frontImage.ContentLength > 0 &&
                backImage != null && backImage.ContentLength > 0)
            {
                string folderPath = Server.MapPath("~/Content/StudentCards/");
                if (!System.IO.Directory.Exists(folderPath))
                    System.IO.Directory.CreateDirectory(folderPath);

                // --- XỬ LÝ ẢNH MẶT TRƯỚC ---
                // Đặt tên có tiền tố "_Front" để dễ phân biệt
                string frontName = userSession.IDND + "_Front_" + Guid.NewGuid().ToString().Substring(0, 5) + System.IO.Path.GetExtension(frontImage.FileName);
                string frontPath = System.IO.Path.Combine(folderPath, frontName);
                frontImage.SaveAs(frontPath);

                // --- XỬ LÝ ẢNH MẶT SAU ---
                // Đặt tên có tiền tố "_Back"
                string backName = userSession.IDND + "_Back_" + Guid.NewGuid().ToString().Substring(0, 5) + System.IO.Path.GetExtension(backImage.FileName);
                string backPath = System.IO.Path.Combine(folderPath, backName);
                backImage.SaveAs(backPath);

                // --- LƯU VÀO DATABASE ---
                var user = db.tblNguoiDungs.Find(userSession.IDND);

                // Quy ước lưu: "TênẢnhTrước ; TênẢnhSau" (Ngăn cách bằng dấu chấm phẩy)
                user.AnhTheSinhVien = frontName + ";" + backName;

                user.TrangThaiSV = 1; // Chuyển sang trạng thái Chờ duyệt
                db.SaveChanges();

                // Cập nhật Session
                Session["User"] = user;
            }
            else
            {
                // Xử lý nếu thiếu ảnh (Dù HTML đã có required nhưng check thêm cho chắc)
                TempData["Error"] = "Vui lòng tải lên đủ 2 mặt ảnh.";
            }

            return RedirectToAction("Profiles");
        }

        // =================== HẾT PHẦN XÁC THỰC TÀI KHOẢN SINH VIÊN ==================






    }

}