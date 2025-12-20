using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Mail;
using System.Web;
using System.Web.Mvc;
using System.Web.Script.Serialization;
using Web_Ban_Laptop.Models;

namespace Web_Ban_Laptop.Controllers
{
    // AdminController sinh ra để làm giao diện cho Admin quản lý hệ thống
    public class AdminController : Controller
    {
        // Khởi tạo Database Context
        QL_LapTopEntities1 db = new QL_LapTopEntities1();

        // ================== HỆ THỐNG ĐĂNG NHẬP / ĐĂNG XUẤT ==================

        [HttpGet]
        public ActionResult Login()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Login(string Email, string MatKhau)
        {
            // --- SỬA LỖI Ở ĐÂY ---

            // 1. Tìm user theo Email trước (Bỏ điều kiện password ở đây đi)
            var user = db.tblNguoiDungs.FirstOrDefault(u => u.Email == Email);

            // 2. Kiểm tra user có tồn tại + Mật khẩu khớp (Dùng hàm VerifyHashedPassword)
            if (user != null && System.Web.Helpers.Crypto.VerifyHashedPassword(user.MatKhau, MatKhau))
            {
                // 3. Kiểm tra quyền Admin
                if (user.VaiTro == "Admin")
                {
                    // Đăng nhập thành công -> Lưu Session
                    Session["AdminUser"] = user;
                    Session["AdminName"] = user.HoTen;

                    return RedirectToAction("Dashboard");
                }
                else
                {
                    ViewBag.Error = "Tài khoản của bạn không có quyền truy cập trang Quản trị.";
                    return View();
                }
            }
            else
            {
                ViewBag.Error = "Tài khoản hoặc mật khẩu không đúng.";
                return View();
            }
        }

        // Đăng xuất Admin
        public ActionResult Logout()
        {
            Session["AdminUser"] = null;
            Session["AdminName"] = null;
            return RedirectToAction("Login");
        }


        // ================== TRANG CHỦ (DASHBOARD) & QUẢN LÝ USER ==================


        public ActionResult TrangChu()
        {
            // CHỐT CHẶN BẢO MẬT: Kiểm tra nếu chưa đăng nhập Admin thì đá về trang Login
            if (Session["AdminUser"] == null)
            {
                return RedirectToAction("Login", "Admin");
            }

            var users = db.tblNguoiDungs.ToList();
            return View(users);
        }


        public ActionResult TimNguoiDungTheoTen(string Ten)
        {
            // CHỐT CHẶN BẢO MẬT
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");

            var users = db.tblNguoiDungs.Where(u => u.HoTen.ToLower().Contains(Ten.ToLower())).ToList();
            return View("TrangChu", users);
        }


        // --- PHẦN MỚI THÊM: TẠO MỚI NGƯỜI DÙNG (POPUP) ---

        // 1. Action mở Popup (GET)
        [HttpGet]
        public ActionResult CreateUser()
        {
            // CHỐT CHẶN BẢO MẬT
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");

            // Trả về 1 object rỗng để điền form
            return PartialView("_CreateUserModal", new tblNguoiDung());
        }

        // 2. Action Lưu dữ liệu (POST)
        [HttpPost]
        public ActionResult CreateUser(tblNguoiDung model)
        {
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");
            if (ModelState.IsValid)
            {
                // 1. Check trùng Email
                bool checkEmail = db.tblNguoiDungs.Any(x => x.Email == model.Email);
                if (checkEmail)
                {
                    ModelState.AddModelError("Email", "Email này đã tồn tại!");
                    return PartialView("_CreateUserModal", model);
                }

                // 2. Gán mặc định
                if (string.IsNullOrEmpty(model.VaiTro)) model.VaiTro = "KhachHang";

                // 3. Lưu
                db.tblNguoiDungs.Add(model);
                db.SaveChanges();

                // 4. QUAN TRỌNG: Trả về JSON success = true để Javascript biết mà reload trang
                return Json(new { success = true }, JsonRequestBehavior.AllowGet);
            }

            // Nếu lỗi Validation, trả về Partial View để hiện lỗi đỏ
            return PartialView("_CreateUserModal", model);
        }

        // 3. Action Xem chi tiết (GET)
        [HttpGet]
        public ActionResult Details(int id)
        {
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");
            // Tìm người dùng theo ID
            var user = db.tblNguoiDungs.Find(id);

            if (user == null)
            {
                return HttpNotFound();
            }

            // Trả về PartialView để hiển thị lên Popup
            return PartialView("_UserDetailsModal", user);
        }

        // 4. Action Sửa - Mở Popup (GET)
        [HttpGet]
        public ActionResult EditUser(int id)
        {
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");
            var user = db.tblNguoiDungs.Find(id);
            if (user == null) return HttpNotFound();
            return PartialView("_EditUserModal", user);
        }

        // 5. Action Sửa - Lưu dữ liệu (POST)
        [HttpPost]
        public ActionResult EditUser(tblNguoiDung model)
        {
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");
            // Bỏ qua validate mật khẩu vì khi sửa có thể không cần nhập lại pass
            if (ModelState.IsValid || (string.IsNullOrEmpty(model.MatKhau) && ModelState.IsValidField("Email")))
            {
                var userInDb = db.tblNguoiDungs.Find(model.IDND);
                if (userInDb != null)
                {
                    // Cập nhật từng trường (Tránh lỗi mất dữ liệu cũ)
                    userInDb.HoTen = model.HoTen;
                    userInDb.Email = model.Email;
                    userInDb.SDT = model.SDT;
                    userInDb.NgaySinh = model.NgaySinh;
                    userInDb.GioiTinh = model.GioiTinh;
                    userInDb.DiaChi = model.DiaChi;
                    userInDb.VaiTro = model.VaiTro;

                    // Logic xử lý mật khẩu: Chỉ cập nhật nếu người dùng nhập mới
                    if (!string.IsNullOrEmpty(model.MatKhau))
                    {
                        userInDb.MatKhau = model.MatKhau;
                    }

                    db.SaveChanges();
                    return Json(new { success = true }, JsonRequestBehavior.AllowGet);
                }
            }
            // Nếu lỗi thì trả về form để hiện thông báo
            return PartialView("_EditUserModal", model);
        }

        // 6. Action Xóa - Mở Popup xác nhận (GET)
        [HttpGet]
        public ActionResult DeleteUser(int id)
        {
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");
            var user = db.tblNguoiDungs.Find(id);
            if (user == null) return HttpNotFound();
            return PartialView("_DeleteUserModal", user);
        }

        // 7. Action Xóa - Thực hiện xóa (POST)
        [HttpPost]
        public ActionResult DeleteUserConfirm(int id)
        {
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");
            try
            {
                var user = db.tblNguoiDungs.Find(id);
                if (user != null)
                {
                    // --- LOGIC MỚI: CHẶN XÓA ADMIN CUỐI CÙNG ---
                    if (user.VaiTro == "Admin")
                    {
                        // Đếm số lượng Admin hiện có trong hệ thống
                        int adminCount = db.tblNguoiDungs.Count(u => u.VaiTro == "Admin");

                        if (adminCount <= 1)
                        {
                            return Json(new { success = false, message = "Không thể xóa! Đây là tài khoản Quản trị viên duy nhất còn lại." });
                        }
                    }
                    // ---------------------------------------------

                    db.tblNguoiDungs.Remove(user);
                    db.SaveChanges();
                    return Json(new { success = true });
                }
                return Json(new { success = false, message = "Không tìm thấy người dùng này." });
            }
            catch (Exception ex)
            {
                // Lỗi thường gặp: User này đã có đơn hàng/bình luận (ràng buộc khóa ngoại)
                return Json(new { success = false, message = "Không thể xóa user này vì họ đã có dữ liệu liên quan (đơn hàng, bình luận...)." });
            }
        }

        //================== Kết thúc QUẢN LÝ NGƯỜI DÙNG ==================
        //================== QUẢN LÝ DANH MỤC SẢN PHẨM ==================

        public ActionResult TrangDanhMucSP()
        {
            // CHỐT CHẶN BẢO MẬT
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");

            var danhMucs = db.tblDanhMucs.ToList();
            return View(danhMucs);
        }

        [HttpPost]
        public ActionResult CreateCategory(string TenDM, string MoTa)
        {
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");
            try
            {
                var newDM = new tblDanhMuc();
                newDM.TenDM = TenDM;
                newDM.MoTa = MoTa;

                db.tblDanhMucs.Add(newDM);
                db.SaveChanges();

                return RedirectToAction("TrangDanhMucSP"); // Load lại trang để thấy danh mục mới
            }
            catch
            {
                return RedirectToAction("TrangDanhMucSP");
            }
        }

        // 1. Xử lý SỬA Danh mục
        [HttpPost]
        public ActionResult EditCategory(tblDanhMuc dm)
        {
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");
            try
            {
                var item = db.tblDanhMucs.Find(dm.MaDM);
                if (item != null)
                {
                    item.TenDM = dm.TenDM;
                    item.MoTa = dm.MoTa;
                    db.SaveChanges();
                }
                return RedirectToAction("TrangDanhMucSP");
            }
            catch { return RedirectToAction("TrangDanhMucSP"); }
        }

        // 2. Xử lý XÓA Danh mục
        [HttpPost]
        public ActionResult DeleteCategory(int id)
        {
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");
            try
            {
                var item = db.tblDanhMucs.Find(id);
                if (item != null)
                {
                    // 1. RÀNG BUỘC: Kiểm tra bảng trung gian tblSanPham_DanhMuc
                    // Nếu có bất kỳ dòng nào chứa MaDM này -> Có sản phẩm đang thuộc danh mục này
                    bool dangDuocSuDung = db.tblSanPham_DanhMuc.Any(x => x.MaDM == id);

                    if (dangDuocSuDung)
                    {
                        // Gửi thông báo lỗi sang View
                        TempData["Error"] = "Không thể xóa! Danh mục này đang chứa sản phẩm. Vui lòng xóa hoặc chuyển sản phẩm sang danh mục khác trước.";
                        return RedirectToAction("TrangDanhMucSP");
                    }

                    // 2. Nếu không có ràng buộc -> Xóa bình thường
                    db.tblDanhMucs.Remove(item);
                    db.SaveChanges();
                    TempData["Success"] = "Xóa danh mục thành công!";
                }
                return RedirectToAction("TrangDanhMucSP");
            }
            catch (Exception)
            {
                TempData["Error"] = "Đã xảy ra lỗi hệ thống khi xóa danh mục.";
                return RedirectToAction("TrangDanhMucSP");
            }
        }


        public ActionResult TimDanhMuc(string keyword)
        {
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");

            var list = db.tblDanhMucs
                         .Where(x => x.TenDM.ToLower().Contains(keyword.ToLower()))
                         .ToList();

            return View("TrangDanhMucSP", list);
        }


        // ================== QUẢN LÝ THƯƠNG HIỆU SẢN PHẨM ==================

        public ActionResult TrangThuongHieu()
        {
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");

            // 1. Đọc dữ liệu Quốc gia từ file JSON
            string path = Server.MapPath("~/Content/Data/countries.json"); // Đường dẫn file
            if (System.IO.File.Exists(path))
            {
                string jsonContent = System.IO.File.ReadAllText(path);

                // Chuyển JSON thành List<string>
                JavaScriptSerializer js = new JavaScriptSerializer();
                List<string> countries = js.Deserialize<List<string>>(jsonContent);

                ViewBag.ListQuocGia = countries; // Gửi sang View
            }
            else
            {
                ViewBag.ListQuocGia = new List<string>(); // Tránh lỗi null nếu quên tạo file
            }

            // 2. Lấy danh sách thương hiệu như cũ
            var thuonghieu = db.tblThuongHieux.ToList();
            return View(thuonghieu);
        }

        [HttpPost]
        public ActionResult CreateThuongHieu(string TenTH, string MoTa, string QuocGia)
        {
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");
            try
            {
                var newTH = new tblThuongHieu();
                newTH.TenTH = TenTH;
                newTH.QuocGia = QuocGia;
                newTH.MoTa = MoTa;

                db.tblThuongHieux.Add(newTH);
                db.SaveChanges();

                return RedirectToAction("TrangThuongHieu");
            }
            catch
            {
                return RedirectToAction("TrangThuongHieu");
            }
        }

        [HttpPost]
        public ActionResult EditThuongHieu(tblThuongHieu th)
        {
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");
            try
            {
                var item = db.tblThuongHieux.Find(th.MaTH);
                if (item != null)
                {
                    item.TenTH = th.TenTH;
                    item.QuocGia = th.QuocGia;
                    item.MoTa = th.MoTa;
                    db.SaveChanges();
                }
                return RedirectToAction("TrangThuongHieu");
            }
            catch { return RedirectToAction("TrangThuongHieu"); }
        }

        [HttpPost]
        public ActionResult DeleteThuongHieu(int id)
        {
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");
            try
            {
                var item = db.tblThuongHieux.Find(id);
                if (item != null)
                {
                    // 1. RÀNG BUỘC: Kiểm tra bảng tblSanPhams
                    // Nếu có sản phẩm nào đang có MaTH này -> Không được xóa
                    bool dangDuocSuDung = db.tblSanPhams.Any(x => x.MaTH == id);

                    if (dangDuocSuDung)
                    {
                        TempData["Error"] = "Không thể xóa! Thương hiệu này đang gắn với sản phẩm. Vui lòng xóa sản phẩm trước.";
                        return RedirectToAction("TrangThuongHieu");
                    }

                    // 2. Xóa bình thường
                    db.tblThuongHieux.Remove(item);
                    db.SaveChanges();
                    TempData["Success"] = "Xóa thương hiệu thành công!";
                }
                return RedirectToAction("TrangThuongHieu");
            }
            catch (Exception)
            {
                TempData["Error"] = "Đã xảy ra lỗi hệ thống khi xóa thương hiệu.";
                return RedirectToAction("TrangThuongHieu");
            }
        }

        //================== Kết thúc QUẢN LÝ THƯƠNG HIỆU SẢN PHẨM ==================

        //================== QUẢN LÝ DUYỆT SINH VIÊN ==================
        // 1. Xem danh sách chờ duyệt
        public ActionResult DuyetSinhVien()
        {
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");
            var listChoDuyet = db.tblNguoiDungs.Where(u => u.TrangThaiSV == 1).ToList();
            return View(listChoDuyet);
        }

        // 2. Xử lý (Nút Duyệt / Từ chối)
        //[HttpPost]
        //public ActionResult XuLyDuyet(int id, int status)
        //{
        //    try
        //    {
        //        var user = db.tblNguoiDungs.Find(id);
        //        if (user != null)
        //        {
        //            user.TrangThaiSV = status;

        //            // Nếu chọn "Chưa xác thực" (0) -> Xóa ảnh để reset lại từ đầu
        //            // Nếu chọn "Bị từ chối" (3) -> Có thể giữ ảnh để làm bằng chứng hoặc xóa tùy bạn. 
        //            // Ở đây mình để logic: Về 0 mới xóa ảnh.
        //            if (status == 0)
        //            {
        //                user.AnhTheSinhVien = null;
        //            }

        //            db.SaveChanges();
        //            return Json(new { success = true, message = "Cập nhật trạng thái thành công!" });
        //        }
        //        return Json(new { success = false, message = "Không tìm thấy người dùng." });
        //    }
        //    catch (Exception ex)
        //    {
        //        return Json(new { success = false, message = "Lỗi: " + ex.Message });
        //    }
        //}
        [HttpPost]
        public ActionResult XuLyDuyet(int id, int status, string mssv = "")
        {
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");
            try
            {
                var user = db.tblNguoiDungs.Find(id);
                if (user != null)
                {
                    // --- LOGIC CHỐNG GIAN LẬN ---
                    if (status == 2) // Nếu đang duyệt thành công
                    {
                        if (string.IsNullOrEmpty(mssv))
                        {
                            return Json(new { success = false, message = "Vui lòng nhập Mã số sinh viên." });
                        }

                        // Kiểm tra xem MSSV này đã tồn tại ở tài khoản KHÁC chưa (mà cũng đang được duyệt)
                        // Lưu ý: user.IDND != id để tránh báo lỗi với chính user này (trường hợp sửa lại)
                        bool isDuplicate = db.tblNguoiDungs.Any(u => u.MaSinhVien == mssv && u.IDND != id && u.TrangThaiSV == 2);

                        if (isDuplicate)
                        {
                            return Json(new { success = false, message = $"CẢNH BÁO: Mã SV '{mssv}' đã được sử dụng bởi một tài khoản khác! Vui lòng kiểm tra lại." });
                        }

                        // Nếu không trùng, lưu MSSV vào user này
                        user.MaSinhVien = mssv;
                    }
                    // -----------------------------

                    user.TrangThaiSV = status;

                    // Nếu từ chối hoặc reset -> Xóa ảnh và xóa luôn MSSV để người khác có thể dùng lại (nếu cần)
                    if (status == 0 || status == 3)
                    {
                        user.AnhTheSinhVien = null;
                        user.MaSinhVien = null; // Xóa MSSV để tránh bị dính validate lần sau
                    }

                    db.SaveChanges();
                    return Json(new { success = true, message = "Cập nhật thành công!" });
                }
                return Json(new { success = false, message = "Không tìm thấy người dùng." });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi: " + ex.Message });
            }
        }

        [HttpGet]
        public ActionResult GetVerifyStudentModal(int id)
        {
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");

            var user = db.tblNguoiDungs.Find(id);
            if (user == null) return HttpNotFound();

            // Trả về PartialView hiển thị ảnh (File _VerifyStudentModal.cshtml bạn đã tạo ở bước trước)
            return PartialView("_VerifyStudentModal", user);
        }


        //================== Kết thúc QUẢN LÝ DUYỆT SINH VIÊN ==================
        //================== QUẢN LÝ SẢN PHẨM ==================



        [HttpGet]
        public ActionResult TrangSanPham()
        {
            // Kiểm tra đăng nhập
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");

            // Lấy danh sách sản phẩm, sắp xếp giảm dần theo ID
            // .Include("tblThuongHieu") để lấy được tên hãng (Dell, Apple...) thay vì chỉ lấy mã số
            var products = db.tblSanPhams.Include("tblThuongHieu").OrderByDescending(x => x.IDSP).ToList();

            return View(products);
        }



        // ================== THÊM MỚI SẢN PHẨM (MODAL) ==================

        // Action hiển thị Form thêm mới (GET)
        [HttpGet]
        public ActionResult CreateProductModal()
        {
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");

            // Dropdown Thương hiệu
            ViewBag.MaTH = new SelectList(db.tblThuongHieux, "MaTH", "TenTH");

            // Dropdown Danh mục (cho phép chọn nhiều)
            ViewBag.ListDanhMuc = db.tblDanhMucs.ToList();

            return PartialView("_CreateProductModal", new tblSanPham());
        }

        // Thêm vào class AdminController

        // ================== UPLOAD HÌNH ẢNH ==================

        // [POST] /Admin/UploadImage
        [HttpPost]
        public ActionResult UploadImage(HttpPostedFileBase file, string type) // <-- Thêm tham số 'type'
        {
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");
            try
            {
                if (file != null && file.ContentLength > 0)
                {
                    // 1. Kiểm tra định dạng file
                    var allowedExtensions = new[] { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
                    var fileExtension = Path.GetExtension(file.FileName).ToLower();

                    if (!allowedExtensions.Contains(fileExtension))
                    {
                        return Json(new { success = false, message = "Chỉ chấp nhận file ảnh (jpg, png, gif, webp)" });
                    }

                    // 2. Kiểm tra kích thước (Max 5MB)
                    if (file.ContentLength > 5 * 1024 * 1024)
                    {
                        return Json(new { success = false, message = "Kích thước file không được vượt quá 5MB" });
                    }

                    // 3. XỬ LÝ ĐƯỜNG DẪN DỰA VÀO LOẠI ẢNH (QUAN TRỌNG)
                    string folderName = "";

                    // Nếu type gửi lên là "related" thì lưu vào AnhLienQuan, ngược lại là AnhDaiDien
                    if (type == "related")
                    {
                        folderName = "~/Content/AnhLienQuan/";
                    }
                    else
                    {
                        folderName = "~/Content/AnhDaiDien/";
                    }

                    // Tạo đường dẫn vật lý
                    var uploadPath = Server.MapPath(folderName);

                    // Tạo thư mục nếu chưa tồn tại
                    if (!Directory.Exists(uploadPath))
                    {
                        Directory.CreateDirectory(uploadPath);
                    }

                    // 4. Tạo tên file ngẫu nhiên
                    var fileName = Guid.NewGuid().ToString() + fileExtension;
                    var filePath = Path.Combine(uploadPath, fileName);

                    // 5. Lưu file
                    file.SaveAs(filePath);

                    // 6. Trả về kết quả
                    return Json(new
                    {
                        success = true,
                        fileName = fileName,
                        // Trả về đường dẫn đúng để hiển thị preview ngay lập tức
                        fileUrl = folderName.Replace("~", "") + fileName
                    });
                }

                return Json(new { success = false, message = "Không có file được chọn" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi upload: " + ex.Message });
            }
        }
        // ================== TẠO SẢN PHẨM MỚI (CẬP NHẬT) ==================

        [HttpPost]
        [ValidateInput(false)]
        public ActionResult CreateProduct(tblSanPham model, int[] DanhMucIds, string[] HinhAnhUrls)
        {
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");
            try
            {
                // 1. Kiểm tra và gán ảnh đại diện
                if (string.IsNullOrEmpty(model.AnhDaiDienSP))
                {
                    model.AnhDaiDienSP = "no-image.png";
                }

                // 2. Gán giá trị mặc định
                if (model.SoLuongTonKho == 0) model.SoLuongTonKho = 1;

                // --- KIỂM TRA LOGIC GIẢM GIÁ (Tránh lỗi CHECK constraint) ---

                // 1. Nếu Giảm giá bị null hoặc nhỏ hơn 0 -> Tự động set về 0
                if (model.GiamGia == null || model.GiamGia < 0)
                {
                    model.GiamGia = 0;
                }

                // 2. Nếu Giảm giá lớn hơn hoặc bằng Giá bán -> Báo lỗi ngay lập tức
                if (model.GiamGia >= model.Gia)
                {
                    return Json(new { success = false, message = "Số tiền Giảm giá không được lớn hơn Giá bán!" }, JsonRequestBehavior.AllowGet);
                }

                // -------------------------------------------------------------
                // 3. Lưu sản phẩm
                db.tblSanPhams.Add(model);
                db.SaveChanges();

                // 4. Lưu danh mục sản phẩm
                if (DanhMucIds != null && DanhMucIds.Length > 0)
                {
                    foreach (var dmId in DanhMucIds)
                    {
                        var spDm = new tblSanPham_DanhMuc
                        {
                            IDSP = model.IDSP,
                            MaDM = dmId
                        };
                        db.tblSanPham_DanhMuc.Add(spDm);
                    }
                    db.SaveChanges();
                }

                // 5. Lưu danh sách hình ảnh
                if (HinhAnhUrls != null && HinhAnhUrls.Length > 0)
                {
                    foreach (var fileName in HinhAnhUrls)
                    {
                        if (!string.IsNullOrEmpty(fileName))
                        {
                            var hinhAnh = new tblHinAnh
                            {
                                IDSP = model.IDSP,
                                HinhAnh = fileName // Chỉ lưu tên file, không lưu đường dẫn đầy đủ
                            };
                            db.tblHinAnhs.Add(hinhAnh);
                        }
                    }
                    db.SaveChanges();
                }

                return Json(new { success = true }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                // Lấy lỗi chi tiết bên trong (InnerException)
                string message = ex.Message;

                if (ex.InnerException != null)
                {
                    message += " \nChi tiết 1: " + ex.InnerException.Message;

                    if (ex.InnerException.InnerException != null)
                    {
                        message += " \nChi tiết 2: " + ex.InnerException.InnerException.Message;
                    }
                }

                return Json(new { success = false, message = message }, JsonRequestBehavior.AllowGet);
            }
        }

        // ================== XEM CHI TIẾT SẢN PHẨM ==================
        [HttpGet]
        public ActionResult ProductDetailsModal(int id)
        {
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");

            // Tìm sản phẩm theo ID
            var product = db.tblSanPhams.Find(id);

            if (product == null)
            {
                return HttpNotFound();
            }

            // Load thêm danh sách ảnh phụ (nếu Lazy Loading chưa bật thì cần Query)
            // Lưu ý: Entity Framework thường tự động load bảng liên quan (tblHinAnhs, tblThuongHieu) 
            // nếu bạn đã cấu hình đúng trong .edmx. Nếu chưa, ta có thể view trực tiếp từ Model.

            return PartialView("_ProductDetailsModal", product);
        }

        // ================== CHỈNH SỬA SẢN PHẨM ==================
        // Hàm phụ trợ: Xóa file vật lý trên server
        private void DeleteFileOnServer(string fileName, string folderPath)
        {
            try
            {
                if (!string.IsNullOrEmpty(fileName) && fileName != "no-image.png") // Không xóa ảnh mặc định
                {
                    // MapPath để lấy đường dẫn ổ cứng (D:\Project\Content\...)
                    string fullPath = Server.MapPath(folderPath + fileName);

                    // Kiểm tra file có tồn tại không rồi mới xóa
                    if (System.IO.File.Exists(fullPath))
                    {
                        System.IO.File.Delete(fullPath);
                    }
                }
            }
            catch (Exception)
            {
                // Có thể ghi log lỗi nếu muốn, nhưng thường thì cứ bỏ qua nếu không xóa được
            }
        }

        // 1. Action hiển thị Form chỉnh sửa (GET)
        [HttpGet]
        public ActionResult EditProductModal(int id)
        {
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");

            // Tìm sản phẩm theo ID
            var product = db.tblSanPhams.Find(id);
            if (product == null)
            {
                return HttpNotFound();
            }

            // Chuẩn bị dữ liệu cho Dropdown
            ViewBag.MaTH = new SelectList(db.tblThuongHieux, "MaTH", "TenTH", product.MaTH);
            ViewBag.ListDanhMuc = db.tblDanhMucs.ToList();

            // Lấy danh mục đã chọn của sản phẩm
            var selectedDanhMuc = db.tblSanPham_DanhMuc
                .Where(x => x.IDSP == id)
                .Select(x => x.MaDM)
                .ToList();
            ViewBag.SelectedDanhMuc = selectedDanhMuc;

            // Lấy danh sách hình ảnh của sản phẩm
            var hinhAnhs = db.tblHinAnhs
                .Where(x => x.IDSP == id)
                .Select(x => x.HinhAnh)
                .ToList();
            ViewBag.HinhAnhs = hinhAnhs;

            return PartialView("_EditProductModal", product);
        }

        // 2. Action Xử lý cập nhật sản phẩm (POST)
        [HttpPost]
        [ValidateInput(false)]
        public ActionResult EditProduct(tblSanPham model, int[] DanhMucIds, string[] HinhAnhUrls, string[] ExistingImages)
        {
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");
            try
            {
                var product = db.tblSanPhams.Find(model.IDSP);
                if (product == null) return Json(new { success = false, message = "Không tìm thấy sản phẩm" });

                // --- 1. CẬP NHẬT THÔNG TIN CƠ BẢN ---
                product.TenSP = model.TenSP;
                product.MaTH = model.MaTH;
                product.Gia = model.Gia;
                product.GiamGia = model.GiamGia;
                product.SoLuongTonKho = model.SoLuongTonKho;
                product.DacDiemNoiBat = model.DacDiemNoiBat; // Thêm mấy trường này nếu thiếu
                product.LoaiCPU = model.LoaiCPU;
                product.CardDoHoa = model.CardDoHoa;
                product.LoaiRAM = model.LoaiRAM;
                product.DungLuongRAM = model.DungLuongRAM;
                product.SoKheRAM = model.SoKheRAM;
                product.OCung = model.OCung;
                product.KichThuocManHinh = model.KichThuocManHinh;
                product.DoPhanGiaiManHinh = model.DoPhanGiaiManHinh;
                product.CongNgheManHinh = model.CongNgheManHinh;
                product.Pin = model.Pin;
                product.HeDieuHanh = model.HeDieuHanh;
                product.CongGiaoTiep = model.CongGiaoTiep;

                // --- 2. XỬ LÝ ẢNH ĐẠI DIỆN ---
                // Nếu người dùng up ảnh đại diện mới
                if (!string.IsNullOrEmpty(model.AnhDaiDienSP) && model.AnhDaiDienSP != product.AnhDaiDienSP)
                {
                    // Xóa ảnh cũ vật lý
                    DeleteFileOnServer(product.AnhDaiDienSP, "~/Content/AnhDaiDien/");
                    // Cập nhật tên ảnh mới vào DB
                    product.AnhDaiDienSP = model.AnhDaiDienSP;
                }

                // --- 3. XỬ LÝ DANH MỤC (XÓA CŨ -> THÊM MỚI) ---
                // Xóa các danh mục cũ
                var oldCategories = db.tblSanPham_DanhMuc.Where(x => x.IDSP == model.IDSP).ToList();
                db.tblSanPham_DanhMuc.RemoveRange(oldCategories);

                // Thêm danh mục mới chọn
                if (DanhMucIds != null && DanhMucIds.Length > 0)
                {
                    foreach (var dmId in DanhMucIds)
                    {
                        db.tblSanPham_DanhMuc.Add(new tblSanPham_DanhMuc { IDSP = model.IDSP, MaDM = dmId });
                    }
                }

                // --- 4. XỬ LÝ ẢNH LIÊN QUAN (XÓA ẢNH BỎ ĐI -> THÊM ẢNH MỚI) ---

                // A. Xử lý xóa ảnh cũ (Dựa trên danh sách ExistingImages giữ lại)
                var imagesInDb = db.tblHinAnhs.Where(x => x.IDSP == model.IDSP).ToList();
                List<tblHinAnh> imagesToDelete = new List<tblHinAnh>();

                if (ExistingImages != null && ExistingImages.Length > 0)
                {
                    // Xóa những ảnh KHÔNG có trong danh sách giữ lại
                    imagesToDelete = imagesInDb.Where(x => !ExistingImages.Contains(x.HinhAnh)).ToList();
                }
                else
                {
                    // Nếu không giữ lại ảnh nào -> Xóa hết
                    imagesToDelete = imagesInDb;
                }

                // Xóa trong DB và file vật lý
                db.tblHinAnhs.RemoveRange(imagesToDelete);
                foreach (var img in imagesToDelete)
                {
                    DeleteFileOnServer(img.HinhAnh, "~/Content/AnhLienQuan/");
                }

                // B. Thêm ảnh MỚI (HinhAnhUrls là mảng các ảnh vừa upload thêm)
                if (HinhAnhUrls != null && HinhAnhUrls.Length > 0)
                {
                    foreach (var fileName in HinhAnhUrls)
                    {
                        if (!string.IsNullOrEmpty(fileName))
                        {
                            db.tblHinAnhs.Add(new tblHinAnh
                            {
                                IDSP = model.IDSP,
                                HinhAnh = fileName
                            });
                        }
                    }
                }
                // --- KIỂM TRA LOGIC GIẢM GIÁ (Tránh lỗi CHECK constraint) ---

                // 1. Nếu Giảm giá bị null hoặc nhỏ hơn 0 -> Tự động set về 0
                if (model.GiamGia == null || model.GiamGia < 0)
                {
                    model.GiamGia = 0;
                }

                // 2. Nếu Giảm giá lớn hơn hoặc bằng Giá bán -> Báo lỗi ngay lập tức
                if (model.GiamGia >= model.Gia)
                {
                    return Json(new { success = false, message = "Số tiền Giảm giá không được lớn hơn Giá bán!" }, JsonRequestBehavior.AllowGet);
                }

                // -------------------------------------------------------------
                // --- 5. LƯU TẤT CẢ THAY ĐỔI ---
                db.SaveChanges();

                return Json(new { success = true }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi Server: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }
        // ================== XÓA SẢN PHẨM ==================

        // 1. Action hiển thị Popup xác nhận xóa (GET)
        [HttpGet]
        public ActionResult DeleteProductModal(int id)
        {
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");

            var product = db.tblSanPhams.Find(id);
            if (product == null)
            {
                return HttpNotFound();
            }

            return PartialView("_DeleteProductModal", product);
        }


        // 2. Action thực hiện xóa (POST)
        [HttpPost]
        public ActionResult DeleteProduct(int id)
        {
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");
            try
            {
                var product = db.tblSanPhams.Find(id);
                if (product == null)
                {
                    return Json(new { success = false, message = "Không tìm thấy sản phẩm" });
                }

                // --- 1. RÀNG BUỘC ĐƠN HÀNG (MỚI THÊM) ---
                // Kiểm tra xem sản phẩm này có trong bảng Chi tiết đơn hàng không
                bool daCoDonHang = db.tblChiTietDHs.Any(ct => ct.IDSP == id);

                if (daCoDonHang)
                {
                    // Trả về thông báo lỗi để AJAX bên View hiển thị lên
                    return Json(new
                    {
                        success = false,
                        message = "Không thể xóa! Sản phẩm này đã có trong lịch sử đơn hàng. Bạn chỉ có thể ẩn nó đi hoặc để tồn kho = 0."
                    });
                }
                // ------------------------------------------

                // --- BƯỚC 2: LẤY DANH SÁCH FILE CẦN XÓA (Lưu vào biến tạm) ---
                string anhDaiDienCanXoa = product.AnhDaiDienSP;

                // Lấy danh sách tên ảnh phụ cần xóa
                var listAnhPhuCanXoa = db.tblHinAnhs
                                        .Where(x => x.IDSP == id)
                                        .Select(x => x.HinhAnh)
                                        .ToList();

                // --- BƯỚC 3: XÓA DỮ LIỆU TRONG DATABASE ---

                // Xóa danh mục sản phẩm (Bảng trung gian)
                var danhMucs = db.tblSanPham_DanhMuc.Where(x => x.IDSP == id).ToList();
                db.tblSanPham_DanhMuc.RemoveRange(danhMucs);

                // Xóa hình ảnh trong bảng tblHinAnh
                var hinhAnhs = db.tblHinAnhs.Where(x => x.IDSP == id).ToList();
                db.tblHinAnhs.RemoveRange(hinhAnhs);

                // Xóa đánh giá (nếu có)
                var danhGias = db.tblDanhGias.Where(x => x.IDSP == id).ToList();
                db.tblDanhGias.RemoveRange(danhGias);

                // Xóa sản phẩm
                db.tblSanPhams.Remove(product);

                // Lưu thay đổi vào DB
                db.SaveChanges();

                // --- BƯỚC 4: XÓA FILE VẬT LÝ ---

                DeleteFileOnServer(anhDaiDienCanXoa, "~/Content/AnhDaiDien/");

                foreach (var tenAnh in listAnhPhuCanXoa)
                {
                    DeleteFileOnServer(tenAnh, "~/Content/AnhLienQuan/");
                }

                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi hệ thống: " + ex.Message });
            }
        }

        //================== Kết thúc QUẢN LÝ SẢN PHẨM ==================
        // ================== QUẢN LÝ ĐƠN HÀNG ==================
        public ActionResult TrangDonHang()
        {
            // CHỐT CHẶN BẢO MẬT
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");

            // Lấy danh sách đơn hàng
            var donHangs = db.tblDonHangs.OrderByDescending(d => d.NgayDH).ToList();

            // Tính tổng số đơn hàng
            ViewBag.TongSoDonHang = donHangs.Count();

            // Thống kê theo danh mục sản phẩm - SỬA LẠI: dùng class cụ thể
            var thongKeDanhMuc = (from dh in db.tblDonHangs
                                  join ct in db.tblChiTietDHs on dh.MaDH equals ct.MaDH
                                  join sp in db.tblSanPhams on ct.IDSP equals sp.IDSP
                                  join spdm in db.tblSanPham_DanhMuc on sp.IDSP equals spdm.IDSP
                                  join dm in db.tblDanhMucs on spdm.MaDM equals dm.MaDM
                                  group new { dh, dm } by new { dm.MaDM, dm.TenDM } into g
                                  select new ThongKeDanhMucModel
                                  {
                                      MaDM = g.Key.MaDM,
                                      TenDM = g.Key.TenDM,
                                      SoLuongDon = g.Select(x => x.dh.MaDH).Distinct().Count()
                                  }).ToList();

            ViewBag.ThongKeDanhMuc = thongKeDanhMuc;

            // Thống kê theo sản phẩm - SỬA LẠI: dùng class cụ thể
            var thongKeSanPham = (from dh in db.tblDonHangs
                                  join ct in db.tblChiTietDHs on dh.MaDH equals ct.MaDH
                                  join sp in db.tblSanPhams on ct.IDSP equals sp.IDSP
                                  group new { dh, ct, sp } by new { sp.IDSP, sp.TenSP } into g
                                  select new ThongKeSanPhamModel
                                  {
                                      IDSP = g.Key.IDSP,
                                      TenSP = g.Key.TenSP,
                                      SoLuongDon = g.Select(x => x.dh.MaDH).Distinct().Count(),
                                      TongSoLuong = g.Sum(x => x.ct.SoLuong)
                                  }).OrderByDescending(x => x.SoLuongDon).Take(10).ToList();

            ViewBag.ThongKeSanPham = thongKeSanPham;

            ViewBag.Title = "Đơn hàng"; // SỬA TỪ "TrangDonHang"
            return View(donHangs);
        }

        // Cập nhật trạng thái đơn hàng (chỉ 2 trạng thái)
        [HttpPost]
        public ActionResult CapNhatTrangThaiDH(int maDH, string trangThaiMoi)
        {
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");
            try
            {
                var donHang = db.tblDonHangs.Find(maDH);
                if (donHang != null)
                {
                    // Danh sách trạng thái hợp lệ cho quy trình thủ công
                    string[] validStatus = { "Đang chờ xử lý", "Đang giao hàng", "Hoàn thành", "Đã hủy" };

                    if (!validStatus.Contains(trangThaiMoi))
                    {
                        return Json(new { success = false, message = "Trạng thái không hợp lệ!" });
                    }

                    // --- XỬ LÝ LOGIC KHI CHUYỂN TRẠNG THÁI ---

                    // 1. Nếu chuyển sang "Đã hủy" -> Cộng lại số lượng tồn kho (QUAN TRỌNG)
                    if (trangThaiMoi == "Đã hủy" && donHang.TrangThaiDH != "Đã hủy")
                    {
                        // Logic hoàn kho: Lấy chi tiết đơn hàng -> cộng lại vào tblSanPham
                        var chiTiets = db.tblChiTietDHs.Where(ct => ct.MaDH == maDH).ToList();
                        foreach (var item in chiTiets)
                        {
                            var sp = db.tblSanPhams.Find(item.IDSP);
                            if (sp != null) sp.SoLuongTonKho += item.SoLuong;
                        }
                    }

                    // 2. Cập nhật trạng thái
                    donHang.TrangThaiDH = trangThaiMoi;
                    db.SaveChanges();

                    return Json(new { success = true, message = "Cập nhật trạng thái thành công!" });
                }
                return Json(new { success = false, message = "Không tìm thấy đơn hàng!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi: " + ex.Message });
            }
        }

        // Xem chi tiết đơn hàng
        public ActionResult ChiTietDonHang(int id)
        {
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");

            var donHang = db.tblDonHangs.Find(id);
            if (donHang == null) return HttpNotFound();

            var chiTiet = db.tblChiTietDHs.Where(x => x.MaDH == id).ToList();
            ViewBag.ChiTiet = chiTiet;

            return View(donHang);
        }

        

        // ================== Kết thúc QUẢN LÝ ĐƠN HÀNG ==================
        // ================== THỐNG KÊ ==================
        public ActionResult Dashboard()
        {
            // CHỐT CHẶN BẢO MẬT
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");

            // Thống kê tổng quan
            ViewBag.TongNguoiDung = db.tblNguoiDungs.Count();
            ViewBag.TongDonHang = db.tblDonHangs.Count();
            ViewBag.TongDoanhThu = db.tblDonHangs.Sum(d => d.TongTien) ?? 0;
            ViewBag.TongLienHe = db.tblLienHes.Count();

            // SỬA LỖI: Đơn hàng mới (7 ngày gần đây)
            //var sevenDaysAgo = DateTime.Now.AddDays(-7);
            //var donHangMoi = db.tblDonHangs
            //    .Where(d => d.NgayDH >= sevenDaysAgo)
            //    .OrderByDescending(d => d.NgayDH)
            //    .Take(10)
            //    .ToList();
            //ViewBag.DonHangMoi = donHangMoi;

            //// Liên hệ mới chưa đọc
            //var lienHeMoi = db.tblLienHes
            //    .OrderByDescending(l => l.NgayLH)
            //    .Take(5)
            //    .ToList();
            //ViewBag.LienHeMoi = lienHeMoi;

            //// THÊM: Thống kê đơn hàng 7 ngày gần đây cho biểu đồ
            //var sevenDaysAgoForChart = DateTime.Now.AddDays(-6).Date;
            //var donHang7Ngay = db.tblDonHangs
            //    .Where(d => d.NgayDH >= sevenDaysAgoForChart)
            //    .GroupBy(d => DbFunctions.TruncateTime(d.NgayDH))
            //    .Select(g => new { Ngay = g.Key, SoDon = g.Count() })
            //    .OrderBy(x => x.Ngay)
            //    .ToList();

            //// Tạo mảng cho 7 ngày
            //List<int> soDonHangTheoNgay = new List<int>();
            //for (int i = 0; i < 7; i++)
            //{
            //    var ngay = DateTime.Now.AddDays(-i).Date;
            //    var donHangNgay = donHang7Ngay.FirstOrDefault(d => d.Ngay == ngay);
            //    soDonHangTheoNgay.Insert(0, donHangNgay != null ? donHangNgay.SoDon : 0);
            //}
            //ViewBag.SoDonHangTheoNgay = soDonHangTheoNgay;

            //// THÊM: Thống kê theo trạng thái
            //ViewBag.DonChoXuLy = db.tblDonHangs.Count(d => d.TrangThaiDH == "Đang chờ xử lý");
            //ViewBag.DonDaXuLy = db.tblDonHangs.Count(d => d.TrangThaiDH == "Đã xử lý");
            //ViewBag.DonDangGiao = db.tblDonHangs.Count(d => d.TrangThaiDH == "Đang giao hàng");
            //ViewBag.DonHoanThanh = db.tblDonHangs.Count(d => d.TrangThaiDH == "Hoàn thành");
            //ViewBag.DonDaHuy = db.tblDonHangs.Count(d => d.TrangThaiDH == "Đã hủy");

            ViewBag.Title = "Dashboard";
            return View();
        }

        public ActionResult ThongKeDonHang()
        {
            if (Session["AdminUser"] == null)
                return RedirectToAction("Login", "Admin");

            // Thống kê theo danh mục sản phẩm
            var thongKeDanhMuc = (from dh in db.tblDonHangs
                                  join ct in db.tblChiTietDHs on dh.MaDH equals ct.MaDH
                                  join sp in db.tblSanPhams on ct.IDSP equals sp.IDSP
                                  join spdm in db.tblSanPham_DanhMuc on sp.IDSP equals spdm.IDSP
                                  join dm in db.tblDanhMucs on spdm.MaDM equals dm.MaDM
                                  group new { dh, ct, dm } by new { dm.MaDM, dm.TenDM } into g
                                  select new ThongKeDanhMucChiTietModel
                                  {
                                      MaDM = g.Key.MaDM,
                                      TenDM = g.Key.TenDM,
                                      SoLuongDon = g.Select(x => x.dh.MaDH).Distinct().Count(),
                                      TongSoLuongSP = g.Sum(x => x.ct.SoLuong),
                                      TongTien = g.Sum(x => x.ct.GiaBan * x.ct.SoLuong)
                                  }).ToList();

            ViewBag.ThongKeDanhMuc = thongKeDanhMuc;

            // Thống kê theo sản phẩm (Top 10)
            var thongKeSanPham = (from dh in db.tblDonHangs
                                  join ct in db.tblChiTietDHs on dh.MaDH equals ct.MaDH
                                  join sp in db.tblSanPhams on ct.IDSP equals sp.IDSP
                                  group new { dh, ct, sp } by new { sp.IDSP, sp.TenSP } into g
                                  select new ThongKeSanPhamChiTietModel
                                  {
                                      IDSP = g.Key.IDSP,
                                      TenSP = g.Key.TenSP,
                                      SoLuongDon = g.Select(x => x.dh.MaDH).Distinct().Count(),
                                      TongSoLuong = g.Sum(x => x.ct.SoLuong),
                                      TongTien = g.Sum(x => x.ct.GiaBan * x.ct.SoLuong)
                                  }).OrderByDescending(x => x.SoLuongDon).Take(10).ToList();

            ViewBag.ThongKeSanPham = thongKeSanPham;

            // Tổng quan - SỬA: dùng ViewBag riêng thay vì dynamic object
            ViewBag.TongDonHang = db.tblDonHangs.Count();
            ViewBag.TongDoanhThu = db.tblDonHangs.Sum(dh => dh.TongTien) ?? 0;
            ViewBag.DonChoXuLy = db.tblDonHangs.Count(dh => dh.TrangThaiDH == "Đang chờ xử lý");
            ViewBag.DonDaGiao = db.tblDonHangs.Count(dh => dh.TrangThaiDH == "Hoàn thành");

            ViewBag.Title = "Thống kê đơn hàng"; // SỬA TỪ "ThongKeDonHang"
            return View();
        }
        // ================== Kết thúc THỐNG KÊ ==================

        // ================== QUẢN LÝ LIÊN HỆ ==================
        public ActionResult TrangLienHe()
        {
            // CHỐT CHẶN BẢO MẬT
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");

            var lienHes = db.tblLienHes.OrderByDescending(l => l.NgayLH).ToList();
            ViewBag.Title = "Quản lý liên Hệ";
            return View(lienHes);
        }

        // Xem chi tiết liên hệ
        public ActionResult ChiTietLienHe(int id)
        {
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");

            var lienHe = db.tblLienHes.Find(id);
            if (lienHe == null) return HttpNotFound();

            return View(lienHe);
        }

        // Đánh dấu đã đọc
        [HttpPost]
        public ActionResult DanhDauDaDoc(int id)
        {
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");
            try
            {
                var lienHe = db.tblLienHes.Find(id);
                if (lienHe != null)
                {
                    // Có thể thêm trường IsRead vào bảng tblLienHe nếu cần
                    // lienHe.IsRead = true;
                    // db.SaveChanges();
                    return Json(new { success = true, message = "Đã đánh dấu đã đọc!" });
                }
                return Json(new { success = false, message = "Không tìm thấy liên hệ!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi: " + ex.Message });
            }
        }

        // Xóa liên hệ
        [HttpPost]
        public ActionResult XoaLienHe(int id)
        {
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");
            try
            {
                var lienHe = db.tblLienHes.Find(id);
                if (lienHe != null)
                {
                    db.tblLienHes.Remove(lienHe);
                    db.SaveChanges();
                    return Json(new { success = true, message = "Xóa liên hệ thành công!" });
                }
                return Json(new { success = false, message = "Không tìm thấy liên hệ!" });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi: " + ex.Message });
            }
        }

        // Gửi phản hồi liên hệ qua email
        [HttpPost]
        public ActionResult GuiPhanHoi(int id, string noiDungPhanHoi)
        {
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");
            try
            {
                var lienHe = db.tblLienHes.Find(id);
                if (lienHe == null)
                    return Json(new { success = false, message = "Liên hệ không tồn tại." });

                // Gửi email phản hồi
                string subject = "Phản hồi từ Laptop Store";
                string body = $"Xin chào {lienHe.EmailNgLH},<br/><br/>" +
                              $"Chúng tôi đã nhận được liên hệ của bạn với nội dung: <br/><br/>" +
                              $"\"{lienHe.VanBanLH}\"<br/><br/>" +
                              $"Phản hồi của chúng tôi: <br/><br/>" +
                              $"{noiDungPhanHoi}<br/><br/>" +
                              $"Trân trọng,<br/>Laptop Store";

                bool guiThanhCong = SendEmail(lienHe.EmailNgLH, subject, body);

                if (guiThanhCong)
                {
                    return Json(new { success = true, message = "Đã gửi phản hồi thành công!" });
                }
                else
                {
                    return Json(new { success = false, message = "Gửi email thất bại." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Lỗi: " + ex.Message });
            }
        }

        // Hàm gửi email (sử dụng lại từ AccountController)
        private bool SendEmail(string toEmail, string subject, string body)
        {
            
            try
            {
                var senderEmail = "laptopstore037@gmail.com";
                var senderPassword = "ntsz hphk bxdi zsdg"; // App password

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
                // Ghi log lỗi nếu cần
                return false;
            }
        }

        // ================== Kết thúc QUẢN LÝ LIÊN HỆ ==================
        //tim san pham theo ten

        public ActionResult TimSanPhamTheoTen(string ten)
        {
            // Kiểm tra đăng nhập
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");
            // Tìm sản phẩm theo tên (chứa từ khóa, không phân biệt hoa thường)
            var products = db.tblSanPhams
                             .Include("tblThuongHieu")
                             .Where(x => x.TenSP.ToLower().Contains(ten.ToLower()))
                             .OrderByDescending(x => x.IDSP)
                             .ToList();
            return View("TrangSanPham", products);
        }


        //tim san pham theo trang thai 

        public ActionResult TimSanPhamTheoTrangThai(int trangThai)
        {
            // Kiểm tra đăng nhập
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");
            List<tblSanPham> products;
            if (trangThai == 1)
            {
                // Sản phẩm còn hàng (SoLuongTonKho > 0)
                products = db.tblSanPhams
                             .Include("tblThuongHieu")
                             .Where(x => x.SoLuongTonKho > 0)
                             .OrderByDescending(x => x.IDSP)
                             .ToList();
            }
            else
            {
                // Sản phẩm hết hàng (SoLuongTonKho = 0)
                products = db.tblSanPhams
                             .Include("tblThuongHieu")
                             .Where(x => x.SoLuongTonKho == 0)
                             .OrderByDescending(x => x.IDSP)
                             .ToList();
            }

            return View("TrangSanPham", products);
        }



        //tim don hang ten hoac sdt khach hang

        public ActionResult TimDonHang(string keyword)
        {
            // CHỐT CHẶN BẢO MẬT
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");
            // Tìm đơn hàng theo tên hoặc số điện thoại khách hàng (chứa từ khóa, không phân biệt hoa thường)
            var donHangs = db.tblDonHangs
                             .Where(dh => dh.TenNguoiNhan.ToLower().Contains(keyword.ToLower()) ||
                                          dh.SDTNguoiNhan.Contains(keyword))
                             .OrderByDescending(dh => dh.NgayDH)
                             .ToList();

            return View("TrangDonHang", donHangs);
        }



        //tim down hang theo trang thai
        public ActionResult TimDonHangTheoTrangThai(string trangThai)
        {
            // CHỐT CHẶN BẢO MẬT
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");
            // Tìm đơn hàng theo trạng thái
            var donHangs = db.tblDonHangs
                             .Where(dh => dh.TrangThaiDH == trangThai)
                             .OrderByDescending(dh => dh.NgayDH)
                             .ToList();

            return View("TrangDonHang", donHangs);
        }



        //tim kiem lien he theo sdt hoac email
        public ActionResult TimLienHe(string keyword)
        {
            // CHỐT CHẶN BẢO MẬT
            if (Session["AdminUser"] == null) return RedirectToAction("Login", "Admin");

            var donHangs = db.tblLienHes
                             .Where(dh => dh.EmailNgLH.ToLower().Contains(keyword.ToLower()) ||
                                          dh.SDTNgLH.Contains(keyword))
                             .OrderByDescending(dh => dh.NgayLH)
                             .ToList();

            return View("TrangLienHe", donHangs);
        }









    }
}